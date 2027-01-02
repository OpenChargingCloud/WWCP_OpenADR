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

using System.Diagnostics.CodeAnalysis;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3.Messaging
{

    /// <summary>
    /// The codes of the errors of the JSON messages of OpenADR.
    /// </summary>
    /// <remarks>
    /// Those of OCPP-J for what is wrong with a message itself; and, for a
    /// request the VTN answered with an HTTP error, a code of that status -
    /// see <see cref="OpenADRActions.ErrorCodeOf"/> -, with the problem of the
    /// REST API as the details.
    /// </remarks>
    public static class OpenADRMessageErrors
    {

        /// <summary>
        /// The action is none the other side takes.
        /// </summary>
        public const String NotImplemented           = "NotImplemented";

        /// <summary>
        /// The payload of the request is not what its action takes: a property
        /// it does not know, a value of the wrong type, one missing.
        /// </summary>
        public const String FormationViolation       = "FormationViolation";

        /// <summary>
        /// The message is no frame at all: no JSON array, no id, no type.
        /// </summary>
        public const String RpcFrameworkError        = "RpcFrameworkError";

        /// <summary>
        /// The message is of a type there is none of.
        /// </summary>
        public const String MessageTypeNotSupported  = "MessageTypeNotSupported";

        /// <summary>
        /// 400: what was asked is not right.
        /// </summary>
        public const String BadRequest               = "BadRequest";

        /// <summary>
        /// 401: the VEN is none the VTN knows.
        /// </summary>
        public const String Unauthorized             = "Unauthorized";

        /// <summary>
        /// 403: the VEN may not do this.
        /// </summary>
        public const String Forbidden                = "Forbidden";

        /// <summary>
        /// 404: there is nothing of that id - or nothing the VEN may see.
        /// </summary>
        public const String NotFound                 = "NotFound";

        /// <summary>
        /// 409: it is in the way of something there is.
        /// </summary>
        public const String Conflict                 = "Conflict";

        /// <summary>
        /// 500 and the like: the other side failed.
        /// </summary>
        public const String InternalError            = "InternalError";

        /// <summary>
        /// Anything else.
        /// </summary>
        public const String GenericError             = "GenericError";

    }


    /// <summary>
    /// What a request of the JSON messages of OpenADR came to: its answer, or
    /// the error it ended in.
    /// </summary>
    /// <param name="Payload">The payload of the answer, where it succeeded.</param>
    /// <param name="ErrorCode">The code of the error, where it failed - see <see cref="OpenADRMessageErrors"/>.</param>
    /// <param name="ErrorDescription">What went wrong, in words.</param>
    /// <param name="ErrorDetails">The details: the problem, with its status.</param>
    public sealed record OpenADRCallOutcome(JObject?  Payload,
                                            String?   ErrorCode         = null,
                                            String?   ErrorDescription  = null,
                                            JObject?  ErrorDetails      = null)
    {

        /// <summary>
        /// Whether it succeeded.
        /// </summary>
        [MemberNotNullWhen(true,  nameof(Payload))]
        [MemberNotNullWhen(false, nameof(ErrorCode))]
        public Boolean  Succeeded
            => ErrorCode is null && Payload is not null;

        /// <summary>
        /// The HTTP status the REST API answered with, as the details of an
        /// error say it; null where they do not.
        /// </summary>
        public Int32?   Status
            => ErrorDetails?["status"]?.Type == JTokenType.Integer
                   ? ErrorDetails["status"]!.Value<Int32>()
                   : null;

        /// <summary>
        /// An answer.
        /// </summary>
        public static OpenADRCallOutcome Ok(JObject Payload)
            => new (Payload);

        /// <summary>
        /// An error.
        /// </summary>
        public static OpenADRCallOutcome Fail(String    Code,
                                              String    Description,
                                              JObject?  Details   = null)

            => new (null, Code, Description, Details ?? []);

        /// <summary>
        /// What it came to, for the log.
        /// </summary>
        public override String ToString()
            => Succeeded
                   ? "answered"
                   : $"{ErrorCode}: {ErrorDescription}";

    }


    /// <summary>
    /// One action of the JSON messages of OpenADR, and the operation of the
    /// REST API of OpenADR 3.1 it is.
    /// </summary>
    /// <param name="Action">Its name: "GetEvents", "CreateReport", ...</param>
    /// <param name="Method">The HTTP method of the operation.</param>
    /// <param name="Collection">The path of the collection the operation is on: "events", "reports", ...</param>
    /// <param name="IdParameter">The name of the id the operation takes in its path - "eventID", ... - and in the payload of the request; null for one on the collection.</param>
    /// <param name="BodyProperty">The property of the payload of the request that is the body of the operation - "report", "subscription" -; null for one without a body.</param>
    /// <param name="ListProperty">The property of the payload of the answer that is the list the operation answers with - "events", ... -; null for one that answers with an object, which then is the payload.</param>
    /// <param name="QueryParameters">The query parameters of the operation, which are properties of the payload of the request of the same names.</param>
    public sealed record OpenADRActionRoute(String                 Action,
                                            String                 Method,
                                            String                 Collection,
                                            String?                IdParameter,
                                            String?                BodyProperty,
                                            String?                ListProperty,
                                            IReadOnlyList<String>  QueryParameters);


    /// <summary>
    /// The actions of the JSON messages of OpenADR 3.1, and how each of them is
    /// the operation of the REST API it stands for.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Every operation of the REST API a VEN may ask of a VTN is an action,
    /// asked by the VEN: the payload of the request holds the id of the path
    /// (<c>eventID</c>, ...), the query parameters by their names, and the body
    /// under the name of what it is (<c>report</c>, <c>subscription</c>); the
    /// payload of the answer is the body of the answer - an object as it is, a
    /// list under the name of the collection (<c>{"events": [...]}</c>), since
    /// a payload is an object. A request the REST API would have answered with
    /// an HTTP error is answered with an error whose details are the problem
    /// the REST API would have said, with its status.
    /// </para>
    /// <para>
    /// One action goes the other way: <see cref="Notify"/>, by which the VTN
    /// tells a VEN of a change a subscription of it made over the same
    /// connection asked for - its payload is the notification of OpenADR 3.1,
    /// and its answer is empty.
    /// </para>
    /// <para>
    /// There is no action to sign in, no token: who asks is said by the
    /// connection.
    /// </para>
    /// </remarks>
    public static class OpenADRActions
    {

        #region Names

        public const String GetPrograms         = "GetPrograms";
        public const String GetProgram          = "GetProgram";
        public const String GetEvents           = "GetEvents";
        public const String GetEvent            = "GetEvent";
        public const String GetVENs             = "GetVENs";
        public const String GetVEN              = "GetVEN";
        public const String GetResources        = "GetResources";
        public const String GetResource         = "GetResource";
        public const String GetReports          = "GetReports";
        public const String GetReport           = "GetReport";
        public const String CreateReport        = "CreateReport";
        public const String UpdateReport        = "UpdateReport";
        public const String DeleteReport        = "DeleteReport";
        public const String GetSubscriptions    = "GetSubscriptions";
        public const String GetSubscription     = "GetSubscription";
        public const String CreateSubscription  = "CreateSubscription";
        public const String UpdateSubscription  = "UpdateSubscription";
        public const String DeleteSubscription  = "DeleteSubscription";
        public const String GetNotifiers        = "GetNotifiers";

        /// <summary>
        /// The VTN tells a VEN of a change: the payload is the notification.
        /// </summary>
        public const String Notify              = "Notify";

        #endregion

        #region Routes

        private static readonly String[] Paged = [ "skip", "limit" ];

        /// <summary>
        /// Every action a VEN asks of a VTN, and the operation of the REST API
        /// it is.
        /// </summary>
        public static readonly IReadOnlyList<OpenADRActionRoute> Routes = [

            new (GetPrograms,         "GET",     "programs",       null,              null,            "programs",       [ "targets", .. Paged ]),
            new (GetProgram,          "GET",     "programs",       "programID",       null,            null,             []),

            new (GetEvents,           "GET",     "events",         null,              null,            "events",         [ "programID", "targets", "active", .. Paged ]),
            new (GetEvent,            "GET",     "events",         "eventID",         null,            null,             []),

            new (GetVENs,             "GET",     "vens",           null,              null,            "vens",           [ "venName", "targets", .. Paged ]),
            new (GetVEN,              "GET",     "vens",           "venID",           null,            null,             []),

            new (GetResources,        "GET",     "resources",      null,              null,            "resources",      [ "resourceName", "venID", "targets", .. Paged ]),
            new (GetResource,         "GET",     "resources",      "resourceID",      null,            null,             []),

            new (GetReports,          "GET",     "reports",        null,              null,            "reports",        [ "programID", "eventID", "clientName", .. Paged ]),
            new (GetReport,           "GET",     "reports",        "reportID",        null,            null,             []),
            new (CreateReport,        "POST",    "reports",        null,              "report",        null,             []),
            new (UpdateReport,        "PUT",     "reports",        "reportID",        "report",        null,             []),
            new (DeleteReport,        "DELETE",  "reports",        "reportID",        null,            null,             []),

            new (GetSubscriptions,    "GET",     "subscriptions",  null,              null,            "subscriptions",  [ "programID", "clientName", "objects", .. Paged ]),
            new (GetSubscription,     "GET",     "subscriptions",  "subscriptionID",  null,            null,             []),
            new (CreateSubscription,  "POST",    "subscriptions",  null,              "subscription",  null,             []),
            new (UpdateSubscription,  "PUT",     "subscriptions",  "subscriptionID",  "subscription",  null,             []),
            new (DeleteSubscription,  "DELETE",  "subscriptions",  "subscriptionID",  null,            null,             []),

            new (GetNotifiers,        "GET",     "notifiers",      null,              null,            null,             [])

        ];

        private static readonly Dictionary<String, OpenADRActionRoute> routesByAction = Routes.ToDictionary(route => route.Action, StringComparer.Ordinal);

        /// <summary>
        /// The route of the given action a VEN asks of a VTN, or null where there
        /// is no such action.
        /// </summary>
        public static OpenADRActionRoute? RouteOf(String Action)
            => routesByAction.TryGetValue(Action, out var route) ? route : null;

        #endregion


        #region ErrorCodeOf(Status)

        /// <summary>
        /// The code of the error of a request the REST API answered with the
        /// given HTTP status.
        /// </summary>
        public static String ErrorCodeOf(Int32 Status)

            => Status switch {
                   400        => OpenADRMessageErrors.BadRequest,
                   401        => OpenADRMessageErrors.Unauthorized,
                   403        => OpenADRMessageErrors.Forbidden,
                   404        => OpenADRMessageErrors.NotFound,
                   409        => OpenADRMessageErrors.Conflict,
                   501        => OpenADRMessageErrors.NotImplemented,
                   >= 500     => OpenADRMessageErrors.InternalError,
                   _          => OpenADRMessageErrors.GenericError
               };

        #endregion

        #region TryToHTTPRequest(Route, Payload, out Method, out PathAndQuery, out Body, out Error)

        /// <summary>
        /// The operation of the REST API the given request is: its method, its
        /// path and query relative to the VTN - "events?targets=a,b&amp;active=true",
        /// "reports/r-1" -, and its body, as JSON text.
        /// </summary>
        /// <param name="Route">The route of the action of the request.</param>
        /// <param name="Payload">The payload of the request.</param>
        /// <param name="Method">The HTTP method.</param>
        /// <param name="PathAndQuery">The path and the query, relative to the VTN, escaped.</param>
        /// <param name="Body">The body, or null for none.</param>
        /// <param name="Error">What is wrong with the payload: an error of <see cref="OpenADRMessageErrors.FormationViolation"/>.</param>
        /// <remarks>
        /// A list in a query parameter is joined by commas, as the VTN reads it;
        /// a property of the payload the action does not take is an error, so
        /// that a misspelt filter is not taken for none.
        /// </remarks>
        public static Boolean TryToHTTPRequest(OpenADRActionRoute                Route,
                                               JObject                           Payload,
                                               out String                        Method,
                                               out String                        PathAndQuery,
                                               out String?                       Body,
                                               [NotNullWhen(false)] out String?  Error)
        {

            Method        = Route.Method;
            PathAndQuery  = Route.Collection;
            Body          = null;

            foreach (var property in Payload.Properties())
            {
                if (property.Name != Route.IdParameter &&
                    property.Name != Route.BodyProperty &&
                   !Route.QueryParameters.Contains(property.Name))
                {
                    Error = $"'{Route.Action}' takes no '{property.Name}'" +
                            (Route.IdParameter is null && Route.BodyProperty is null && Route.QueryParameters.Count == 0
                                 ? ": it takes nothing."
                                 : $": it takes {String.Join(", ", new[] { Route.IdParameter, Route.BodyProperty }.OfType<String>().Concat(Route.QueryParameters).Select(name => $"'{name}'"))}.");
                    return false;
                }
            }

            #region The id of the path

            if (Route.IdParameter is String idParameter)
            {

                if (Payload[idParameter] is not JValue { Type: JTokenType.String } idValue ||
                    idValue.Value<String>() is not { Length: > 0 } id)
                {
                    Error = $"'{Route.Action}' takes the '{idParameter}' of what it is about, a string.";
                    return false;
                }

                PathAndQuery += "/" + Uri.EscapeDataString(id);

            }

            #endregion

            #region The body

            if (Route.BodyProperty is String bodyProperty)
            {

                if (Payload[bodyProperty] is not JObject body)
                {
                    Error = $"'{Route.Action}' takes the '{bodyProperty}' as a JSON object.";
                    return false;
                }

                Body = body.ToString(Formatting.None);

            }

            #endregion

            #region The query

            var query = new List<String>();

            foreach (var name in Route.QueryParameters)
            {

                if (Payload[name] is not JToken value || value.Type == JTokenType.Null)
                    continue;

                String? text = value.Type switch {
                                   JTokenType.String   => Uri.EscapeDataString(value.Value<String>()!),
                                   JTokenType.Boolean  => value.Value<Boolean>() ? "true" : "false",
                                   JTokenType.Integer  => value.Value<Int64>().ToString(System.Globalization.CultureInfo.InvariantCulture),
                                   JTokenType.Array    => value.All(item => item.Type == JTokenType.String)
                                                              ? String.Join(",", value.Select(item => Uri.EscapeDataString(item.Value<String>()!)))
                                                              : null,
                                   _                   => null
                               };

                if (text is null)
                {
                    Error = $"'{name}' of '{Route.Action}' is a string, a number, true or false, or a list of strings.";
                    return false;
                }

                query.Add($"{name}={text}");

            }

            if (query.Count > 0)
                PathAndQuery += "?" + String.Join("&", query);

            #endregion

            Error = null;
            return true;

        }

        #endregion

        #region FromHTTPResponse(Route, Status, Body)

        /// <summary>
        /// What the answer of the REST API to the operation of the given route
        /// comes to as the answer to its request: the body as the payload - a
        /// list under the name of the collection -, or the error the HTTP
        /// status is, with the problem as its details.
        /// </summary>
        /// <param name="Route">The route of the action.</param>
        /// <param name="Status">The HTTP status of the answer.</param>
        /// <param name="Body">Its body, as text.</param>
        public static OpenADRCallOutcome FromHTTPResponse(OpenADRActionRoute  Route,
                                                          Int32               Status,
                                                          String?             Body)
        {

            JToken? json = null;

            if (!String.IsNullOrWhiteSpace(Body))
            {
                try
                {
                    json = JToken.Parse(Body);
                }
                catch (JsonException)
                { }
            }

            if (Status is >= 200 and < 300)
            {

                if (Route.ListProperty is String listProperty)
                    return json is JArray list
                               ? OpenADRCallOutcome.Ok(new JObject(new JProperty(listProperty, list)))
                               : OpenADRCallOutcome.Fail(OpenADRMessageErrors.InternalError,
                                                         $"The VTN answered '{Route.Action}' with something else than a list.",
                                                         new JObject(new JProperty("status", 500)));

                return json switch {
                           JObject @object  => OpenADRCallOutcome.Ok(@object),
                           null             => OpenADRCallOutcome.Ok([]),
                           _                => OpenADRCallOutcome.Fail(OpenADRMessageErrors.InternalError,
                                                                       $"The VTN answered '{Route.Action}' with something else than an object.",
                                                                       new JObject(new JProperty("status", 500)))
                       };

            }

            var problem = json as JObject ?? new JObject(new JProperty("title", $"HTTP {Status}"));

            problem["status"] = Status;

            return OpenADRCallOutcome.Fail(ErrorCodeOf(Status),
                                           problem["detail"]?.Value<String>() ??
                                           problem["title"]? .Value<String>() ??
                                           $"HTTP {Status}",
                                           problem);

        }

        #endregion

        #region (static) Request(Action, Id = null, Body = null, Query = null)

        /// <summary>
        /// The payload of a request of the given action: the id, the body and
        /// the query parameters, where given.
        /// </summary>
        /// <param name="Action">The action.</param>
        /// <param name="Id">The id of what it is about, for an action on one.</param>
        /// <param name="Body">The body, for one that takes one.</param>
        /// <param name="Query">The query parameters, by their names; a null value is left out.</param>
        public static JObject Request(String                                     Action,
                                      String?                                    Id     = null,
                                      JObject?                                   Body   = null,
                                      IEnumerable<KeyValuePair<String, JToken?>>? Query  = null)
        {

            var route    = RouteOf(Action) ?? throw new ArgumentException($"There is no action '{Action}' a VEN asks of a VTN.", nameof(Action));
            var payload  = new JObject();

            if (route.IdParameter is String idParameter)
                payload[idParameter] = Id ?? throw new ArgumentNullException(nameof(Id), $"'{Action}' is about one {route.Collection[..^1]}: its id is needed.");

            if (route.BodyProperty is String bodyProperty)
                payload[bodyProperty] = Body ?? throw new ArgumentNullException(nameof(Body), $"'{Action}' takes a {bodyProperty}.");

            foreach (var (name, value) in Query ?? [])
                if (value is not null && value.Type != JTokenType.Null)
                    payload[name] = value;

            return payload;

        }

        #endregion

        #region (static) ListOf(Action, Payload)

        /// <summary>
        /// The list of the answer to a request of the given action that answers
        /// with one.
        /// An answer without its list is no empty list: who took it for one would
        /// take every event for withdrawn, and lift the limits in them.
        /// </summary>
        /// <param name="Action">The action asked.</param>
        /// <param name="Payload">The payload of its answer.</param>
        /// <exception cref="ArgumentException">The action is none that answers with a list.</exception>
        /// <exception cref="OpenADRMessageException">The answer has no list where its action has one.</exception>
        public static IReadOnlyList<JObject> ListOf(String   Action,
                                                    JObject  Payload)
        {

            var listProperty = RouteOf(Action)?.ListProperty
                                   ?? throw new ArgumentException($"'{Action}' is no action that is answered with a list.", nameof(Action));

            return Payload[listProperty] is JArray list
                       ? [ .. list.OfType<JObject>() ]
                       : throw new OpenADRMessageException($"The answer to '{Action}' has no list '{listProperty}'.");

        }

        #endregion

    }

}
