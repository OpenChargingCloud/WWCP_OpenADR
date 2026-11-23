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
    /// The targets of OpenADR 3.1: strings of 1 to 128 characters the
    /// business logic makes up, e.g. "group-1".
    /// </summary>
    /// <remarks>
    /// <para>
    /// In 3.0.1 a target was a valuesMap - a type out of an enumeration
    /// (VEN_NAME, GROUP, ...) and its values - and a VTN was asked for
    /// "?targetType=VEN_NAME&amp;targetValues=...". 3.1 dropped the
    /// enumeration and the pair: a target is an opaque string, a program,
    /// an event, a ven, a resource, a subscription, a report descriptor and a
    /// notification carry a list of them, and a VTN is asked for
    /// "?targets=a&amp;targets=b".
    /// </para>
    /// <para>
    /// What a VEN may read is decided by them as well: the business logic
    /// grants a VEN targets by writing them into its ven and resource objects,
    /// and a VEN reads of the programs and events with targets only those
    /// whose targets meet the ones it was granted - see "Object Privacy" in
    /// the Definitions of OpenADR 3.1.
    /// </para>
    /// </remarks>
    public static class OpenADRTargets
    {

        /// <summary>
        /// The JSON property the targets are in, and the query parameter a
        /// VTN is asked for them by.
        /// </summary>
        public const String  PropertyName  = "targets";

        /// <summary>
        /// The shortest a target may be.
        /// </summary>
        public const Int32   MinLength     = 1;

        /// <summary>
        /// The longest a target may be.
        /// </summary>
        public const Int32   MaxLength     = 128;


        #region IsValid(Target)

        /// <summary>
        /// Whether the given text may be a target: 1 to 128 characters.
        /// </summary>
        /// <param name="Target">A target.</param>
        public static Boolean IsValid([NotNullWhen(true)] String? Target)

            => Target is not null &&
               Target.Length >= MinLength &&
               Target.Length <= MaxLength;

        #endregion

        #region TryParse(JSON, out Targets, out ErrorResponse)

        /// <summary>
        /// Read the optional "targets" of the given JSON object: none, null or
        /// an empty array are no targets, anything but an array of valid
        /// target strings is an error.
        /// </summary>
        /// <param name="JSON">The JSON object the targets are in.</param>
        /// <param name="Targets">The targets, without doubles; empty when there are none.</param>
        /// <param name="ErrorResponse">What is wrong with them.</param>
        public static Boolean TryParse(JObject                       JSON,
                                       out HashSet<String>           Targets,
                                       [NotNullWhen(false)] out String?  ErrorResponse)
        {

            Targets        = [];
            ErrorResponse  = null;

            if (!JSON.TryGetValue(PropertyName, out var token) ||
                token.Type == JTokenType.Null)
            {
                return true;
            }

            if (token is not JArray array)
            {
                ErrorResponse = $"'{PropertyName}' must be an array of strings!";
                return false;
            }

            foreach (var item in array)
            {

                var target = item.Type == JTokenType.String
                                 ? item.Value<String>()
                                 : null;

                if (!IsValid(target))
                {
                    ErrorResponse = $"Every one of the '{PropertyName}' must be a string of {MinLength} to {MaxLength} characters, not '{item.ToString(Newtonsoft.Json.Formatting.None)}'!";
                    return false;
                }

                Targets.Add(target);

            }

            return true;

        }

        #endregion

        #region ToJSON(Targets)

        /// <summary>
        /// The "targets" property of the given targets, or null for none.
        /// </summary>
        /// <param name="Targets">The targets.</param>
        public static JProperty? ToJSON(IEnumerable<String> Targets)

            => Targets.Any()
                   ? new JProperty(PropertyName, new JArray(Targets))
                   : null;

        #endregion

    }


    /// <summary>
    /// The clientID of OpenADR 3.1: who a VTN knows the client behind a token
    /// by, as its authentication service provisioned it.
    /// </summary>
    /// <remarks>
    /// A VTN writes it into every ven, resource, report and subscription a VEN
    /// makes, and gives a VEN back only those of its own; the business logic
    /// names it when it makes a ven or a resource for a VEN.
    /// </remarks>
    public static class OpenADRClientID
    {

        /// <summary>
        /// The JSON property the clientID is in.
        /// </summary>
        public const String  PropertyName  = "clientID";

        /// <summary>
        /// The shortest a clientID may be.
        /// </summary>
        public const Int32   MinLength     = 1;

        /// <summary>
        /// The longest a clientID may be.
        /// </summary>
        public const Int32   MaxLength     = 128;


        #region IsValid(ClientID)

        /// <summary>
        /// Whether the given text may be a clientID: 1 to 128 characters.
        /// </summary>
        /// <param name="ClientID">A clientID.</param>
        public static Boolean IsValid([NotNullWhen(true)] String? ClientID)

            => ClientID is not null &&
               ClientID.Length >= MinLength &&
               ClientID.Length <= MaxLength;

        #endregion

        #region TryParse(JSON, Mandatory, out ClientID, out ErrorResponse)

        /// <summary>
        /// Read the "clientID" of the given JSON object.
        /// </summary>
        /// <param name="JSON">The JSON object the clientID is in.</param>
        /// <param name="Mandatory">Whether it must be there.</param>
        /// <param name="ClientID">The clientID, or null where there is none.</param>
        /// <param name="ErrorResponse">What is wrong with it.</param>
        public static Boolean TryParse(JObject                           JSON,
                                       Boolean                           Mandatory,
                                       out String?                       ClientID,
                                       [NotNullWhen(false)] out String?  ErrorResponse)
        {

            ClientID       = null;
            ErrorResponse  = null;

            if (!JSON.TryGetValue(PropertyName, out var token) ||
                token.Type == JTokenType.Null)
            {

                if (Mandatory)
                {
                    ErrorResponse = $"The mandatory '{PropertyName}' is missing!";
                    return false;
                }

                return true;

            }

            var clientID = token.Type == JTokenType.String
                               ? token.Value<String>()
                               : null;

            if (!IsValid(clientID))
            {
                ErrorResponse = $"'{PropertyName}' must be a string of {MinLength} to {MaxLength} characters!";
                return false;
            }

            ClientID = clientID;
            return true;

        }

        #endregion

    }

}
