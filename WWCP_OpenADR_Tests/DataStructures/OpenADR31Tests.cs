/*
 * Copyright (c) 2014-2027 GraphDefined GmbH <achim.friedland@graphdefined.com>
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

using OpenADRValueType = cloud.charging.open.protocols.OpenADRv3.ValueType;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3.tests.DataStructures
{

    /// <summary>
    /// The objects of OpenADR 3.1, read from the examples of its User Guide
    /// and written back: targets as strings, a clientID on what a VEN owns,
    /// the request variants of ven and resource, a report without programID,
    /// an event without intervals, the program attributes, and the notifiers.
    /// </summary>
    /// <remarks>
    /// The createdDateTime of the examples is a time of day ("17:15:16"),
    /// which is no date-time; the tests give a full one.
    /// </remarks>
    [TestFixture]
    public class OpenADR31Tests
    {

        #region TheVersionIs310()

        /// <summary>
        /// What this library speaks.
        /// </summary>
        [Test]
        public void TheVersionIs310()
        {
            Assert.That(Version.String, Is.EqualTo("v3.1.0"));
        }

        #endregion


        #region AProgramKeepsItsTargetsAndAttributes()

        /// <summary>
        /// A program of 3.1: what 3.0.1 had as its own fields are attributes,
        /// and its targets are strings.
        /// </summary>
        [Test]
        public void AProgramKeepsItsTargetsAndAttributes()
        {

            var json = JObject.Parse("""
                {
                    "id":                   "0",
                    "createdDateTime":      "2026-11-22T17:15:16.000Z",
                    "modificationDateTime": "2026-11-22T17:15:16.000Z",
                    "objectType":           "PROGRAM",
                    "programName":          "PROGRAM_0999",
                    "programDescriptions":  [ { "URL": "https://www.example.org/program" } ],
                    "attributes":           [ { "type": "RETAILER_NAME", "values": [ "DSO-1" ] },
                                              { "type": "LOCAL",         "values": [ true ] } ],
                    "targets":              [ "group1", "areaX" ]
                }
                """);

            Assert.That(Program.TryParse(json, out var program, out var error), Is.True, error);

            Assert.Multiple(() => {
                Assert.That(program!.ProgramName,                                         Is.EqualTo("PROGRAM_0999"));
                Assert.That(program.Targets,                                              Is.EquivalentTo(new[] { "group1", "areaX" }));
                Assert.That(program.Attributes.Select(attribute => attribute.Type.ToString()),
                                                                                          Is.EquivalentTo(new[] { "RETAILER_NAME", "LOCAL" }));
                Assert.That(program.ProgramDescriptions.Single().ToString(),              Is.EqualTo("https://www.example.org/program"));
            });

            var written = program!.ToJSON();

            Assert.Multiple(() => {
                Assert.That(written["targets"],                                           Is.EqualTo(new JArray("group1", "areaX")).Using<JToken>(JToken.EqualityComparer));
                Assert.That(written["programDescriptions"]?[0]?["URL"]?.Value<String>(),  Is.EqualTo("https://www.example.org/program"));
                Assert.That(written["retailerName"],                                      Is.Null, "3.0.1's fields are gone");
                Assert.That(Program.TryParse(written, out var again, out _),              Is.True);
                Assert.That(again,                                                        Is.EqualTo(program));
            });

        }

        #endregion

        #region ATargetIsAString()

        /// <summary>
        /// A valuesMap where a target is, as 3.0.1 wrote it, is refused.
        /// </summary>
        [Test]
        public void ATargetIsAString()
        {

            var json = JObject.Parse("""
                {
                    "programName": "p",
                    "targets":     [ { "type": "VEN_NAME", "values": [ "ven-1" ] } ]
                }
                """);

            Assert.That(Program.TryParse(json, out _, out var error), Is.False);
            Assert.That(error,                                       Does.Contain("targets"));

        }

        #endregion

        #region AnEventMayHaveNoIntervals()

        /// <summary>
        /// Example 8.13-4: an event with targets and without intervals, and
        /// an event with a duration.
        /// </summary>
        [Test]
        public void AnEventMayHaveNoIntervals()
        {

            var json = JObject.Parse("""
                {
                    "programID": "0",
                    "eventName": "EVENT_0999",
                    "targets":   [ "ven_0999" ],
                    "duration":  "PT12H"
                }
                """);

            Assert.That(Event.TryParse(json, out var @event, out var error), Is.True, error);

            Assert.Multiple(() => {
                Assert.That(@event!.Intervals,                    Is.Empty);
                Assert.That(@event.Targets,                       Is.EqualTo(new[] { "ven_0999" }));
                Assert.That(@event.Duration,                      Is.EqualTo(TimeSpan.FromHours(12)));
                Assert.That(@event.ToJSON()["intervals"],         Is.Null, "no intervals are written as none");
                Assert.That(@event.ToJSON()["duration"]?.Value<String>(),
                                                                  Is.EqualTo("PT12H"));
            });

        }

        #endregion

        #region AnIntervalPeriodMayHaveNoStart()

        /// <summary>
        /// An interval of 7.3: only a duration, following the one before.
        /// </summary>
        [Test]
        public void AnIntervalPeriodMayHaveNoStart()
        {

            Assert.That(IntervalPeriod.TryParse(JObject.Parse("""{ "duration": "PT2H" }"""), out var period, out var error), Is.True, error);

            Assert.Multiple(() => {
                Assert.That(period!.Start,              Is.Null);
                Assert.That(period.ToJSON()["start"],   Is.Null);
            });

        }

        #endregion

        #region AReportHasAClientIDAndNoProgramID()

        /// <summary>
        /// Examples 7.2-5 and 7.2-6: a report as a VEN sends it, and as a VTN
        /// answers with it, with the clientID the VTN wrote.
        /// </summary>
        [Test]
        public void AReportHasAClientIDAndNoProgramID()
        {

            var sent = JObject.Parse("""
                {
                    "reportName": "minimalReport",
                    "eventID":    "0",
                    "clientName": "myClient",
                    "resources":  []
                }
                """);

            Assert.That(Report.TryParse(sent, out var report, out var error), Is.True, error);
            Assert.That(report!.ClientID,                                     Is.Null, "a VEN does not send it");

            var answered = new Report(report.EventId,
                                      report.ClientName,
                                      report.Resources,
                                      report.ReportName,
                                      ClientID:  "ven_client",
                                      Id:        Report_Id.Parse("0"));

            var json = answered.ToJSON();

            Assert.Multiple(() => {
                Assert.That(json["clientID"]?.Value<String>(),  Is.EqualTo("ven_client"));
                Assert.That(json["programID"],                  Is.Null);
                Assert.That(Report.TryParse(json, out var again, out _), Is.True);
                Assert.That(again!.ClientID,                    Is.EqualTo("ven_client"));
            });

        }

        #endregion

        #region TheBusinessLogicWritesAVenWithTargets()

        /// <summary>
        /// Example 8.13-1: the business logic grants a VEN targets.
        /// </summary>
        [Test]
        public void TheBusinessLogicWritesAVenWithTargets()
        {

            var json = JObject.Parse("""
                {
                    "venName":    "VENID_0999",
                    "objectType": "BL_VEN_REQUEST",
                    "clientID":   "ven_client",
                    "targets":    [ "ven_0999", "group1", "areaX" ]
                }
                """);

            Assert.That(VirtualEndNode.TryParse(json, out var ven, out var error), Is.True, error);

            Assert.Multiple(() => {
                Assert.That(ven!.VenName,                                 Is.EqualTo("VENID_0999"));
                Assert.That(ven.ClientID,                                 Is.EqualTo("ven_client"));
                Assert.That(ven.Targets,                                  Is.EquivalentTo(new[] { "ven_0999", "group1", "areaX" }));
                Assert.That(ven.RequestObjectType,                        Is.EqualTo(ObjectType.BL_VEN_REQUEST));
                Assert.That(ven.ToJSON()["objectType"]?.Value<String>(),  Is.EqualTo("VEN"), "what a VTN answers with");
                Assert.That(ven.ToRequestJSON(true)["objectType"]?.Value<String>(),
                                                                          Is.EqualTo("BL_VEN_REQUEST"));
                Assert.That(ven.ToRequestJSON(false)["targets"],          Is.Null, "a VEN writes no targets");
                Assert.That(ven.ToRequestJSON(false)["clientID"],         Is.Null, "a VEN writes no clientID");
            });

        }

        #endregion

        #region AVenMayNotGrantItselfTargets()

        /// <summary>
        /// A VEN_VEN_REQUEST with targets or a clientID is refused: only the
        /// business logic grants targets, and the VTN takes the clientID from
        /// the token.
        /// </summary>
        [Test]
        public void AVenMayNotGrantItselfTargets()
        {

            Assert.Multiple(() => {

                Assert.That(VirtualEndNode.TryParse(JObject.Parse("""
                                { "venName": "v", "objectType": "VEN_VEN_REQUEST", "targets": [ "group1" ] }
                                """), out _, out _),                                 Is.False);

                Assert.That(VirtualEndNode.TryParse(JObject.Parse("""
                                { "venName": "v", "objectType": "VEN_VEN_REQUEST", "clientID": "someone-else" }
                                """), out _, out _),                                 Is.False);

                Assert.That(VirtualEndNode.TryParse(JObject.Parse("""
                                { "venName": "v", "objectType": "BL_VEN_REQUEST" }
                                """), out _, out _),                                 Is.False, "the business logic names the clientID");

                Assert.That(VirtualEndNode.TryParse(JObject.Parse("""
                                { "venName": "v", "objectType": "VEN_VEN_REQUEST" }
                                """), out _, out var error),                         Is.True,  error);

            });

        }

        #endregion

        #region AResourceNamesItsVen()

        /// <summary>
        /// Examples 8.13-2 and 8.13-7: a resource is an object of its own, and
        /// names the ven it is of.
        /// </summary>
        [Test]
        public void AResourceNamesItsVen()
        {

            var request = JObject.Parse("""
                {
                    "resourceName": "RESOURCE_0999",
                    "objectType":   "BL_RESOURCE_REQUEST",
                    "clientID":     "ven_client",
                    "venID":        "0",
                    "targets":      [ "resource_0999" ]
                }
                """);

            Assert.That(Resource.TryParse(request, out var resource, out var error), Is.True, error);

            var answered = JObject.Parse("""
                {
                    "clientID":        "ven_client",
                    "createdDateTime": "2026-11-22T12:21:14.000Z",
                    "id":              "0",
                    "objectType":      "RESOURCE",
                    "resourceName":    "RESOURCE_0999",
                    "targets":         [ "resource_0999" ],
                    "venID":           "0"
                }
                """);

            Assert.That(Resource.TryParse(answered, out var read, out error), Is.True, error);

            Assert.Multiple(() => {
                Assert.That(resource!.VirtualEndNodeId.ToString(),       Is.EqualTo("0"));
                Assert.That(read!.ToJSON()["objectType"]?.Value<String>(), Is.EqualTo("RESOURCE"));
                Assert.That(read.ToJSON()["venID"]?.Value<String>(),     Is.EqualTo("0"));
                Assert.That(Resource.TryParse(JObject.Parse("""{ "resourceName": "r" }"""), out _, out _),
                                                                         Is.False, "without its venID");
            });

        }

        #endregion

        #region ASubscriptionNeedsNoProgram()

        /// <summary>
        /// A subscription of 3.1: its programID is optional, its operations are
        /// CREATE, READ, UPDATE and DELETE.
        /// </summary>
        [Test]
        public void ASubscriptionNeedsNoProgram()
        {

            var json = JObject.Parse("""
                {
                    "clientName":       "myClient",
                    "objectOperations": [ {
                        "objects":     [ "EVENT" ],
                        "operations":  [ "CREATE", "UPDATE" ],
                        "callbackUrl": "https://ven.example.org/notifications",
                        "bearerToken": null
                    } ],
                    "clientID":         "ven_client"
                }
                """);

            Assert.That(Subscription.TryParse(json, out var subscription, out var error), Is.True, error);

            Assert.Multiple(() => {
                Assert.That(subscription!.ProgramId,                          Is.Null);
                Assert.That(subscription.ClientID,                            Is.EqualTo("ven_client"));
                Assert.That(subscription.ObjectOperations.Single().Operations, Is.EquivalentTo(new[] { Operation.CREATE, Operation.UPDATE }));
                Assert.That(subscription.ToJSON()["programID"],               Is.Null);
            });

        }

        #endregion

        #region ANotificationSaysWhatWasDone()

        /// <summary>
        /// A notification of 3.1: CREATE where 3.0.1 said POST, and targets
        /// as strings.
        /// </summary>
        [Test]
        public void ANotificationSaysWhatWasDone()
        {

            var json = JObject.Parse("""
                {
                    "objectType": "EVENT",
                    "operation":  "CREATE",
                    "object":     { "id": "0", "objectType": "EVENT", "programID": "0", "targets": [ "ven_0999" ] },
                    "targets":    [ "ven_0999" ]
                }
                """);

            Assert.That(Notification.TryParse(json, out var notification, out var error), Is.True, error);

            Assert.Multiple(() => {
                Assert.That(notification!.Operation,                  Is.EqualTo(Operation.CREATE));
                Assert.That(notification.Targets,                     Is.EqualTo(new[] { "ven_0999" }));
                Assert.That(notification.ToJSON()["operation"]?.Value<String>(),
                                                                      Is.EqualTo("CREATE"));
            });

        }

        #endregion

        #region APayloadDescriptorSaysWhatItIs()

        /// <summary>
        /// The objectType of a payload descriptor is required since 3.1: it is
        /// always written, and read without, as openleadr-rs leaves it out.
        /// </summary>
        [Test]
        public void APayloadDescriptorSaysWhatItIs()
        {

            Assert.Multiple(() => {
                Assert.That(EventPayloadDescriptor.TryParse(JObject.Parse("""{ "payloadType": "PRICE" }"""), out var without, out var problem),
                            Is.True, problem);
                Assert.That(without?.ToJSON()["objectType"]?.Value<String>(),
                            Is.EqualTo("EVENT_PAYLOAD_DESCRIPTOR"));
                Assert.That(EventPayloadDescriptor.TryParse(JObject.Parse("""{ "objectType": "EVENT_PAYLOAD_DESCRIPTOR", "payloadType": "PRICE" }"""), out _, out var error),
                            Is.True, error);
                Assert.That(EventPayloadDescriptor.TryParse(JObject.Parse("""{ "objectType": "REPORT_PAYLOAD_DESCRIPTOR", "payloadType": "PRICE" }"""), out _, out _),
                            Is.False, "a report payload descriptor is not an event payload descriptor");
            });

        }

        #endregion

        #region AReportDescriptorHasReportIntervals()

        /// <summary>
        /// reportIntervals is new in 3.1, INTERVALS by default.
        /// </summary>
        [Test]
        public void AReportDescriptorHasReportIntervals()
        {

            Assert.That(ReportDescriptor.TryParse(JObject.Parse("""{ "payloadType": "USAGE", "reportIntervals": "SUB_INTERVALS", "targets": [ "a" ] }"""),
                                                  out var descriptor,
                                                  out var error),
                        Is.True, error);

            Assert.Multiple(() => {
                Assert.That(descriptor!.ReportIntervals,                           Is.EqualTo(ReportIntervals.SUB_INTERVALS));
                Assert.That(descriptor.Targets,                                    Is.EqualTo(new[] { "a" }));
                Assert.That(descriptor.ToJSON()["reportIntervals"]?.Value<String>(), Is.EqualTo("SUB_INTERVALS"));
                Assert.That(new ReportDescriptor(PayloadType.Parse("USAGE")).ToJSON()["reportIntervals"],
                                                                                   Is.Null, "the default is not written");
            });

        }

        #endregion

        #region TheNotifiersOfAVTN()

        /// <summary>
        /// The example of "GET /notifiers" in the Definitions.
        /// </summary>
        [Test]
        public void TheNotifiersOfAVTN()
        {

            var json = JObject.Parse("""
                {
                    "MQTT": {
                        "URIS":           [ "mqtts://broker.vtn.company.com" ],
                        "authentication": { "method": "ANONYMOUS" },
                        "serialization":  "JSON"
                    },
                    "WEBHOOK": true
                }
                """);

            Assert.That(NotifiersResponse.TryParse(json, out var notifiers, out var error), Is.True, error);

            Assert.Multiple(() => {
                Assert.That(notifiers!.WebHook,                         Is.True);
                Assert.That(notifiers.MQTT!.URIs.Single().ToString(),   Is.EqualTo("mqtts://broker.vtn.company.com/"));
                Assert.That(notifiers.MQTT.Authentication.Method,       Is.EqualTo(MQTTNotifierAuthentication.ANONYMOUS));
                Assert.That(new NotifiersResponse().ToJSON().ToString(Newtonsoft.Json.Formatting.None),
                                                                        Is.EqualTo("""{"WEBHOOK":true}"""));
            });

        }

        #endregion

        #region TheProgramAttributesAreValueTypes()

        /// <summary>
        /// What 3.0.1's program fields became.
        /// </summary>
        [Test]
        public void TheProgramAttributesAreValueTypes()
        {

            Assert.Multiple(() => {
                Assert.That(OpenADRValueType.PROGRAM_LONG_NAME.ToString(), Is.EqualTo("PROGRAM_LONG_NAME"));
                Assert.That(OpenADRValueType.LOCAL.            ToString(), Is.EqualTo("LOCAL"));
                Assert.That(OpenADRValueType.DISPATCH_INSTRUCTION.ToString(),
                                                                           Is.EqualTo("DISPATCH_INSTRUCTION"));
            });

        }

        #endregion

    }

}
