/*
 * Copyright (c) 2014-2025 GraphDefined GmbH <achim.friedland@graphdefined.com>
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
using cloud.charging.open.protocols.WWCP;
using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3
{

    /// <summary>
    /// An object created by a client to receive notification of operations on objects.
    /// Clients may subscribe to be notified when a type of object is created,
    /// updated, or deleted.
    /// </summary>
    public class Subscription : AOpenADRObject<Subscription_Id>
    {

        #region Properties

        /// <summary>
        /// The client name. An user generated identifier which may also
        /// be a VEN identifier provisioned out-of-band.
        /// </summary>
        [Mandatory]
        public String                        ClientName          { get; }

        /// <summary>
        /// The identification of the program this subscription is associated
        /// with; none, since OpenADR 3.1, for one to objects of every program.
        /// </summary>
        [Optional]
        public Program_Id?                   ProgramId           { get; }

        /// <summary>
        /// The enumeration of objects and operations to subscribe to.
        /// </summary>
        [Mandatory]
        public IEnumerable<ObjectOperation>  ObjectOperations    { get; }

        /// <summary>
        /// The optional targets used by the server to filter callbacks.
        /// </summary>
        [Optional]
        public IEnumerable<String>           Targets             { get; }

        /// <summary>
        /// Who the VTN knows the client that made the subscription by, new in
        /// OpenADR 3.1: written by the VTN from the token, never by the
        /// client; null in a subscription not yet made.
        /// </summary>
        [Optional]
        public String?                       ClientID            { get; }

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Create a new subscription.
        /// </summary>
        /// <param name="ClientName">The client name. An user generated identifier which may also be a VEN identifier provisioned out-of-band.</param>
        /// <param name="ObjectOperations">The enumeration of objects and operations to subscribe to.</param>
        /// <param name="ProgramId">The optional identification of the program this subscription is associated with.</param>
        /// <param name="Targets">An optional enumeration of targets used by the server to filter callbacks.</param>
        /// <param name="ClientID">Who the VTN knows the client that made the subscription by; only the VTN sets it.</param>
        /// 
        /// <param name="Id">The optional unique identification of this subscription.</param>
        /// <param name="Created">The optional date and time when this subscription was created.</param>
        /// <param name="LastModification">The optional date and time when this subscription was last modified.</param>
        public Subscription(String                        ClientName,
                            IEnumerable<ObjectOperation>  ObjectOperations,
                            Program_Id?                   ProgramId          = null,
                            IEnumerable<String>?          Targets            = null,
                            String?                       ClientID           = null,

                            Subscription_Id?              Id                 = null,
                            DateTimeOffset?               Created            = null,
                            DateTimeOffset?               LastModification   = null)

            : base(ObjectType.SUBSCRIPTION,
                   Id,
                   Created,
                   LastModification)

        {

            this.ClientName        = ClientName;
            this.ProgramId         = ProgramId;
            this.ObjectOperations  = ObjectOperations?.Distinct() ?? [];
            this.Targets           = Targets?.         Distinct() ?? [];
            this.ClientID          = ClientID;

            unchecked
            {

                hashCode = this.ClientName.      GetHashCode()  * 7 ^
                          (this.ProgramId?.      GetHashCode() ?? 0) * 5 ^
                          (this.ClientID?.       GetHashCode() ?? 0) * 11 ^
                           this.ObjectOperations.CalcHashCode() * 3 ^
                           this.Targets.         CalcHashCode();

            }

        }

        #endregion


        #region Documentation

        // subscription:
        //   type: object
        //   description: |
        //     An object created by a client to receive notification of operations on objects.
        //     Clients may subscribe to be notified when a type of object is created,
        //     updated, or deleted.
        //   required:
        //     - clientName
        //     - programID
        //     - objectOperations
        //   properties:
        //     id:
        //       $ref: '#/components/schemas/objectID'
        //       #  VTN provisioned on object creation.
        //     createdDateTime:
        //       $ref: '#/components/schemas/dateTime'
        //       #  VTN provisioned on object creation.
        //     modificationDateTime:
        //       $ref: '#/components/schemas/dateTime'
        //       #  VTN provisioned on object modification.
        //     objectType:
        //       type: string
        //       description: Used as discriminator.
        //       enum: [SUBSCRIPTION]
        //       # VTN provisioned on object creation.
        //
        //     clientName:
        //       type: string
        //       description: User generated identifier, may be VEN identifier provisioned out-of-band.
        //       minLength: 1
        //       maxLength: 128
        //       example: VEN-999
        //     programID:
        //       $ref: '#/components/schemas/objectID'
        //       # ID attribute of program object this subscription is associated with.
        //     objectOperations:
        //       type: array
        //       description: list of objects and operations to subscribe to.
        //       items:
        //         type: object
        //         description: object type, operations, and callbackUrl.
        //         required:
        //           - objects
        //           - operations
        //           - callbackUrl
        //         properties:
        //           objects:
        //             type: array
        //             description: list of objects to subscribe to.
        //             items:
        //               $ref: '#/components/schemas/objectTypes'
        //           operations:
        //             type: array
        //             description: list of operations to subscribe to.
        //             items:
        //               type: string
        //               description: object operation to subscribe to.
        //               example: POST
        //               enum: [GET, POST, PUT, DELETE]
        //           callbackUrl:
        //             type: string
        //             format: uri
        //             description: User provided webhook URL.
        //             example: https://myserver.com/send/callback/here
        //           bearerToken:
        //             type: string
        //             description: |
        //               User provided token.
        //               To avoid custom integrations, callback endpoints
        //               should accept the provided bearer token to authenticate VTN requests.
        //             example: NCEJGI9E8ER9802UT9HUG
        //             nullable: true
        //             default: null
        //     targets:
        //       type: array
        //       description: A list of valuesMap objects. Used by server to filter callbacks.
        //       items:
        //         $ref: '#/components/schemas/valuesMap'
        //       nullable: true
        //       default: null

        #endregion

        #region (static) TryParse(JSON, out Subscription, CustomSubscriptionParser = null)

        // Note: The following is needed to satisfy pattern matching delegates! Do not refactor it!

        /// <summary>
        /// Try to parse the given JSON representation of a subscription.
        /// </summary>
        /// <param name="JSON">The JSON to be parsed.</param>
        /// <param name="Subscription">The parsed subscription.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        public static Boolean TryParse(JObject                                 JSON,
                                       [NotNullWhen(true)]  out Subscription?  Subscription,
                                       [NotNullWhen(false)] out String?        ErrorResponse)

            => TryParse(JSON,
                        out Subscription,
                        out ErrorResponse,
                        null);


        /// <summary>
        /// Try to parse the given JSON representation of a subscription.
        /// </summary>
        /// <param name="JSON">The JSON to be parsed.</param>
        /// <param name="Subscription">The parsed subscription.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        /// <param name="CustomSubscriptionParser">A delegate to parse custom subscriptions.</param>
        public static Boolean TryParse(JObject                                     JSON,
                                       [NotNullWhen(true)]  out Subscription?      Subscription,
                                       [NotNullWhen(false)] out String?            ErrorResponse,
                                       CustomJObjectParserDelegate<Subscription>?  CustomSubscriptionParser)
        {

            try
            {

                Subscription = null;

                #region ClientName          [mandatory]

                if (!JSON.ParseMandatoryText("clientName",
                                             "client name",
                                             out String? clientName,
                                             out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region ProgramId           [optional]

                if (JSON.ParseOptional("programID",
                                       "program identification",
                                       Program_Id.TryParse,
                                       out Program_Id? programId,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region ObjectOperations    [mandatory]

                if (!JSON.ParseMandatoryHashSet("objectOperations",
                                                "object operations",
                                                ObjectOperation.TryParse,
                                                out HashSet<ObjectOperation> objectOperations,
                                                out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region Targets             [optional]

                if (!OpenADRTargets.TryParse(JSON,
                                             out var targets,
                                             out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region ClientID            [optional]

                if (!OpenADRClientID.TryParse(JSON,
                                              false,
                                              out var clientID,
                                              out ErrorResponse))
                {
                    return false;
                }

                #endregion


                #region Id                  [optional]

                if (JSON.ParseOptional("id",
                                       "randomize start",
                                       Subscription_Id.TryParse,
                                       out Subscription_Id? id,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Created             [optional]

                if (JSON.ParseOptional("createdDateTime",
                                       "randomize start",
                                       out DateTimeOffset? created,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region LastModification    [optional]

                if (JSON.ParseOptional("modificationDateTime",
                                       "randomize start",
                                       out DateTimeOffset? lastModification,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion


                Subscription = new Subscription(

                                   clientName,
                                   objectOperations,
                                   programId,
                                   targets,
                                   clientID,

                                   id,
                                   created,
                                   lastModification

                               );

                if (CustomSubscriptionParser is not null)
                    Subscription = CustomSubscriptionParser(JSON,
                                                            Subscription);

                return true;

            }
            catch (Exception e)
            {
                Subscription   = default;
                ErrorResponse  = "The given JSON representation of a subscription is invalid: " + e.Message;
                return false;
            }

        }

        #endregion

        #region ToJSON(CustomSubscriptionSerializer = null, CustomObjectOperationSerializer = null, ...)

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        /// <param name="CustomSubscriptionSerializer">A delegate to serialize custom subscriptions.</param>
        /// <param name="CustomObjectOperationSerializer">A delegate to serialize custom object operations.</param>
        /// <param name="CustomValuesMapSerializer">A delegate to serialize custom values maps.</param>
        public JObject ToJSON(CustomJObjectSerializerDelegate<Subscription>?     CustomSubscriptionSerializer      = null,
                              CustomJObjectSerializerDelegate<ObjectOperation>?  CustomObjectOperationSerializer   = null,
                              CustomJObjectSerializerDelegate<ValuesMap>?        CustomValuesMapSerializer         = null)
        {

            var json = JSONObject.Create(

                           Id.              HasValue
                               ? new JProperty("id",                     Id.                    ToString())
                               : null,

                           Created.         HasValue
                               ? new JProperty("createdDateTime",        Created.         Value.ToISO8601())
                               : null,

                           LastModification.HasValue
                               ? new JProperty("modificationDateTime",   LastModification.Value.ToISO8601())
                               : null,

                                 new JProperty("objectType",             ObjectType.            ToString()),


                                 new JProperty("clientName",             ClientName),

                            ProgramId.HasValue
                               ? new JProperty("programID",              ProgramId.Value.       ToString())
                               : null,

                                 new JProperty("objectOperations",       new JArray(ObjectOperations.Select(objectOperation => objectOperation.ToJSON(CustomObjectOperationSerializer)))),

                            OpenADRTargets.ToJSON(Targets),

                            ClientID is not null
                               ? new JProperty(OpenADRClientID.PropertyName, ClientID)
                               : null

                       );

            return CustomSubscriptionSerializer is not null
                       ? CustomSubscriptionSerializer(this, json)
                       : json;

        }

        #endregion

        #region Clone()

        /// <summary>
        /// Clone this subscription.
        /// </summary>
        public override Subscription Clone()

            => new (

                   ClientName.      CloneString(),
                   ObjectOperations.Select(objectOperation => objectOperation.Clone()),
                   ProgramId?.      Clone(),
                   Targets.         Select(target          => target.         CloneString()),
                   ClientID?.       CloneString(),

                   Id?.             Clone(),
                   Created,
                   LastModification

                );

        #endregion


        #region (static) FillMetadata(Subscription)

        /// <summary>
        /// Fill the metadata of this subscription.
        /// </summary>
        /// <param name="Subscription">A subscription.</param>
        public static Subscription FillMetadata(Subscription Subscription)
        {

            var now = Timestamp.Now;

            return new (

                       Subscription.ClientName,
                       Subscription.ObjectOperations,
                       Subscription.ProgramId,
                       Subscription.Targets,
                       Subscription.ClientID,

                       Subscription.Id               ?? Subscription_Id.NewRandom,
                       Subscription.Created          ?? now,
                       Subscription.LastModification ?? now

                   );

        }

        #endregion


        #region Operator overloading

        #region Operator == (Subscription1, Subscription2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Subscription1">A subscription.</param>
        /// <param name="Subscription2">Another subscription.</param>
        /// <returns>true|false</returns>
        public static Boolean operator == (Subscription? Subscription1,
                                           Subscription? Subscription2)
        {

            // If both are null, or both are same instance, return true.
            if (ReferenceEquals(Subscription1, Subscription2))
                return true;

            // If one is null, but not both, return false.
            if (Subscription1 is null || Subscription2 is null)
                return false;

            return Subscription1.Equals(Subscription2);

        }

        #endregion

        #region Operator != (Subscription1, Subscription2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Subscription1">A subscription.</param>
        /// <param name="Subscription2">Another subscription.</param>
        /// <returns>true|false</returns>
        public static Boolean operator != (Subscription? Subscription1,
                                           Subscription? Subscription2)

            => !(Subscription1 == Subscription2);

        #endregion

        #endregion

        #region IEquatable<Subscription> Members

        #region Equals(Object)

        /// <summary>
        /// Compares two subscriptions for equality.
        /// </summary>
        /// <param name="Object">A subscription to compare with.</param>
        public override Boolean Equals(Object? Object)

            => Object is Subscription subscription &&
                   Equals(subscription);

        #endregion

        #region Equals(Subscription)

        /// <summary>
        /// Compares two subscriptions for equality.
        /// </summary>
        /// <param name="Subscription">A subscription to compare with.</param>
        public Boolean Equals(Subscription? Subscription)

            => Subscription is not null &&

               ClientName.              Equals       (Subscription.ClientName)               &&
               Nullable.Equals(ProgramId, Subscription.ProgramId)                            &&
               String.  Equals(ClientID,  Subscription.ClientID)                             &&
               ObjectOperations.Order().SequenceEqual(Subscription.ObjectOperations.Order()) &&
               Targets.         Order().SequenceEqual(Subscription.Targets.         Order()) &&

            ((!Id.              HasValue && !Subscription.Id.              HasValue) ||
              (Id.              HasValue &&  Subscription.Id.              HasValue && Id.              Value.Equals(Subscription.Id.              Value))) &&

            ((!Created.         HasValue && !Subscription.Created.         HasValue) ||
              (Created.         HasValue &&  Subscription.Created.         HasValue && Created.         Value.Equals(Subscription.Created.         Value))) &&

            ((!LastModification.HasValue && !Subscription.LastModification.HasValue) ||
              (LastModification.HasValue &&  Subscription.LastModification.HasValue && LastModification.Value.Equals(Subscription.LastModification.Value)));

        #endregion

        #endregion

        #region (override) GetHashCode()

        private readonly Int32 hashCode;

        /// <summary>
        /// Return the hash code of this object.
        /// </summary>
        public override Int32 GetHashCode()
            => hashCode;

        #endregion

        #region (override) ToString()

        /// <summary>
        /// Return a text representation of this object.
        /// </summary>
        public override String ToString()

            => String.Concat(

                   CommonInfo.Length > 0
                       ? $"{CommonInfo.AggregateWith(", ")}, "
                       : "",

                   $"'{ClientName}' /  '{ProgramId?.ToString() ?? "every program"}' for '{ObjectOperations.AggregateWith(", ")}'",

                   Targets.Any()
                       ? $" at '{Targets.AggregateWith(", ")}'"
                       : ""

               );

        #endregion

    }

}
