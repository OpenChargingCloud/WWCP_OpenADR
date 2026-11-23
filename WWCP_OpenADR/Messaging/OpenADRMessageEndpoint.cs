/*
 * Copyright (c) 2014-2026 GraphDefined GmbH <achim.friedland@graphdefined.com>
 * This file is part of WWCP OpenADR <https://github.com/OpenChargingCloud/WWCP_OpenADR>
 *
 * Licensed under the Affero GPL license, Version 3.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.gnu.org/licenses/agpl.html
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

#region Usings

using System.Collections.Concurrent;

using Newtonsoft.Json.Linq;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3.Messaging
{

    /// <summary>
    /// The JSON messages of OpenADR could not be exchanged: the connection
    /// ended, a message could not be sent, or no answer came in time.
    /// </summary>
    public sealed class OpenADRMessageException(String      Message,
                                                Exception?  Inner = null)
        : Exception(Message, Inner);


    /// <summary>
    /// One end of a connection of the JSON messages of OpenADR, whatever it
    /// goes over: it asks the other end and waits for its answer, and answers
    /// what the other end asks.
    /// </summary>
    /// <remarks>
    /// <para>
    /// It sends by the function it is given - a text message over a WebSocket
    /// or over an SSH subsystem - and is given every text message that comes
    /// (<see cref="ReceiveAsync"/>). A request that comes is answered by the
    /// handler it is given, apart from the message it came in: a handler that
    /// waits for an answer of its own over the same connection would else
    /// wait for ever, as the message it waits for would come behind the one
    /// still being handled.
    /// </para>
    /// <para>
    /// What is wrong with a message is answered as OCPP-J answers it: an error
    /// of <see cref="OpenADRMessageErrors.RpcFrameworkError"/> for no frame at
    /// all - with the id "-1" where its id could not be read -, of
    /// <see cref="OpenADRMessageErrors.MessageTypeNotSupported"/> for a type
    /// there is none of, of <see cref="OpenADRMessageErrors.FormationViolation"/>
    /// for a frame of the wrong form, and of
    /// <see cref="OpenADRMessageErrors.NotImplemented"/> for an action the
    /// handler does not take. An answer or an error to nothing asked is left
    /// unanswered, and said to <see cref="OnProblem"/>.
    /// </para>
    /// </remarks>
    public sealed class OpenADRMessageEndpoint
    {

        #region Data

        /// <summary>
        /// How long an answer is waited for, unless the request says otherwise.
        /// </summary>
        public static readonly TimeSpan  DefaultTimeout = TimeSpan.FromSeconds(30);

        private readonly Func<String, CancellationToken, Task<Boolean>>                         send;
        private readonly Func<String, JObject, CancellationToken, Task<OpenADRCallOutcome>>?    handle;
        private readonly ConcurrentDictionary<String, TaskCompletionSource<OpenADRCallOutcome>> waiting   = new ();
        private readonly CancellationTokenSource                                                ended     = new ();
        private          String?                                                                endedBecause;

        #endregion

        #region Properties

        /// <summary>
        /// What this end is, for what it says.
        /// </summary>
        public String    Name             { get; }

        /// <summary>
        /// How long an answer is waited for, unless a request says otherwise.
        /// </summary>
        public TimeSpan  Timeout          { get; }

        /// <summary>
        /// Whether it ended: nothing is asked or answered any more.
        /// </summary>
        public Boolean   HasEnded
            => ended.IsCancellationRequested;

        /// <summary>
        /// The requests asked and not answered yet.
        /// </summary>
        public Int32     Waiting
            => waiting.Count;

        /// <summary>
        /// How many requests came, and how many were asked.
        /// </summary>
        public Int64     RequestsReceived  => Interlocked.Read(ref requestsReceived);
        public Int64     RequestsSent      => Interlocked.Read(ref requestsSent);

        private Int64 requestsReceived;
        private Int64 requestsSent;

        /// <summary>
        /// What went wrong with a message, for the log.
        /// </summary>
        public Action<String>? OnProblem { get; set; }

        #endregion

        #region Constructor(s)

        /// <summary>
        /// One end of a connection of the JSON messages of OpenADR.
        /// </summary>
        /// <param name="Name">What this end is, for what it says.</param>
        /// <param name="SendText">Send one text message; whether it went.</param>
        /// <param name="HandleRequest">Answer a request of the other end: by its action and its payload; null to answer every request with NotImplemented.</param>
        /// <param name="Timeout">How long an answer is waited for; <see cref="DefaultTimeout"/> by default.</param>
        public OpenADRMessageEndpoint(String                                                                Name,
                                      Func<String, CancellationToken, Task<Boolean>>                        SendText,
                                      Func<String, JObject, CancellationToken, Task<OpenADRCallOutcome>>?   HandleRequest,
                                      TimeSpan?                                                             Timeout   = null)
        {

            this.Name     = Name;
            this.send     = SendText;
            this.handle   = HandleRequest;
            this.Timeout  = Timeout ?? DefaultTimeout;

        }

        #endregion


        #region AskAsync(Action, Payload, Timeout = null, CancellationToken = default)

        /// <summary>
        /// Ask the other end, and wait for its answer: what it came to - the
        /// payload of the answer, or the error the other end answered with.
        /// </summary>
        /// <param name="Action">The action.</param>
        /// <param name="Payload">Its payload.</param>
        /// <param name="Timeout">How long the answer is waited for; <see cref="Timeout"/> by default.</param>
        /// <param name="CancellationToken">A token to stop waiting.</param>
        /// <exception cref="OpenADRMessageException">The connection ended, the request could not be sent, or no answer came in time.</exception>
        public async Task<OpenADRCallOutcome> AskAsync(String             Action,
                                                       JObject            Payload,
                                                       TimeSpan?          Timeout             = null,
                                                       CancellationToken  CancellationToken   = default)
        {

            if (HasEnded)
                throw new OpenADRMessageException($"'{Action}' could not be asked: {endedBecause ?? "the connection ended"}.");

            var id      = Guid.NewGuid().ToString();
            var answer  = new TaskCompletionSource<OpenADRCallOutcome>(TaskCreationOptions.RunContinuationsAsynchronously);

            waiting[id] = answer;

            try
            {

                Interlocked.Increment(ref requestsSent);

                if (!await send(OpenADRMessageFrame.Call(id, Action, Payload).ToText(), CancellationToken).ConfigureAwait(false))
                    throw new OpenADRMessageException($"'{Action}' could not be sent: the connection did not take it.");

                using var within = CancellationTokenSource.CreateLinkedTokenSource(CancellationToken, ended.Token);
                within.CancelAfter(Timeout ?? this.Timeout);

                try
                {
                    return await answer.Task.WaitAsync(within.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) when (!CancellationToken.IsCancellationRequested)
                {
                    throw new OpenADRMessageException(
                              HasEnded
                                  ? $"'{Action}' was not answered: {endedBecause ?? "the connection ended"}."
                                  : $"'{Action}' was not answered within {(Timeout ?? this.Timeout).TotalSeconds:0} second(s)."
                          );
                }

            }
            catch (Exception e) when (e is not OpenADRMessageException and not OperationCanceledException)
            {
                throw new OpenADRMessageException($"'{Action}' could not be sent: {e.Message}", e);
            }
            finally
            {
                waiting.TryRemove(id, out _);
            }

        }

        #endregion

        #region ReceiveAsync(Text)

        /// <summary>
        /// A text message came: an answer or an error of a request asked, or a
        /// request to answer - which is answered apart from it, see the remarks
        /// of this class.
        /// </summary>
        /// <param name="Text">The text message.</param>
        public async Task ReceiveAsync(String Text)
        {

            if (HasEnded)
                return;

            if (!OpenADRMessageFrame.TryParse(Text, out var frame, out var error, out var messageId, out var type))
            {

                // An answer or an error that is not right is answered with
                // nothing: an error of an error would go back and forth.
                if (type == (Int32) OpenADRMessageType.CallResult || type == (Int32) OpenADRMessageType.CallError)
                {
                    OnProblem?.Invoke($"{Name}: an answer that is none was left unanswered: {error}");
                    return;
                }

                var code = type is null || messageId is null
                               ? OpenADRMessageErrors.RpcFrameworkError
                               : type == (Int32) OpenADRMessageType.Call
                                     ? OpenADRMessageErrors.FormationViolation
                                     : OpenADRMessageErrors.MessageTypeNotSupported;

                OnProblem?.Invoke($"{Name}: a message that is none was answered with {code}: {error}");

                await SendQuietly(OpenADRMessageFrame.Failed(messageId ?? OpenADRMessageFrame.UnreadableId, code, error).ToText()).ConfigureAwait(false);

                return;

            }

            switch (frame.Type)
            {

                case OpenADRMessageType.CallResult:
                case OpenADRMessageType.CallError:

                    if (waiting.TryRemove(frame.MessageId, out var answer))
                        answer.TrySetResult(frame.Type == OpenADRMessageType.CallResult
                                                ? OpenADRCallOutcome.Ok  (frame.Payload!)
                                                : OpenADRCallOutcome.Fail(frame.ErrorCode!, frame.ErrorDescription ?? "", frame.ErrorDetails));
                    else
                        OnProblem?.Invoke($"{Name}: {frame} answers nothing asked, and was left.");

                    return;

                default:

                    Interlocked.Increment(ref requestsReceived);

                    // Apart from the message it came in - see the remarks.
                    _ = Task.Run(() => AnswerAsync(frame));

                    return;

            }

        }

        #endregion

        #region End(Because)

        /// <summary>
        /// The connection ended: every request waiting for its answer fails, and
        /// nothing is asked or answered any more.
        /// </summary>
        /// <param name="Because">Why, as the requests that fail say it.</param>
        public void End(String Because)
        {

            if (HasEnded)
                return;

            endedBecause = Because;

            try
            {
                ended.Cancel();
            }
            catch (ObjectDisposedException)
            { }

        }

        #endregion


        #region (private) AnswerAsync(Request)

        private async Task AnswerAsync(OpenADRMessageFrame Request)
        {

            OpenADRCallOutcome outcome;

            try
            {

                outcome = handle is null
                              ? OpenADRCallOutcome.Fail(OpenADRMessageErrors.NotImplemented, $"'{Request.Action}' is no action {Name} takes.")
                              : await handle(Request.Action!, Request.Payload!, ended.Token).ConfigureAwait(false);

            }
            catch (OperationCanceledException) when (HasEnded)
            {
                return;
            }
            catch (Exception e)
            {
                OnProblem?.Invoke($"{Name}: '{Request.Action}' failed: {e.Message}");
                outcome = OpenADRCallOutcome.Fail(OpenADRMessageErrors.InternalError, $"'{Request.Action}' failed.", new JObject(new JProperty("status", 500)));
            }

            await SendQuietly((outcome.Succeeded
                                   ? OpenADRMessageFrame.Result(Request.MessageId, outcome.Payload)
                                   : OpenADRMessageFrame.Failed(Request.MessageId, outcome.ErrorCode, outcome.ErrorDescription ?? "", outcome.ErrorDetails)).ToText()).ConfigureAwait(false);

        }

        #endregion

        #region (private) SendQuietly(Text)

        private async Task SendQuietly(String Text)
        {

            if (HasEnded)
                return;

            try
            {
                if (!await send(Text, ended.Token).ConfigureAwait(false))
                    OnProblem?.Invoke($"{Name}: an answer could not be sent.");
            }
            catch (Exception e) when (e is not OperationCanceledException || !HasEnded)
            {
                OnProblem?.Invoke($"{Name}: an answer could not be sent: {e.Message}");
            }
            catch (OperationCanceledException)
            { }

        }

        #endregion


        #region (override) ToString()

        public override String ToString()
            => $"{Name} ({Waiting} request(s) waiting for their answer{(HasEnded ? ", ended" : "")})";

        #endregion

    }

}
