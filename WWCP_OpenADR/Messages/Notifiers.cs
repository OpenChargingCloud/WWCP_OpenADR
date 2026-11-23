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

using Newtonsoft.Json.Linq;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3
{

    /// <summary>
    /// How a client of an MQTT notifier signs in at its broker, OpenADR 3.1.
    /// </summary>
    /// <param name="Method">ANONYMOUS, OAUTH2_BEARER_TOKEN or CERTIFICATE.</param>
    /// <param name="Username">For OAUTH2_BEARER_TOKEN: the user name, or "{clientID}" for the client's own clientID; the token is the password.</param>
    /// <param name="CACert">For CERTIFICATE: the certificate of the authority of the broker.</param>
    /// <param name="ClientCert">For CERTIFICATE: the certificate of the client.</param>
    /// <param name="ClientKey">For CERTIFICATE: the private key of the client.</param>
    public sealed record MQTTNotifierAuthentication(String   Method,
                                                    String?  Username     = null,
                                                    String?  CACert       = null,
                                                    String?  ClientCert   = null,
                                                    String?  ClientKey    = null)
    {

        /// <summary>
        /// No sign-in at all.
        /// </summary>
        public const String ANONYMOUS            = "ANONYMOUS";

        /// <summary>
        /// The OAuth2 bearer token as the password.
        /// </summary>
        public const String OAUTH2_BEARER_TOKEN  = "OAUTH2_BEARER_TOKEN";

        /// <summary>
        /// A client certificate.
        /// </summary>
        public const String CERTIFICATE          = "CERTIFICATE";


        /// <summary>
        /// Try to parse the given JSON representation of an MQTT authentication.
        /// </summary>
        public static Boolean TryParse(JObject                                               JSON,
                                       [NotNullWhen(true)]  out MQTTNotifierAuthentication?  Authentication,
                                       [NotNullWhen(false)] out String?                      ErrorResponse)
        {

            Authentication  = null;
            ErrorResponse   = null;

            switch (JSON.Value<String>("method"))
            {

                case ANONYMOUS:
                    Authentication = new (ANONYMOUS);
                    return true;

                case OAUTH2_BEARER_TOKEN:
                    if (JSON.Value<String>("username") is not String username)
                    {
                        ErrorResponse = "An MQTT authentication by OAUTH2_BEARER_TOKEN names a 'username'!";
                        return false;
                    }
                    Authentication = new (OAUTH2_BEARER_TOKEN, Username: username);
                    return true;

                case CERTIFICATE:
                    if (JSON.Value<String>("caCert")     is not String caCert     ||
                        JSON.Value<String>("clientCert") is not String clientCert ||
                        JSON.Value<String>("clientKey")  is not String clientKey)
                    {
                        ErrorResponse = "An MQTT authentication by CERTIFICATE has a 'caCert', a 'clientCert' and a 'clientKey'!";
                        return false;
                    }
                    Authentication = new (CERTIFICATE, CACert: caCert, ClientCert: clientCert, ClientKey: clientKey);
                    return true;

                default:
                    ErrorResponse = "The 'method' of an MQTT authentication is ANONYMOUS, OAUTH2_BEARER_TOKEN or CERTIFICATE!";
                    return false;

            }

        }

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        public JObject ToJSON()
        {

            var json = new JObject(new JProperty("method", Method));

            if (Username   is not null) json.Add("username",   Username);
            if (CACert     is not null) json.Add("caCert",     CACert);
            if (ClientCert is not null) json.Add("clientCert", ClientCert);
            if (ClientKey  is not null) json.Add("clientKey",  ClientKey);

            return json;

        }

    }


    /// <summary>
    /// The MQTT notifier of a VTN, OpenADR 3.1: where its broker is, what its
    /// messages are written in, and how a client signs in there.
    /// </summary>
    /// <param name="URIs">The URIs of the broker, e.g. "mqtts://broker.vtn.example".</param>
    /// <param name="Serialization">What the messages are written in: JSON.</param>
    /// <param name="Authentication">How a client signs in at the broker.</param>
    public sealed record MQTTNotifierBinding(IReadOnlyList<Uri>          URIs,
                                             String                      Serialization,
                                             MQTTNotifierAuthentication  Authentication)
    {

        /// <summary>
        /// The one serialization OpenADR 3.1 knows.
        /// </summary>
        public const String JSONSerialization = "JSON";


        /// <summary>
        /// The same broker URIs, in the same order, the same serialization
        /// and the same sign-in: a list is compared by what is in it.
        /// </summary>
        public Boolean Equals(MQTTNotifierBinding? Other)

            => Other is not null &&
               URIs.SequenceEqual(Other.URIs) &&
               Serialization  == Other.Serialization &&
               Authentication == Other.Authentication;

        /// <summary>
        /// The hash code of what is compared.
        /// </summary>
        public override Int32 GetHashCode()

            => HashCode.Combine(URIs.Count, Serialization, Authentication);


        /// <summary>
        /// Try to parse the given JSON representation of an MQTT notifier binding.
        /// </summary>
        public static Boolean TryParse(JObject                                        JSON,
                                       [NotNullWhen(true)]  out MQTTNotifierBinding?  Binding,
                                       [NotNullWhen(false)] out String?               ErrorResponse)
        {

            Binding        = null;
            ErrorResponse  = null;

            if (JSON["URIS"] is not JArray urisJSON)
            {
                ErrorResponse = "An MQTT notifier binding lists its broker in 'URIS'!";
                return false;
            }

            var uris = new List<Uri>();

            foreach (var uriJSON in urisJSON)
            {

                if (uriJSON.Type != JTokenType.String ||
                   !Uri.TryCreate(uriJSON.Value<String>(), UriKind.Absolute, out var uri))
                {
                    ErrorResponse = "Every one of the 'URIS' of an MQTT notifier binding is an absolute URI!";
                    return false;
                }

                uris.Add(uri);

            }

            if (JSON.Value<String>("serialization") is not JSONSerialization)
            {
                ErrorResponse = "The 'serialization' of an MQTT notifier binding is JSON!";
                return false;
            }

            if (JSON["authentication"] is not JObject authenticationJSON ||
               !MQTTNotifierAuthentication.TryParse(authenticationJSON, out var authentication, out ErrorResponse))
            {
                ErrorResponse ??= "An MQTT notifier binding says by its 'authentication' how to sign in at the broker!";
                return false;
            }

            Binding = new MQTTNotifierBinding(uris, JSONSerialization, authentication);
            return true;

        }

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        public JObject ToJSON()

            => new (
                   new JProperty("URIS",            new JArray(URIs.Select(uri => uri.ToString()))),
                   new JProperty("serialization",   Serialization),
                   new JProperty("authentication",  Authentication.ToJSON())
               );

    }


    /// <summary>
    /// What "GET /notifiers" answers since OpenADR 3.1: how a VTN tells of
    /// changes. By webhooks always - "Currently MUST be true" - and by MQTT
    /// where it has a broker.
    /// </summary>
    /// <param name="WebHook">Whether the VTN calls the callbacks of subscriptions; true.</param>
    /// <param name="MQTT">The MQTT notifier of the VTN, or null where it has none.</param>
    public sealed record NotifiersResponse(Boolean               WebHook   = true,
                                           MQTTNotifierBinding?  MQTT      = null)
    {

        /// <summary>
        /// Try to parse the given JSON representation of a notifiers response.
        /// </summary>
        public static Boolean TryParse(JObject                                      JSON,
                                       [NotNullWhen(true)]  out NotifiersResponse?  Notifiers,
                                       [NotNullWhen(false)] out String?             ErrorResponse)
        {

            Notifiers      = null;
            ErrorResponse  = null;

            if (JSON["WEBHOOK"]?.Type != JTokenType.Boolean)
            {
                ErrorResponse = "A notifiers response says by 'WEBHOOK' whether the VTN calls webhooks!";
                return false;
            }

            MQTTNotifierBinding? mqtt = null;

            if (JSON["MQTT"] is JObject mqttJSON &&
               !MQTTNotifierBinding.TryParse(mqttJSON, out mqtt, out ErrorResponse))
            {
                return false;
            }

            Notifiers = new NotifiersResponse(JSON.Value<Boolean>("WEBHOOK"), mqtt);
            return true;

        }

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        public JObject ToJSON()
        {

            var json = new JObject(new JProperty("WEBHOOK", WebHook));

            if (MQTT is not null)
                json.Add("MQTT", MQTT.ToJSON());

            return json;

        }

    }


    /// <summary>
    /// What a "GET /notifiers/mqtt/topics/..." answers since OpenADR 3.1: the
    /// topics a VTN publishes the changes to the asked-for objects on. A VTN
    /// chooses them; there is no READ topic, and no CREATE topic for a single
    /// object.
    /// </summary>
    /// <param name="Update">The topic of changes.</param>
    /// <param name="Delete">The topic of removals.</param>
    /// <param name="Create">The topic of new objects, where there is one.</param>
    /// <param name="All">The topic of all three, where the VTN has one.</param>
    public sealed record NotifierTopicsResponse(String   Update,
                                                String   Delete,
                                                String?  Create   = null,
                                                String?  All      = null)
    {

        /// <summary>
        /// Try to parse the given JSON representation of a notifier topics response.
        /// </summary>
        public static Boolean TryParse(JObject                                           JSON,
                                       [NotNullWhen(true)]  out NotifierTopicsResponse?  Topics,
                                       [NotNullWhen(false)] out String?                  ErrorResponse)
        {

            Topics         = null;
            ErrorResponse  = null;

            if (JSON["topics"] is not JObject topics ||
                topics.Value<String>("UPDATE") is not String update ||
                topics.Value<String>("DELETE") is not String delete)
            {
                ErrorResponse = "A notifier topics response has 'topics' with an 'UPDATE' and a 'DELETE'!";
                return false;
            }

            Topics = new NotifierTopicsResponse(update,
                                                delete,
                                                topics.Value<String>("CREATE"),
                                                topics.Value<String>("ALL"));
            return true;

        }

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        public JObject ToJSON()
        {

            var topics = new JObject();

            if (Create is not null)
                topics.Add("CREATE", Create);

            topics.Add("UPDATE", Update);
            topics.Add("DELETE", Delete);

            if (All is not null)
                topics.Add("ALL", All);

            return new JObject(new JProperty("topics", topics));

        }

    }

}
