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

using NUnit.Framework;

using Newtonsoft.Json.Linq;

using cloud.charging.open.protocols.OpenADRv3.Messaging;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3.tests.Messaging
{

    /// <summary>
    /// The JSON messages of OpenADR: their frames, how each action is the
    /// operation of the REST API it stands for and back, and the two ends of a
    /// connection asking and answering each other.
    /// </summary>
    [TestFixture]
    public class OpenADRMessagingTests
    {

        #region Frames

        [Test]
        public void AFrame_IsReadAndWrittenAsOCPPJHasIt()
        {

            var call    = OpenADRMessageFrame.Call  ("1", "GetEvents", new JObject(new JProperty("active", true)));
            var result  = OpenADRMessageFrame.Result("1", new JObject(new JProperty("events", new JArray())));
            var error   = OpenADRMessageFrame.Failed("1", "NotFound", "There is none.", new JObject(new JProperty("status", 404)));

            Assert.Multiple(() => {

                Assert.That(call.  ToText(), Is.EqualTo("""[2,"1","GetEvents",{"active":true}]"""));
                Assert.That(result.ToText(), Is.EqualTo("""[3,"1",{"events":[]}]"""));
                Assert.That(error. ToText(), Is.EqualTo("""[4,"1","NotFound","There is none.",{"status":404}]"""));

                foreach (var frame in new[] { call, result, error })
                {
                    Assert.That(OpenADRMessageFrame.TryParse(frame.ToText(), out var read, out var problem, out _, out _), Is.True, problem);
                    Assert.That(read!.ToText(), Is.EqualTo(frame.ToText()));
                }

            });

        }

        [TestCase("{}",                                         null,   null, "no array")]
        [TestCase("[]",                                         null,   null, "no type")]
        [TestCase("""["2","1","A",{}]""",                       "1",    null, "a type that is no number")]
        [TestCase("""[2,1,"A",{}]""",                           null,   2,    "an id that is no string")]
        [TestCase("""[2,"","A",{}]""",                          null,   2,    "an empty id")]
        [TestCase("""[2,"1234567890123456789012345678901234567","A",{}]""", null, 2, "an id of 37 characters")]
        [TestCase("""[2,"1","A"]""",                            "1",    2,    "a request without a payload")]
        [TestCase("""[2,"1","A",[]]""",                         "1",    2,    "a request whose payload is no object")]
        [TestCase("""[2,"1",7,{}]""",                           "1",    2,    "a request whose action is no string")]
        [TestCase("""[3,"1"]""",                                "1",    3,    "an answer without a payload")]
        [TestCase("""[4,"1","NotFound",{}]""",                  "1",    4,    "an error without its text")]
        [TestCase("""[5,"1",{}]""",                             "1",    5,    "a type there is none of")]
        [TestCase("""[2,"1","A",{}] [3,"1",{}]""",              null,   null, "two frames in one message")]
        public void WhatIsNoFrame_IsSaid(String Text, String? MessageId, Int32? Type, String What)
        {

            Assert.That(OpenADRMessageFrame.TryParse(Text, out var frame, out var error, out var messageId, out var type), Is.False, $"{What} was read as a frame.");

            Assert.Multiple(() => {
                Assert.That(frame,      Is.Null);
                Assert.That(error,      Is.Not.Null.And.Not.Empty);
                Assert.That(messageId,  Is.EqualTo(MessageId), What);
                Assert.That(type,       Is.EqualTo(Type),      What);
            });

        }

        #endregion

        #region Actions

        /// <summary>
        /// Every action of a VEN, as the operation of the REST API it stands for.
        /// </summary>
        [TestCase("GetPrograms",         """{"targets":["ven:a","b c"],"skip":0,"limit":50}""",  "GET",     "programs?targets=ven%3Aa,b%20c&skip=0&limit=50",  null)]
        [TestCase("GetProgram",          """{"programID":"p-1"}""",                              "GET",     "programs/p-1",                                    null)]
        [TestCase("GetEvents",           """{"programID":"p-1","active":true}""",                "GET",     "events?programID=p-1&active=true",                null)]
        [TestCase("GetEvent",            """{"eventID":"e/1"}""",                                "GET",     "events/e%2F1",                                    null)]
        [TestCase("GetVENs",             """{"venName":"lc"}""",                                 "GET",     "vens?venName=lc",                                 null)]
        [TestCase("GetVEN",              """{"venID":"0"}""",                                    "GET",     "vens/0",                                          null)]
        [TestCase("GetResources",        """{"venID":"0"}""",                                    "GET",     "resources?venID=0",                               null)]
        [TestCase("GetResource",         """{"resourceID":"r"}""",                               "GET",     "resources/r",                                     null)]
        [TestCase("GetReports",          """{"eventID":"e","clientName":"c"}""",                 "GET",     "reports?eventID=e&clientName=c",                  null)]
        [TestCase("GetReport",           """{"reportID":"r"}""",                                 "GET",     "reports/r",                                       null)]
        [TestCase("CreateReport",        """{"report":{"eventID":"e"}}""",                       "POST",    "reports",                                         """{"eventID":"e"}""")]
        [TestCase("UpdateReport",        """{"reportID":"r","report":{"eventID":"e"}}""",        "PUT",     "reports/r",                                       """{"eventID":"e"}""")]
        [TestCase("DeleteReport",        """{"reportID":"r"}""",                                 "DELETE",  "reports/r",                                       null)]
        [TestCase("GetSubscriptions",    """{"objects":["EVENT","REPORT"]}""",                   "GET",     "subscriptions?objects=EVENT,REPORT",              null)]
        [TestCase("GetSubscription",     """{"subscriptionID":"s"}""",                           "GET",     "subscriptions/s",                                 null)]
        [TestCase("CreateSubscription",  """{"subscription":{"clientName":"c"}}""",              "POST",    "subscriptions",                                   """{"clientName":"c"}""")]
        [TestCase("UpdateSubscription",  """{"subscriptionID":"s","subscription":{}}""",         "PUT",     "subscriptions/s",                                 "{}")]
        [TestCase("DeleteSubscription",  """{"subscriptionID":"s"}""",                           "DELETE",  "subscriptions/s",                                 null)]
        [TestCase("GetNotifiers",        "{}",                                                   "GET",     "notifiers",                                       null)]
        public void EveryAction_IsTheOperationOfTheRESTAPI(String Action, String Payload, String Method, String PathAndQuery, String? Body)
        {

            var route = OpenADRActions.RouteOf(Action);

            Assert.That(route, Is.Not.Null, $"There is no route of '{Action}'.");

            Assert.That(OpenADRActions.TryToHTTPRequest(route!, JObject.Parse(Payload), out var method, out var pathAndQuery, out var body, out var error), Is.True, error);

            Assert.Multiple(() => {
                Assert.That(method,        Is.EqualTo(Method));
                Assert.That(pathAndQuery,  Is.EqualTo(PathAndQuery));
                Assert.That(body,          Is.EqualTo(Body));
            });

        }

        [Test]
        public void EveryRoute_IsOfAnActionOfItsOwn_AndNotifyIsNone()
        {

            Assert.Multiple(() => {
                Assert.That(OpenADRActions.Routes.Select(route => route.Action), Is.Unique);
                Assert.That(OpenADRActions.Routes,                               Has.Count.EqualTo(19));
                Assert.That(OpenADRActions.RouteOf(OpenADRActions.Notify),       Is.Null, "Notify is the VTN's to send, not a VEN's to ask.");
                Assert.That(OpenADRActions.RouteOf("getEvents"),                 Is.Null, "An action is named as it is.");
            });

        }

        [TestCase("GetEvents",     """{"activ":true}""",               "a property the action does not take")]
        [TestCase("GetEvent",      "{}",                               "no id")]
        [TestCase("GetEvent",      """{"eventID":7}""",                "an id that is no string")]
        [TestCase("GetEvent",      """{"eventID":""}""",               "an empty id")]
        [TestCase("CreateReport",  "{}",                               "no body")]
        [TestCase("CreateReport",  """{"report":[]}""",                "a body that is no object")]
        [TestCase("GetEvents",     """{"active":{"x":1}}""",           "a query parameter that is an object")]
        [TestCase("GetEvents",     """{"targets":["a",1]}""",          "a list that is not of strings")]
        [TestCase("GetNotifiers",  """{"skip":0}""",                   "anything for an action that takes nothing")]
        public void WhatAnActionDoesNotTake_IsAFormationViolation(String Action, String Payload, String What)
        {

            Assert.That(OpenADRActions.TryToHTTPRequest(OpenADRActions.RouteOf(Action)!, JObject.Parse(Payload), out _, out _, out _, out var error), Is.False, $"{What} was taken.");
            Assert.That(error, Is.Not.Null.And.Not.Empty);

        }

        [Test]
        public void TheAnswerOfTheRESTAPI_IsTheAnswer()
        {

            var list        = OpenADRActions.FromHTTPResponse(OpenADRActions.RouteOf("GetEvents")!,    200, """[{"id":"e"}]""");
            var oneObject   = OpenADRActions.FromHTTPResponse(OpenADRActions.RouteOf("GetEvent")!,     200, """{"id":"e"}""");
            var created     = OpenADRActions.FromHTTPResponse(OpenADRActions.RouteOf("CreateReport")!, 201, """{"id":"r"}""");
            var empty       = OpenADRActions.FromHTTPResponse(OpenADRActions.RouteOf("GetNotifiers")!, 200, null);
            var notAList    = OpenADRActions.FromHTTPResponse(OpenADRActions.RouteOf("GetEvents")!,    200, """{"id":"e"}""");

            Assert.Multiple(() => {
                Assert.That(OpenADRActions.ListOf("GetEvents", list.Payload!).Select(e => e["id"]?.Value<String>()), Is.EqualTo(new[] { "e" }));
                Assert.That(oneObject.Payload?["id"]?.Value<String>(),  Is.EqualTo("e"));
                Assert.That(created.  Payload?["id"]?.Value<String>(),  Is.EqualTo("r"));
                Assert.That(empty.    Succeeded,                        Is.True);
                Assert.That(notAList. ErrorCode,                        Is.EqualTo(OpenADRMessageErrors.InternalError));
            });

        }

        /// <summary>
        /// An answer without its list is not taken for an empty list: there is a
        /// difference between no events and not being told of any.
        /// </summary>
        [TestCase("""{}""")]
        [TestCase("""{"events":null}""")]
        [TestCase("""{"events":{}}""")]
        [TestCase("""{"event":[]}""")]
        public void AnAnswerWithoutItsList_IsNoEmptyList(String Payload)
        {

            Assert.Multiple(() => {

                Assert.That(() => OpenADRActions.ListOf("GetEvents", JObject.Parse(Payload)),
                            Throws.TypeOf<OpenADRMessageException>().With.Message.Contains("'events'"));

                Assert.That(OpenADRActions.ListOf("GetEvents", JObject.Parse("""{"events":[]}""")),  Is.Empty);

                Assert.That(() => OpenADRActions.ListOf("GetEvent",  JObject.Parse(Payload)),  Throws.ArgumentException);

            });

        }

        [TestCase(400, "BadRequest")]
        [TestCase(401, "Unauthorized")]
        [TestCase(403, "Forbidden")]
        [TestCase(404, "NotFound")]
        [TestCase(409, "Conflict")]
        [TestCase(422, "GenericError")]
        [TestCase(500, "InternalError")]
        [TestCase(501, "NotImplemented")]
        public void AnHTTPError_IsAnErrorOfItsCode_WithTheProblem(Int32 Status, String Code)
        {

            var outcome = OpenADRActions.FromHTTPResponse(OpenADRActions.RouteOf("GetEvent")!, Status, """{"type":"about:blank","title":"T","detail":"What went wrong."}""");
            var bare    = OpenADRActions.FromHTTPResponse(OpenADRActions.RouteOf("GetEvent")!, Status, "not JSON");

            Assert.Multiple(() => {
                Assert.That(outcome.Succeeded,                                   Is.False);
                Assert.That(outcome.ErrorCode,                                   Is.EqualTo(Code));
                Assert.That(outcome.ErrorDescription,                            Is.EqualTo("What went wrong."));
                Assert.That(outcome.Status,                                      Is.EqualTo(Status));
                Assert.That(outcome.ErrorDetails?["title"]?.Value<String>(),     Is.EqualTo("T"));
                Assert.That(bare.   ErrorCode,                                   Is.EqualTo(Code));
                Assert.That(bare.   Status,                                      Is.EqualTo(Status));
            });

        }

        [Test]
        public void ARequest_IsMadeOfItsIdItsBodyAndItsQuery()
        {

            var request = OpenADRActions.Request(OpenADRActions.UpdateReport, "r-1", new JObject(new JProperty("eventID", "e")), [ new ("skip", null) ]);

            Assert.That(request.ToString(Newtonsoft.Json.Formatting.None), Is.EqualTo("""{"reportID":"r-1","report":{"eventID":"e"}}"""));
            Assert.That(() => OpenADRActions.Request(OpenADRActions.GetEvent),  Throws.ArgumentNullException, "an action on one without its id");
            Assert.That(() => OpenADRActions.Request("Notify"),                 Throws.ArgumentException,     "an action that is none of a VEN's");

        }

        #endregion

        #region Endpoints

        /// <summary>
        /// Two ends wired to each other, as over a connection: what one sends
        /// the other receives.
        /// </summary>
        private static (OpenADRMessageEndpoint VEN, OpenADRMessageEndpoint VTN, ConcurrentQueue<String> ToVTN) APair(Func<String, JObject, CancellationToken, Task<OpenADRCallOutcome>>? VTN,
                                                                                                                  Func<String, JObject, CancellationToken, Task<OpenADRCallOutcome>>? VEN = null)
        {

            OpenADRMessageEndpoint? ven = null;
            OpenADRMessageEndpoint? vtn = null;
            var toVTN = new ConcurrentQueue<String>();

            ven = new OpenADRMessageEndpoint("VEN", async (text, _) => { toVTN.Enqueue(text); await vtn!.ReceiveAsync(text); return true; }, VEN, TimeSpan.FromSeconds(5));
            vtn = new OpenADRMessageEndpoint("VTN", async (text, _) => {                       await ven!.ReceiveAsync(text); return true; }, VTN, TimeSpan.FromSeconds(5));

            return (ven, vtn, toVTN);

        }

        [Test]
        public async Task AnEnd_AsksAndIsAnswered_InBothDirections()
        {

            var (ven, vtn, _) = APair((action, payload, _) => Task.FromResult(action == "GetEvents"
                                                                                  ? OpenADRCallOutcome.Ok(new JObject(new JProperty("events", new JArray(payload["active"]))))
                                                                                  : OpenADRCallOutcome.Fail(OpenADRMessageErrors.NotFound, "none", new JObject(new JProperty("status", 404)))),
                                      (action, payload, _) => Task.FromResult(OpenADRCallOutcome.Ok(new JObject(new JProperty("told", payload["operation"])))));

            var events    = await ven.AskAsync("GetEvents", new JObject(new JProperty("active", true)));
            var notFound  = await ven.AskAsync("GetEvent",  new JObject(new JProperty("eventID", "x")));
            var told      = await vtn.AskAsync("Notify",    new JObject(new JProperty("operation", "CREATE")));

            Assert.Multiple(() => {
                Assert.That(events.  Payload?["events"]?[0]?.Value<Boolean>(),  Is.True);
                Assert.That(notFound.ErrorCode,                                 Is.EqualTo(OpenADRMessageErrors.NotFound));
                Assert.That(notFound.Status,                                    Is.EqualTo(404));
                Assert.That(told.    Payload?["told"]?.Value<String>(),         Is.EqualTo("CREATE"));
                Assert.That(ven.Waiting,                                        Is.Zero);
                Assert.That(vtn.RequestsReceived,                               Is.EqualTo(2));
            });

        }

        [Test]
        public async Task AHandlerThatAsksBack_DoesNotWaitForEver()
        {

            // The VTN answers a request only after it asked the VEN something
            // over the same connection: a handler that ran in the message it
            // came in would wait for an answer queued behind itself.
            OpenADRMessageEndpoint? vtnEnd = null;

            var (ven, vtn, _) = APair(async (action, payload, cancellationToken) => {
                                          var told = await vtnEnd!.AskAsync("Notify", [], CancellationToken: cancellationToken);
                                          return OpenADRCallOutcome.Ok(new JObject(new JProperty("toldFirst", told.Succeeded)));
                                      },
                                      (action, payload, _) => Task.FromResult(OpenADRCallOutcome.Ok([])));

            vtnEnd = vtn;

            var answer = await ven.AskAsync("CreateSubscription", []);

            Assert.That(answer.Payload?["toldFirst"]?.Value<Boolean>(), Is.True);

        }

        [Test]
        public async Task WhatIsWrong_IsAnswered_AndWhatAnswersNothing_IsLeft()
        {

            var answers = new ConcurrentQueue<String>();
            var vtn     = new OpenADRMessageEndpoint("VTN", (text, _) => { answers.Enqueue(text); return Task.FromResult(true); }, null);
            var noted   = new ConcurrentQueue<String>();

            vtn.OnProblem = noted.Enqueue;

            await vtn.ReceiveAsync("no JSON");
            await vtn.ReceiveAsync("""[5,"a",{}]""");
            await vtn.ReceiveAsync("""[2,"b","GetEvents"]""");
            await vtn.ReceiveAsync("""[2,"c","GetEvents",{}]""");
            await vtn.ReceiveAsync("""[3,"d",{}]""");
            await vtn.ReceiveAsync("""[4,"e","X","y",{}]""");
            await vtn.ReceiveAsync("""[3,"f"]""");

            for (var i = 0; i < 100 && answers.Count < 4; i++)
                await Task.Delay(20);

            var frames = answers.Select(JArray.Parse).ToArray();

            Assert.Multiple(() => {
                Assert.That(frames, Has.Length.EqualTo(4), String.Join(" | ", answers));
                Assert.That(frames.Select(frame => $"{frame[1]}:{frame[2]}"), Is.EquivalentTo(new[] {
                                                                                  "-1:RpcFrameworkError",
                                                                                  "a:MessageTypeNotSupported",
                                                                                  "b:FormationViolation",
                                                                                  "c:NotImplemented"
                                                                              }));
                Assert.That(noted, Has.Count.GreaterThanOrEqualTo(3), "What answers nothing asked is said.");
            });

        }

        [Test]
        public async Task ARequest_FailsWhenNoAnswerComes_OrTheConnectionEnds()
        {

            var silent  = new OpenADRMessageEndpoint("VEN", (text, _) => Task.FromResult(true), null, TimeSpan.FromMilliseconds(200));
            var refused = new OpenADRMessageEndpoint("VEN", (text, _) => Task.FromResult(false), null);

            await Assert.ThrowsAsync<OpenADRMessageException>(() => silent. AskAsync("GetEvents", []), "no answer");
            await Assert.ThrowsAsync<OpenADRMessageException>(() => refused.AskAsync("GetEvents", []), "not sent");

            var waiting = new OpenADRMessageEndpoint("VEN", (text, _) => Task.FromResult(true), null, TimeSpan.FromSeconds(30));
            var asked   = waiting.AskAsync("GetEvents", []);

            await Task.Delay(50);
            waiting.End("the connection ended");

            var ended = await Assert.ThrowsAsync<OpenADRMessageException>(async () => await asked);

            Assert.That(ended!.Message, Does.Contain("the connection ended"));

            await Assert.ThrowsAsync<OpenADRMessageException>(() => waiting.AskAsync("GetEvents", []), "asked after the end");

        }

        #endregion

    }

}
