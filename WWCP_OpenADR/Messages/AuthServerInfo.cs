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
    /// What "GET /auth/server" answers since OpenADR 3.1: where a client gets
    /// its token. A VTN must answer it - "/auth/token" is optional now, and a
    /// VTN whose tokens come from somewhere else answers it with 501.
    /// </summary>
    /// <param name="TokenURL">The URL of the token endpoint, 2 to 8000 characters.</param>
    public sealed record AuthServerInfo(Uri TokenURL)
    {

        /// <summary>
        /// The longest a token URL may be.
        /// </summary>
        public const Int32 MaxURLLength = 8000;


        #region (static) TryParse(JSON, out AuthServerInfo, out ErrorResponse)

        /// <summary>
        /// Try to parse the given JSON representation of an auth server info.
        /// </summary>
        /// <param name="JSON">The JSON to be parsed.</param>
        /// <param name="AuthServerInfo">The parsed auth server info.</param>
        /// <param name="ErrorResponse">What is wrong with it.</param>
        public static Boolean TryParse(JObject                                   JSON,
                                       [NotNullWhen(true)]  out AuthServerInfo?  AuthServerInfo,
                                       [NotNullWhen(false)] out String?          ErrorResponse)
        {

            AuthServerInfo  = null;
            ErrorResponse   = null;

            if (JSON["tokenURL"]?.Type != JTokenType.String ||
                JSON.Value<String>("tokenURL") is not { Length: >= 2 and <= MaxURLLength } text ||
               !Uri.TryCreate(text, UriKind.Absolute, out var tokenURL))
            {
                ErrorResponse = "An auth server info must name an absolute 'tokenURL'!";
                return false;
            }

            AuthServerInfo = new AuthServerInfo(tokenURL);
            return true;

        }

        #endregion

        #region ToJSON()

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        public JObject ToJSON()

            => new (
                   new JProperty("tokenURL", TokenURL.ToString())
               );

        #endregion

    }

}
