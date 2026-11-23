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

using System.Diagnostics.CodeAnalysis;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3.Messaging
{

    /// <summary>
    /// What a frame of the JSON messages of OpenADR is: its first element.
    /// </summary>
    public enum OpenADRMessageType : Byte
    {

        /// <summary>
        /// A request: [2, "&lt;id&gt;", "&lt;Action&gt;", {payload}].
        /// </summary>
        Call        = 2,

        /// <summary>
        /// The answer to a request: [3, "&lt;id&gt;", {payload}].
        /// </summary>
        CallResult  = 3,

        /// <summary>
        /// A request that failed: [4, "&lt;id&gt;", "&lt;Code&gt;", "&lt;Text&gt;", {details}].
        /// </summary>
        CallError   = 4

    }


    /// <summary>
    /// One frame of the JSON messages of OpenADR - a request, its answer or
    /// the error it ended in -, in one text message of a WebSocket or of an
    /// SSH subsystem, as OCPP-J has them, and with no network path of WWCP.
    /// </summary>
    /// <remarks>
    /// <para>
    /// | frame | form |
    /// |---|---|
    /// | request | <c>[2, "&lt;id&gt;", "&lt;Action&gt;", {payload}]</c> |
    /// | answer  | <c>[3, "&lt;id&gt;", {payload}]</c> |
    /// | error   | <c>[4, "&lt;id&gt;", "&lt;Code&gt;", "&lt;Text&gt;", {details}]</c> |
    /// </para>
    /// <para>
    /// The id is chosen by whoever asks, 1 to 36 characters, and unique among
    /// its requests not answered yet; the answer and the error carry it back.
    /// The details of an error are the problem of OpenADR (RFC 9457), with the
    /// HTTP status the REST API would have answered with - see
    /// <see cref="OpenADRActions"/>.
    /// </para>
    /// </remarks>
    /// <param name="Type">What frame it is.</param>
    /// <param name="MessageId">The id of the request, which its answer or error carries back.</param>
    /// <param name="Action">The action of a request.</param>
    /// <param name="Payload">The payload of a request or an answer.</param>
    /// <param name="ErrorCode">The code of an error - see <see cref="OpenADRMessageErrors"/>.</param>
    /// <param name="ErrorDescription">What went wrong, in words.</param>
    /// <param name="ErrorDetails">The details of an error: the problem, with its status.</param>
    public sealed record OpenADRMessageFrame(OpenADRMessageType  Type,
                                             String              MessageId,
                                             String?             Action            = null,
                                             JObject?            Payload           = null,
                                             String?             ErrorCode         = null,
                                             String?             ErrorDescription  = null,
                                             JObject?            ErrorDetails      = null)
    {

        #region Data

        /// <summary>
        /// The longest id of a request.
        /// </summary>
        public const Int32   MaxMessageIdLength  = 36;

        /// <summary>
        /// The longest name of an action.
        /// </summary>
        public const Int32   MaxActionLength     = 64;

        /// <summary>
        /// The id an error carries back where the id of the frame it answers
        /// could not be read, as OCPP-J has it.
        /// </summary>
        public const String  UnreadableId        = "-1";

        #endregion


        #region (static) Call  (MessageId, Action, Payload)

        /// <summary>
        /// A request.
        /// </summary>
        public static OpenADRMessageFrame Call(String   MessageId,
                                               String   Action,
                                               JObject  Payload)

            => new (OpenADRMessageType.Call, MessageId, Action, Payload);

        #endregion

        #region (static) Result(MessageId, Payload)

        /// <summary>
        /// The answer to a request.
        /// </summary>
        public static OpenADRMessageFrame Result(String   MessageId,
                                                 JObject  Payload)

            => new (OpenADRMessageType.CallResult, MessageId, Payload: Payload);

        #endregion

        #region (static) Failed(MessageId, Code, Description, Details = null)

        /// <summary>
        /// A request that failed.
        /// </summary>
        public static OpenADRMessageFrame Failed(String    MessageId,
                                                 String    Code,
                                                 String    Description,
                                                 JObject?  Details   = null)

            => new (OpenADRMessageType.CallError, MessageId, ErrorCode: Code, ErrorDescription: Description, ErrorDetails: Details ?? []);

        #endregion


        #region (static) TryParse(Text, out Frame, out Error, out MessageId, out Type)

        /// <summary>
        /// Read the given text message as a frame.
        /// </summary>
        /// <param name="Text">The text message.</param>
        /// <param name="Frame">The frame it is.</param>
        /// <param name="Error">What is wrong with it, where it is no frame.</param>
        /// <param name="MessageId">The id of the frame as far as it could be read - so that an error can answer it -, else null.</param>
        /// <param name="Type">The type of the frame as far as it could be read, else null.</param>
        public static Boolean TryParse(String                                         Text,
                                       [NotNullWhen(true)]  out OpenADRMessageFrame?  Frame,
                                       [NotNullWhen(false)] out String?               Error,
                                       out String?                                    MessageId,
                                       out Int32?                                     Type)
        {

            Frame      = null;
            MessageId  = null;
            Type       = null;

            JArray array;

            try
            {

                using var reader = new JsonTextReader(new StringReader(Text)) {
                                       DateParseHandling  = DateParseHandling.None,
                                       FloatParseHandling = FloatParseHandling.Decimal
                                   };

                if (JToken.ReadFrom(reader) is not JArray read)
                {
                    Error = "A message is a JSON array.";
                    return false;
                }

                if (reader.Read() && reader.TokenType != JsonToken.Comment)
                {
                    Error = "A message is one JSON array, and nothing after it.";
                    return false;
                }

                array = read;

            }
            catch (JsonException e)
            {
                Error = $"A message is a JSON array: {e.Message}";
                return false;
            }

            if (array.Count > 1 && array[1].Type == JTokenType.String)
            {
                var id = array[1].Value<String>()!;
                if (id.Length is >= 1 and <= MaxMessageIdLength)
                    MessageId = id;
            }

            if (array.Count == 0 || array[0].Type != JTokenType.Integer)
            {
                Error = "The first element of a message is its type: 2, 3 or 4.";
                return false;
            }

            Type = array[0].Value<Int32>();

            if (MessageId is null)
            {
                Error = $"The second element of a message is its id: a string of 1 to {MaxMessageIdLength} characters.";
                return false;
            }

            switch (Type)
            {

                case (Int32) OpenADRMessageType.Call:

                    if (array.Count != 4)
                    {
                        Error = "A request is [2, \"<id>\", \"<Action>\", {payload}].";
                        return false;
                    }

                    if (array[2].Type != JTokenType.String ||
                        array[2].Value<String>() is not { Length: >= 1 and <= MaxActionLength } action)
                    {
                        Error = $"The action of a request is a string of 1 to {MaxActionLength} characters.";
                        return false;
                    }

                    if (array[3] is not JObject callPayload)
                    {
                        Error = "The payload of a request is a JSON object.";
                        return false;
                    }

                    Frame = Call(MessageId, action, callPayload);
                    Error = null;
                    return true;

                case (Int32) OpenADRMessageType.CallResult:

                    if (array.Count != 3 || array[2] is not JObject resultPayload)
                    {
                        Error = "An answer is [3, \"<id>\", {payload}].";
                        return false;
                    }

                    Frame = Result(MessageId, resultPayload);
                    Error = null;
                    return true;

                case (Int32) OpenADRMessageType.CallError:

                    if (array.Count != 5 ||
                        array[2].Type != JTokenType.String ||
                        array[3].Type != JTokenType.String ||
                        array[4] is not JObject details)
                    {
                        Error = "An error is [4, \"<id>\", \"<Code>\", \"<Text>\", {details}].";
                        return false;
                    }

                    Frame = Failed(MessageId, array[2].Value<String>()!, array[3].Value<String>()!, details);
                    Error = null;
                    return true;

                default:
                    Error = $"There is no message of the type {Type}: 2 is a request, 3 an answer, 4 an error.";
                    return false;

            }

        }

        #endregion

        #region ToJSON() / ToText()

        /// <summary>
        /// This frame as the JSON array it goes as.
        /// </summary>
        public JArray ToJSON()

            => Type switch {
                   OpenADRMessageType.Call        => new JArray((Int32) Type, MessageId, Action  ?? "", Payload ?? new JObject()),
                   OpenADRMessageType.CallResult  => new JArray((Int32) Type, MessageId, Payload ?? new JObject()),
                   _                              => new JArray((Int32) Type, MessageId, ErrorCode ?? OpenADRMessageErrors.GenericError, ErrorDescription ?? "", ErrorDetails ?? new JObject())
               };

        /// <summary>
        /// This frame as the text message it goes as.
        /// </summary>
        public String ToText()
            => ToJSON().ToString(Formatting.None);

        #endregion

        #region (override) ToString()

        /// <summary>
        /// What this frame is, for the log.
        /// </summary>
        public override String ToString()

            => Type switch {
                   OpenADRMessageType.Call        => $"request '{Action}' ({MessageId})",
                   OpenADRMessageType.CallResult  => $"answer ({MessageId})",
                   _                              => $"error {ErrorCode} ({MessageId}): {ErrorDescription}"
               };

        #endregion

    }

}
