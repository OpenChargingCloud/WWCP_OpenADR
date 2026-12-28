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

using NUnit.Framework;

using Newtonsoft.Json.Linq;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3.tests.DataStructures
{

    /// <summary>
    /// Every object OpenADR 3.1 changed, read from JSON - the examples of its
    /// User Guide where it has one - written back, and read again to the same
    /// object; and the shapes of 3.0.1 that 3.1 no longer has, refused.
    /// </summary>
    [TestFixture]
    public class OpenADR31RoundTripTests
    {

        #region (helper) RoundTrip(JSON, TryParse, ToJSON)

        private delegate Boolean TryParser<T>(JObject JSON, out T? Value, out String? Error);

        /// <summary>
        /// Read the JSON, write the object, read that again: the same object,
        /// and the same JSON.
        /// </summary>
        private static T RoundTrip<T>(String JSON, TryParser<T> TryParse, Func<T, JObject> ToJSON)
            where T : class
        {

            Assert.That(TryParse(JObject.Parse(JSON), out var first, out var error), Is.True, error);

            var written = ToJSON(first!);

            Assert.That(TryParse(written, out var second, out error), Is.True, $"{error}: {written}");

            Assert.Multiple(() => {
                Assert.That(second,                                                    Is.EqualTo(first),            "read again, it is another object");
                Assert.That(JToken.DeepEquals(ToJSON(second!), written),               Is.True,                      "written again, it is other JSON");
            });

            return first!;

        }

        private static void Refused<T>(String JSON, TryParser<T> TryParse, String Because)
            => Assert.That(TryParse(JObject.Parse(JSON), out _, out _), Is.False, Because);

        #endregion


        #region Program

        [Test]
        public void Program_MinimalOfTheUserGuide()
        {

            // Example 7.2-2, with a date-time where the example has a time.
            var program = RoundTrip<Program>("""
                              { "createdDateTime": "2026-11-22T17:15:16.000Z", "id": "0", "objectType": "PROGRAM", "programName": "minimalProgram" }
                              """, Program.TryParse, program => program.ToJSON());

            Assert.Multiple(() => {
                Assert.That(program.ProgramName,         Is.EqualTo("minimalProgram"));
                Assert.That(program.Id?.ToString(),      Is.EqualTo("0"));
                Assert.That(program.Targets,             Is.Empty);
                Assert.That(program.Attributes,          Is.Empty);
            });

        }

        [Test]
        public void Program_WithEverything()
        {

            var program = RoundTrip<Program>("""
                              {
                                  "id": "p1", "createdDateTime": "2026-11-22T10:00:00.000Z", "modificationDateTime": "2026-11-22T11:00:00.000Z",
                                  "objectType": "PROGRAM", "programName": "ResTOU",
                                  "intervalPeriod": { "start": "2026-01-01T00:00:00.000Z", "duration": "P1Y" },
                                  "programDescriptions": [ { "URL": "https://www.example.org/a" }, { "URL": "https://www.example.org/b" } ],
                                  "payloadDescriptors": [ { "objectType": "EVENT_PAYLOAD_DESCRIPTOR", "payloadType": "PRICE", "units": "KWH", "currency": "EUR" },
                                                          { "objectType": "REPORT_PAYLOAD_DESCRIPTOR", "payloadType": "USAGE", "readingType": "DIRECT_READ", "units": "KWH" } ],
                                  "attributes": [ { "type": "PROGRAM_LONG_NAME", "values": [ "Residential Time of Use" ] },
                                                  { "type": "COUNTRY",           "values": [ "DE" ] },
                                                  { "type": "BINDING_EVENTS",    "values": [ false ] } ],
                                  "targets": [ "group1", "areaX" ]
                              }
                              """, Program.TryParse, program => program.ToJSON());

            Assert.Multiple(() => {
                Assert.That(program.ProgramDescriptions.Count(),                           Is.EqualTo(2));
                Assert.That(program.PayloadDescriptors.OfType<EventPayloadDescriptor>(),   Has.Exactly(1).Items);
                Assert.That(program.PayloadDescriptors.OfType<ReportPayloadDescriptor>(),  Has.Exactly(1).Items);
                Assert.That(program.Attributes.Count(),                                    Is.EqualTo(3));
                Assert.That(program.Targets,                                               Is.EquivalentTo(new[] { "group1", "areaX" }));
                Assert.That(program.IntervalPeriod?.Duration,                              Is.Not.Null);
            });

        }

        [Test]
        public void Program_TheFieldsOf301AreNotWritten()
        {

            Assert.That(Program.TryParse(JObject.Parse("""{ "programName": "p", "retailerName": "r", "programType": "PRICING_TARIFF", "localPrice": true }"""), out var program, out var error), Is.True, error);

            var json = program!.ToJSON();

            Assert.Multiple(() => {
                Assert.That(json["retailerName"],  Is.Null);
                Assert.That(json["programType"],   Is.Null);
                Assert.That(json["localPrice"],    Is.Null);
            });

        }

        [Test]
        public void Program_ADescriptionIsAnObjectWithAURL()
            => Refused<Program>("""{ "programName": "p", "programDescriptions": [ "https://www.example.org/a" ] }""", Program.TryParse, "a bare URL");

        [Test]
        public void Program_APayloadDescriptorWithoutObjectTypeIsRefused()
            => Refused<Program>("""{ "programName": "p", "payloadDescriptors": [ { "payloadType": "PRICE" } ] }""", Program.TryParse, "no objectType");

        #endregion

        #region Event

        [Test]
        public void Event_MinimalOfTheUserGuide()
        {

            // Example 7.2-4.
            var @event = RoundTrip<Event>("""
                             {
                                 "createdDateTime": "2026-11-22T14:13:26.000Z", "eventName": "simplePriceEvent", "id": "0",
                                 "intervalPeriod": { "duration": "PT1H", "start": "2023-02-10T00:00:00.000Z" },
                                 "intervals": [ { "id": 0, "payloads": [ { "type": "PRICE", "values": [ 0.17 ] } ] } ],
                                 "objectType": "EVENT", "programID": "0"
                             }
                             """, Event.TryParse, @event => @event.ToJSON());

            Assert.Multiple(() => {
                Assert.That(@event.Intervals.Single().Payloads.Single().Values.Single(), Is.EqualTo(0.17));
                Assert.That(@event.Duration,                                               Is.Null);
                Assert.That(@event.ToJSON()["duration"],                                   Is.Null);
            });

        }

        [Test]
        public void Event_WithTargetsAndDurationAndNoIntervals()
        {

            // Example 8.13-5, with a duration.
            var @event = RoundTrip<Event>("""
                             { "createdDateTime": "2026-11-22T12:22:12.000Z", "eventName": "EVENT_0999", "id": "0", "objectType": "EVENT",
                               "programID": "0", "targets": [ "ven_0999" ], "duration": "P9999Y" }
                             """, Event.TryParse, @event => @event.ToJSON());

            Assert.Multiple(() => {
                Assert.That(@event.Intervals,  Is.Empty);
                Assert.That(@event.Targets,    Is.EqualTo(new[] { "ven_0999" }));
                Assert.That(@event.Duration,   Is.Not.Null);
            });

        }

        [Test]
        public void Event_WithReportDescriptorsAndIntervalsWithoutStart()
        {

            var @event = RoundTrip<Event>("""
                             { "programID": "0", "id": "e1",
                               "intervalPeriod": { "start": "0001-01-01T00:00:00.000Z", "duration": "PT1H" },
                               "intervals": [ { "id": 0, "intervalPeriod": { "duration": "PT2H" }, "payloads": [ { "type": "DISPATCH_INSTRUCTION", "values": [ "load_reduction" ] } ] } ],
                               "reportDescriptors": [ { "payloadType": "USAGE", "reportIntervals": "OPEN_INTERVALS", "frequency": 0 } ] }
                             """, Event.TryParse, @event => @event.ToJSON());

            Assert.Multiple(() => {
                Assert.That(@event.Intervals.Single().IntervalPeriod?.Start,           Is.Null);
                Assert.That(@event.ReportDescriptors.Single().ReportIntervals,         Is.EqualTo(ReportIntervals.OPEN_INTERVALS));
            });

        }

        [Test]
        public void Event_TargetsAsValuesMapsOf301AreRefused()
            => Refused<Event>("""{ "programID": "0", "targets": [ { "type": "VEN_NAME", "values": [ "v" ] } ] }""", Event.TryParse, "a valuesMap target");

        [Test]
        public void Event_WithoutProgramIsRefused()
            => Refused<Event>("""{ "eventName": "e" }""", Event.TryParse, "no programID");

        #endregion

        #region Report

        [Test]
        public void Report_MinimalOfTheUserGuide()
        {

            // Example 7.2-6, with the clientID a VTN of 3.1 writes.
            var report = RoundTrip<Report>("""
                             { "clientName": "myClient", "createdDateTime": "2026-11-22T17:35:55.000Z", "eventID": "0", "id": "0",
                               "objectType": "REPORT", "reportName": "minimalReport", "resources": [], "clientID": "ven_client" }
                             """, Report.TryParse, report => report.ToJSON());

            Assert.Multiple(() => {
                Assert.That(report.ClientID,     Is.EqualTo("ven_client"));
                Assert.That(report.ClientName,   Is.EqualTo("myClient"));
                Assert.That(report.Resources,    Is.Empty);
            });

        }

        [Test]
        public void Report_WithResourcesAndPayloadDescriptors()
        {

            var report = RoundTrip<Report>("""
                             { "eventID": "e1", "clientName": "lc-1", "clientID": "lc-1", "reportName": "Received",
                               "payloadDescriptors": [ { "objectType": "REPORT_PAYLOAD_DESCRIPTOR", "payloadType": "IMPORT_CAPACITY_LIMIT", "units": "KW" } ],
                               "resources": [ { "resourceName": "pool",
                                                "intervals": [ { "id": 0, "intervalPeriod": { "start": "2026-11-22T10:00:00.000Z", "duration": "PT1H" },
                                                                 "payloads": [ { "type": "IMPORT_CAPACITY_LIMIT", "values": [ 44 ] } ] } ] } ] }
                             """, Report.TryParse, report => report.ToJSON());

            Assert.That(report.Resources.Single().Intervals.Single().Payloads.Single().Values.Single(), Is.EqualTo(44));

        }

        [Test]
        public void Report_AProgramIDIsNotWritten()
        {

            Assert.That(Report.TryParse(JObject.Parse("""{ "programID": "p", "eventID": "e", "clientName": "c", "resources": [] }"""), out var report, out var error), Is.True, error);
            Assert.That(report!.ToJSON()["programID"], Is.Null);

        }

        [Test]
        public void Report_AClientIDTooLongIsRefused()
            => Refused<Report>($$"""{ "eventID": "e", "clientName": "c", "resources": [], "clientID": "{{new String('x', 129)}}" }""", Report.TryParse, "a clientID of 129 characters");

        [Test]
        public void Report_WithoutEventIsRefused()
            => Refused<Report>("""{ "clientName": "c", "resources": [] }""", Report.TryParse, "no eventID");

        #endregion

        #region Subscription

        [Test]
        public void Subscription_WithProgramAndTargets()
        {

            var subscription = RoundTrip<Subscription>("""
                                   { "id": "s1", "createdDateTime": "2026-11-22T10:00:00.000Z", "objectType": "SUBSCRIPTION",
                                     "clientName": "myClient", "programID": "0", "clientID": "ven_client", "targets": [ "group1" ],
                                     "objectOperations": [ { "objects": [ "PROGRAM", "EVENT" ], "operations": [ "CREATE", "UPDATE", "DELETE" ],
                                                             "callbackUrl": "https://ven.example.org/hook", "bearerToken": "t" } ] }
                                   """, Subscription.TryParse, subscription => subscription.ToJSON());

            Assert.Multiple(() => {
                Assert.That(subscription.ProgramId?.ToString(),                               Is.EqualTo("0"));
                Assert.That(subscription.Targets,                                             Is.EqualTo(new[] { "group1" }));
                Assert.That(subscription.ObjectOperations.Single().Objects,                   Is.EqualTo(new[] { ObjectType.PROGRAM, ObjectType.EVENT }));
                Assert.That(subscription.ObjectOperations.Single().BearerToken,               Is.EqualTo("t"));
                Assert.That(subscription.ToJSON()["objectOperations"]?[0]?["callbackUrl"]?.Value<String>(), Is.EqualTo("https://ven.example.org/hook"));
            });

        }

        [Test]
        public void Subscription_AnOperationOf301IsRefused()
            => Refused<Subscription>("""
                   { "clientName": "c", "objectOperations": [ { "objects": [ "EVENT" ], "operations": [ "POST" ], "callbackUrl": "https://v.example.org/h" } ] }
                   """, Subscription.TryParse, "POST is no operation of 3.1");

        [Test]
        public void Subscription_TargetsAsValuesMapsOf301AreRefused()
            => Refused<Subscription>("""
                   { "clientName": "c", "targets": [ { "type": "GROUP", "values": [ "g" ] } ],
                     "objectOperations": [ { "objects": [ "EVENT" ], "operations": [ "CREATE" ], "callbackUrl": "https://v.example.org/h" } ] }
                   """, Subscription.TryParse, "a valuesMap target");

        #endregion

        #region VirtualEndNode

        [Test]
        public void VEN_AsAVTNAnswers()
        {

            var ven = RoundTrip<VirtualEndNode>("""
                          { "id": "0", "createdDateTime": "2026-11-22T10:00:00.000Z", "objectType": "VEN", "clientID": "ven_client",
                            "venName": "VENID_0999", "targets": [ "ven_0999", "group1" ],
                            "attributes": [ { "type": "DESCRIPTION", "values": [ "a charging pool" ] } ] }
                          """, VirtualEndNode.TryParse, ven => ven.ToJSON());

            Assert.Multiple(() => {
                Assert.That(ven.RequestObjectType,               Is.EqualTo(ObjectType.VEN));
                Assert.That(ven.ToJSON()["resources"],           Is.Null, "3.1's ven has no resources");
            });

        }

        [Test]
        public void VEN_TheRequestsOfBothWriters()
        {

            Assert.That(VirtualEndNode.TryParse(JObject.Parse("""{ "objectType": "BL_VEN_REQUEST", "clientID": "c", "venName": "v", "targets": [ "t" ] }"""),
                                                out var ven, out var error),
                        Is.True, error);

            var byTheBusinessLogic  = ven!.ToRequestJSON(ByTheBusinessLogic: true);
            var byTheVEN            = ven. ToRequestJSON(ByTheBusinessLogic: false);

            Assert.Multiple(() => {

                Assert.That(byTheBusinessLogic["objectType"]?.Value<String>(),   Is.EqualTo("BL_VEN_REQUEST"));
                Assert.That(byTheBusinessLogic["clientID"]?.Value<String>(),     Is.EqualTo("c"));
                Assert.That(byTheBusinessLogic["id"],                            Is.Null, "a request carries no metadata");
                Assert.That(VirtualEndNode.TryParse(byTheBusinessLogic, out _, out _), Is.True);

                Assert.That(byTheVEN["objectType"]?.Value<String>(),             Is.EqualTo("VEN_VEN_REQUEST"));
                Assert.That(byTheVEN["clientID"],                                Is.Null);
                Assert.That(byTheVEN["targets"],                                 Is.Null);
                Assert.That(VirtualEndNode.TryParse(byTheVEN, out _, out _),     Is.True);

            });

        }

        [Test]
        public void VEN_AnotherObjectTypeIsRefused()
            => Refused<VirtualEndNode>("""{ "objectType": "RESOURCE", "venName": "v" }""", VirtualEndNode.TryParse, "a resource is no ven");

        [Test]
        public void VEN_WithoutNameIsRefused()
            => Refused<VirtualEndNode>("""{ "objectType": "VEN_VEN_REQUEST" }""", VirtualEndNode.TryParse, "no venName");

        #endregion

        #region Resource

        [Test]
        public void Resource_TheRequestsOfBothWriters()
        {

            var resource = RoundTrip<Resource>("""
                               { "resourceName": "RESOURCE_0999", "objectType": "BL_RESOURCE_REQUEST", "clientID": "ven_client", "venID": "0", "targets": [ "resource_0999" ] }
                               """, Resource.TryParse, resource => resource.ToRequestJSON(ByTheBusinessLogic: true));

            var byTheVEN = resource.ToRequestJSON(ByTheBusinessLogic: false);

            Assert.Multiple(() => {
                Assert.That(byTheVEN["objectType"]?.Value<String>(),  Is.EqualTo("VEN_RESOURCE_REQUEST"));
                Assert.That(byTheVEN["venID"]?.Value<String>(),       Is.EqualTo("0"));
                Assert.That(byTheVEN["targets"],                      Is.Null);
                Assert.That(byTheVEN["clientID"],                     Is.Null);
            });

        }

        [Test]
        public void Resource_AVENGrantsItselfNoTargets()
            => Refused<Resource>("""{ "resourceName": "r", "objectType": "VEN_RESOURCE_REQUEST", "venID": "0", "targets": [ "t" ] }""", Resource.TryParse, "a VEN writes targets");

        [Test]
        public void Resource_TheBusinessLogicNamesTheClientID()
            => Refused<Resource>("""{ "resourceName": "r", "objectType": "BL_RESOURCE_REQUEST", "venID": "0" }""", Resource.TryParse, "no clientID");

        #endregion

        #region Notification

        [TestCase("CREATE")]
        [TestCase("READ")]
        [TestCase("UPDATE")]
        [TestCase("DELETE")]
        public void Notification_TheOperationsOf31(String Operation)
        {

            var notification = RoundTrip<Notification>($$"""
                                   { "objectType": "REPORT", "operation": "{{Operation}}",
                                     "object": { "id": "r1", "objectType": "REPORT", "eventID": "e", "clientName": "c", "clientID": "c", "resources": [] } }
                                   """, Notification.TryParse, notification => notification.ToJSON());

            Assert.That(notification.Operation.ToString(), Is.EqualTo(Operation));

        }

        [TestCase("GET")]
        [TestCase("POST")]
        [TestCase("PUT")]
        public void Notification_TheOperationsOf301AreRefused(String Operation)
            => Refused<Notification>($$"""
                   { "objectType": "EVENT", "operation": "{{Operation}}", "object": { "id": "0", "objectType": "EVENT", "programID": "0" } }
                   """, Notification.TryParse, $"{Operation} is no operation of 3.1");

        [Test]
        public void Notification_TargetsAsValuesMapsOf301AreRefused()
            => Refused<Notification>("""
                   { "objectType": "EVENT", "operation": "CREATE", "object": { "id": "0", "objectType": "EVENT", "programID": "0" },
                     "targets": [ { "type": "VEN_NAME", "values": [ "v" ] } ] }
                   """, Notification.TryParse, "a valuesMap target");

        #endregion

        #region Notifiers, topics and the auth server

        [Test]
        public void Notifiers_EveryAuthenticationOfMQTT()
        {

            foreach (var authentication in new[] {
                                               """{ "method": "ANONYMOUS" }""",
                                               """{ "method": "OAUTH2_BEARER_TOKEN", "username": "{clientID}" }""",
                                               """{ "method": "CERTIFICATE", "caCert": "ca", "clientCert": "cert", "clientKey": "key" }"""
                                           })
            {
                RoundTrip<NotifiersResponse>($$"""
                    { "WEBHOOK": true, "MQTT": { "URIS": [ "mqtts://broker.example.org" ], "serialization": "JSON", "authentication": {{authentication}} } }
                    """,
                    (JObject json, out NotifiersResponse? notifiers, out String? error) => NotifiersResponse.TryParse(json, out notifiers, out error),
                    notifiers => notifiers.ToJSON());
            }

        }

        [Test]
        public void Notifiers_WhatIsRefused()
        {

            Assert.Multiple(() => {
                Assert.That(NotifiersResponse.TryParse(JObject.Parse("""{ }"""), out _, out _),                                                                      Is.False, "no WEBHOOK");
                Assert.That(NotifiersResponse.TryParse(JObject.Parse("""{ "WEBHOOK": true, "MQTT": { "URIS": [ "x" ], "serialization": "JSON", "authentication": { "method": "ANONYMOUS" } } }"""), out _, out _),
                                                                                                                                                                      Is.False, "a relative URI");
                Assert.That(NotifiersResponse.TryParse(JObject.Parse("""{ "WEBHOOK": true, "MQTT": { "URIS": [], "serialization": "XML", "authentication": { "method": "ANONYMOUS" } } }"""), out _, out _),
                                                                                                                                                                      Is.False, "XML");
                Assert.That(NotifiersResponse.TryParse(JObject.Parse("""{ "WEBHOOK": true, "MQTT": { "URIS": [], "serialization": "JSON", "authentication": { "method": "CERTIFICATE" } } }"""), out _, out _),
                                                                                                                                                                      Is.False, "a certificate without its parts");
            });

        }

        [Test]
        public void Topics_OfTheDefinitions()
        {

            var topics = RoundTrip<NotifierTopicsResponse>("""
                             { "topics": { "ALL": "programs/+", "CREATE": "programs/create", "DELETE": "programs/delete", "UPDATE": "programs/update" } }
                             """,
                             (JObject json, out NotifierTopicsResponse? topics, out String? error) => NotifierTopicsResponse.TryParse(json, out topics, out error),
                             topics => topics.ToJSON());

            Assert.Multiple(() => {
                Assert.That(topics.All,   Is.EqualTo("programs/+"));
                Assert.That(NotifierTopicsResponse.TryParse(JObject.Parse("""{ "topics": { "CREATE": "c", "DELETE": "d" } }"""), out _, out _), Is.False, "no UPDATE");
            });

        }

        [Test]
        public void AuthServer_HasAnAbsoluteTokenURL()
        {

            var info = RoundTrip<AuthServerInfo>("""{ "tokenURL": "https://vtn.example.org/openadr3/auth/token" }""",
                                                 (JObject json, out AuthServerInfo? info, out String? error) => AuthServerInfo.TryParse(json, out info, out error),
                                                 info => info.ToJSON());

            Assert.Multiple(() => {
                Assert.That(info.TokenURL.Host,                                                                       Is.EqualTo("vtn.example.org"));
                Assert.That(AuthServerInfo.TryParse(JObject.Parse("""{ "tokenURL": "auth/token" }"""), out _, out _),  Is.False, "a relative URL");
                Assert.That(AuthServerInfo.TryParse(JObject.Parse("""{ }"""),                          out _, out _),  Is.False, "no URL");
            });

        }

        #endregion

        #region Descriptors and interval periods

        [Test]
        public void ReportPayloadDescriptor_SaysWhatItIs()
        {

            Assert.Multiple(() => {
                Assert.That(ReportPayloadDescriptor.TryParse(JObject.Parse("""{ "objectType": "REPORT_PAYLOAD_DESCRIPTOR", "payloadType": "USAGE", "readingType": "DIRECT_READ", "units": "KWH", "accuracy": 1, "confidence": 90 }"""), out var descriptor, out var error),
                            Is.True, error);
                Assert.That(ReportPayloadDescriptor.TryParse(descriptor!.ToJSON(), out var again, out error),                                                      Is.True, error);
                Assert.That(again,                                                                                                                                Is.EqualTo(descriptor));
                Assert.That(ReportPayloadDescriptor.TryParse(JObject.Parse("""{ "payloadType": "USAGE" }"""), out _, out _),                                     Is.True,  "no objectType, as openleadr-rs has it");
                Assert.That(ReportPayloadDescriptor.TryParse(JObject.Parse("""{ "objectType": "EVENT_PAYLOAD_DESCRIPTOR", "payloadType": "USAGE" }"""), out _, out _), Is.False, "an event payload descriptor");
            });

        }

        [Test]
        public void ReportDescriptor_WithEverything()
        {

            var descriptor = RoundTrip<ReportDescriptor>("""
                                 { "payloadType": "USAGE", "readingType": "DIRECT_READ", "units": "KWH", "targets": [ "a", "b" ], "aggregate": true,
                                   "startInterval": 0, "numIntervals": 4, "historical": false, "frequency": 0, "repeat": 2, "reportIntervals": "SUB_INTERVALS" }
                                 """, ReportDescriptor.TryParse, descriptor => descriptor.ToJSON());

            Assert.Multiple(() => {
                Assert.That(descriptor.ReportIntervals,  Is.EqualTo(ReportIntervals.SUB_INTERVALS));
                Assert.That(descriptor.Frequency,        Is.EqualTo(0), "an ad-hoc report");
                Assert.That(descriptor.Targets,          Is.EquivalentTo(new[] { "a", "b" }));
            });

        }

        [TestCase("""{ "start": "2026-11-22T10:00:00.000Z", "duration": "PT1H", "randomizeStart": "PT5M" }""")]
        [TestCase("""{ "duration": "PT1H" }""")]
        [TestCase("""{ "start": "0001-01-01T00:00:00.000Z", "duration": "P9999Y" }""")]
        public void IntervalPeriod_WithAndWithoutStart(String JSON)

            => RoundTrip<IntervalPeriod>(JSON, IntervalPeriod.TryParse, period => period.ToJSON());

        #endregion

        #region Targets

        [Test]
        public void Targets_WhatATargetIs()
        {

            Assert.Multiple(() => {
                Assert.That(Program.TryParse(JObject.Parse($$"""{ "programName": "p", "targets": [ "{{new String('t', 128)}}" ] }"""), out _, out _), Is.True,  "128 characters");
                Assert.That(Program.TryParse(JObject.Parse($$"""{ "programName": "p", "targets": [ "{{new String('t', 129)}}" ] }"""), out _, out _), Is.False, "129 characters");
                Assert.That(Program.TryParse(JObject.Parse("""{ "programName": "p", "targets": [ "" ] }"""),                       out _, out _), Is.False, "an empty target");
                Assert.That(Program.TryParse(JObject.Parse("""{ "programName": "p", "targets": [ 1 ] }"""),                        out _, out _), Is.False, "a number");
                Assert.That(Program.TryParse(JObject.Parse("""{ "programName": "p", "targets": "group1" }"""),                    out _, out _), Is.False, "no array");
                Assert.That(Program.TryParse(JObject.Parse("""{ "programName": "p", "targets": null }"""),                        out var p, out _), Is.True, "null, the default");
                Assert.That(p!.Targets,                                                                                                          Is.Empty);
            });

        }

        #endregion

    }

}
