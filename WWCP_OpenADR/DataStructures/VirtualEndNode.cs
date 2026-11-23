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

using Newtonsoft.Json.Linq;

using org.GraphDefined.Vanaheimr.Illias;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3
{

    /// <summary>
    /// A Virtual End Node, as OpenADR 3.1 has it: the ven object.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Two may write one. The business logic (BL) writes a BL_VEN_REQUEST,
    /// which names the clientID of the VEN and may grant it targets; a VEN
    /// writes a VEN_VEN_REQUEST, which may carry neither - its clientID the
    /// VTN takes from its token, and targets only the business logic grants.
    /// What a VTN answers is a ven, with "objectType": "VEN" as the examples
    /// of the User Guide have it: the schema asks for BL_VEN_REQUEST and one
    /// of the six object types at once, which nothing can be.
    /// </para>
    /// <para>
    /// The resources of a VEN are no longer in it, but objects of their own
    /// below "/resources", each naming the VEN it is of.
    /// </para>
    /// </remarks>
    public class VirtualEndNode : AOpenADRObject<VirtualEndNode_Id>
    {

        #region Properties

        /// <summary>
        /// The name of the Virtual End Node, which is expected
        /// to be unique within the scope of a Virtual Top Node (VTN).
        /// An user generated identifier which may also be a
        /// VEN identifier provisioned out-of-band.
        /// </summary>
        [Mandatory]
        public String                  VenName              { get; }

        /// <summary>
        /// Who the VTN knows the VEN by: the clientID its token stands for.
        /// The business logic names it; for a VEN that writes its own ven, the
        /// VTN takes it from the token.
        /// </summary>
        [Optional]
        public String?                 ClientID             { get; }

        /// <summary>
        /// The optional enumeration of valuesMap objects describing attributes.
        /// </summary>
        [Optional]
        public IEnumerable<ValuesMap>  Attributes           { get; }

        /// <summary>
        /// The targets the business logic granted the VEN: what decides which
        /// programs and events it may read.
        /// </summary>
        [Optional]
        public IEnumerable<String>     Targets              { get; }

        /// <summary>
        /// What the JSON this ven was read from said it was: VEN for what a
        /// VTN answers, BL_VEN_REQUEST or VEN_VEN_REQUEST for what is written
        /// to one; null where it said nothing.
        /// </summary>
        [Optional]
        public ObjectType?             RequestObjectType    { get; }

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Create a new Virtual End Node.
        /// </summary>
        /// <param name="VenName">The name of the Virtual End Node, which is expected to be unique within the scope of a Virtual Top Node (VTN).</param>
        /// <param name="ClientID">Who the VTN knows the VEN by.</param>
        /// <param name="Attributes">An optional enumeration of valuesMap objects describing attributes.</param>
        /// <param name="Targets">The optional targets the business logic granted the VEN.</param>
        /// <param name="RequestObjectType">What the JSON this ven was read from said it was.</param>
        ///
        /// <param name="Id">The optional unique identification of this Virtual End Node.</param>
        /// <param name="Created">The optional date and time when this Virtual End Node was created.</param>
        /// <param name="LastModification">The optional date and time when this Virtual End Node was last modified.</param>
        public VirtualEndNode(String                   VenName,
                              String?                  ClientID            = null,
                              IEnumerable<ValuesMap>?  Attributes          = null,
                              IEnumerable<String>?     Targets             = null,
                              ObjectType?              RequestObjectType   = null,

                              VirtualEndNode_Id?       Id                  = null,
                              DateTimeOffset?          Created             = null,
                              DateTimeOffset?          LastModification    = null)

            : base(ObjectType.VEN,
                   Id,
                   Created,
                   LastModification)

        {

            this.VenName            = VenName;
            this.ClientID           = ClientID;
            this.Attributes         = Attributes?.Distinct() ?? [];
            this.Targets            = Targets?.   Distinct() ?? [];
            this.RequestObjectType  = RequestObjectType;

            unchecked
            {

                hashCode =  this.VenName.   GetHashCode()       * 7 ^
                           (this.ClientID?. GetHashCode() ?? 0) * 5 ^
                            this.Attributes.CalcHashCode()      * 3 ^
                            this.Targets.   CalcHashCode()          ^
                            base.           GetHashCode();

            }

        }

        #endregion


        #region Documentation

        // OpenADR 3.1.0:
        //
        // ven:
        //   allOf:
        //     - $ref: '#/components/schemas/objectMetadata'
        //     - $ref: '#/components/schemas/BlVenRequest'
        //
        // BlVenRequest:
        //   required: [ objectType, clientID, venName ]
        //   properties:
        //     objectType:  enum [ BL_VEN_REQUEST ]
        //     clientID:    $ref clientID
        //     targets:     array of $ref target
        //     venName:     $ref venName
        //     attributes:  array of $ref valuesMap
        //
        // VenVenRequest:
        //   required: [ objectType, venName ]
        //   properties:
        //     objectType:  enum [ VEN_VEN_REQUEST ]
        //     venName:     $ref venName
        //     attributes:  array of $ref valuesMap

        #endregion

        #region (static) TryParse(JSON, out VirtualEndNode, CustomVirtualEndNodeParser = null)

        // Note: The following is needed to satisfy pattern matching delegates! Do not refactor it!

        /// <summary>
        /// Try to parse the given JSON representation of a Virtual End Node.
        /// </summary>
        /// <param name="JSON">The JSON to be parsed.</param>
        /// <param name="VirtualEndNode">The parsed Virtual End Node.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        public static Boolean TryParse(JObject                                   JSON,
                                       [NotNullWhen(true)]  out VirtualEndNode?  VirtualEndNode,
                                       [NotNullWhen(false)] out String?          ErrorResponse)

            => TryParse(JSON,
                        out VirtualEndNode,
                        out ErrorResponse,
                        null);


        /// <summary>
        /// Try to parse the given JSON representation of a Virtual End Node:
        /// a ven a VTN answers with, a BL_VEN_REQUEST or a VEN_VEN_REQUEST.
        /// </summary>
        /// <param name="JSON">The JSON to be parsed.</param>
        /// <param name="VirtualEndNode">The parsed Virtual End Node.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        /// <param name="CustomVirtualEndNodeParser">A delegate to parse custom Virtual End Nodes.</param>
        public static Boolean TryParse(JObject                                       JSON,
                                       [NotNullWhen(true)]  out VirtualEndNode?      VirtualEndNode,
                                       [NotNullWhen(false)] out String?              ErrorResponse,
                                       CustomJObjectParserDelegate<VirtualEndNode>?  CustomVirtualEndNodeParser)
        {

            try
            {

                VirtualEndNode = null;

                #region ObjectType          [optional]

                if (JSON.ParseOptional("objectType",
                                       "object type",
                                       OpenADRv3.ObjectType.TryParse,
                                       out ObjectType? objectType,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                if (objectType.HasValue &&
                    objectType != OpenADRv3.ObjectType.VEN            &&
                    objectType != OpenADRv3.ObjectType.BL_VEN_REQUEST &&
                    objectType != OpenADRv3.ObjectType.VEN_VEN_REQUEST)
                {
                    ErrorResponse = $"The object type of a ven must be VEN, BL_VEN_REQUEST or VEN_VEN_REQUEST, not '{objectType}'!";
                    return false;
                }

                #endregion

                #region VenName             [mandatory]

                if (!JSON.ParseMandatoryText("venName",
                                             "ven name",
                                             out String? venName,
                                             out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region ClientID            [optional]

                // Required of the business logic, which names the VEN it
                // writes a ven for; never written by a VEN.
                if (!OpenADRClientID.TryParse(JSON,
                                              objectType == OpenADRv3.ObjectType.BL_VEN_REQUEST,
                                              out var clientID,
                                              out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region Attributes          [optional]

                if (JSON.ParseOptionalHashSet("attributes",
                                              "attributes",
                                              ValuesMap.TryParse,
                                              out HashSet<ValuesMap> attributes,
                                              out ErrorResponse))
                {
                    if (ErrorResponse is not null)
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

                #region What a VEN may not write

                if (objectType == OpenADRv3.ObjectType.VEN_VEN_REQUEST &&
                   (clientID is not null || targets.Count > 0))
                {
                    ErrorResponse = "A VEN_VEN_REQUEST carries neither a clientID nor targets: the VTN takes the one from the token, and only the business logic grants the other!";
                    return false;
                }

                #endregion


                #region Id                  [optional]

                if (JSON.ParseOptional("id",
                                       "ven identification",
                                       VirtualEndNode_Id.TryParse,
                                       out VirtualEndNode_Id? id,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Created             [optional]

                if (JSON.ParseOptional("createdDateTime",
                                       "created date time",
                                       out DateTimeOffset? created,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region LastModification    [optional]

                if (JSON.ParseOptional("modificationDateTime",
                                       "modification date time",
                                       out DateTimeOffset? lastModification,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion


                VirtualEndNode = new VirtualEndNode(

                                     venName,
                                     clientID,
                                     attributes,
                                     targets,
                                     objectType,

                                     id,
                                     created,
                                     lastModification

                                 );

                if (CustomVirtualEndNodeParser is not null)
                    VirtualEndNode = CustomVirtualEndNodeParser(JSON,
                                                                VirtualEndNode);

                return true;

            }
            catch (Exception e)
            {
                VirtualEndNode  = default;
                ErrorResponse   = "The given JSON representation of a Virtual End Node is invalid: " + e.Message;
                return false;
            }

        }

        #endregion

        #region ToJSON(CustomVirtualEndNodeSerializer = null, CustomValuesMapSerializer = null)

        /// <summary>
        /// Return a JSON representation of this object, as a VTN answers with
        /// it: with "objectType": "VEN" and its metadata.
        /// </summary>
        /// <param name="CustomVirtualEndNodeSerializer">A delegate to serialize custom Virtual End Nodes.</param>
        /// <param name="CustomValuesMapSerializer">A delegate to serialize custom values maps.</param>
        public JObject ToJSON(CustomJObjectSerializerDelegate<VirtualEndNode>? CustomVirtualEndNodeSerializer   = null,
                              CustomJObjectSerializerDelegate<ValuesMap>?      CustomValuesMapSerializer        = null)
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

                           ClientID is not null
                               ? new JProperty(OpenADRClientID.PropertyName, ClientID)
                               : null,

                                 new JProperty("venName",                VenName),

                           Attributes.Any()
                               ? new JProperty("attributes",             new JArray(Attributes.Select(attribute => attribute.ToJSON(CustomValuesMapSerializer))))
                               : null,

                           OpenADRTargets.ToJSON(Targets)

                       );

            return CustomVirtualEndNodeSerializer is not null
                       ? CustomVirtualEndNodeSerializer(this, json)
                       : json;

        }

        #endregion

        #region ToRequestJSON(ByTheBusinessLogic, CustomValuesMapSerializer = null)

        /// <summary>
        /// Return the JSON this ven is written to a VTN as: a BL_VEN_REQUEST,
        /// with its clientID and targets, or a VEN_VEN_REQUEST, with neither;
        /// without metadata, which the VTN keeps.
        /// </summary>
        /// <param name="ByTheBusinessLogic">Whether the business logic writes it, or the VEN itself.</param>
        /// <param name="CustomValuesMapSerializer">A delegate to serialize custom values maps.</param>
        public JObject ToRequestJSON(Boolean                                      ByTheBusinessLogic,
                                     CustomJObjectSerializerDelegate<ValuesMap>?  CustomValuesMapSerializer   = null)

            => JSONObject.Create(

                         new JProperty("objectType",   (ByTheBusinessLogic
                                                            ? OpenADRv3.ObjectType.BL_VEN_REQUEST
                                                            : OpenADRv3.ObjectType.VEN_VEN_REQUEST).ToString()),

                   ByTheBusinessLogic && ClientID is not null
                       ? new JProperty(OpenADRClientID.PropertyName, ClientID)
                       : null,

                         new JProperty("venName",      VenName),

                   Attributes.Any()
                       ? new JProperty("attributes",   new JArray(Attributes.Select(attribute => attribute.ToJSON(CustomValuesMapSerializer))))
                       : null,

                   ByTheBusinessLogic
                       ? OpenADRTargets.ToJSON(Targets)
                       : null

               );

        #endregion

        #region Clone()

        /// <summary>
        /// Clone this Virtual End Node.
        /// </summary>
        public override VirtualEndNode Clone()

            => new (

                   VenName.   CloneString(),
                   ClientID?. CloneString(),
                   Attributes.Select(attribute => attribute.Clone()),
                   Targets.   Select(target    => target.   CloneString()),
                   RequestObjectType?.Clone(),

                   Id?.       Clone(),
                   Created,
                   LastModification

                );

        #endregion


        #region (static) FillMetadata(VirtualEndNode)

        /// <summary>
        /// Fill the metadata of this Virtual End Node.
        /// </summary>
        /// <param name="VirtualEndNode">A Virtual End Node.</param>
        public static VirtualEndNode FillMetadata(VirtualEndNode VirtualEndNode)
        {

            var now = Timestamp.Now;

            return new (

                       VirtualEndNode.VenName,
                       VirtualEndNode.ClientID,
                       VirtualEndNode.Attributes,
                       VirtualEndNode.Targets,
                       VirtualEndNode.RequestObjectType,

                       VirtualEndNode.Id               ?? VirtualEndNode_Id.NewRandom,
                       VirtualEndNode.Created          ?? now,
                       VirtualEndNode.LastModification ?? now

                   );

        }

        #endregion


        #region Operator overloading

        #region Operator == (VirtualEndNode1, VirtualEndNode2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="VirtualEndNode1">A Virtual End Node.</param>
        /// <param name="VirtualEndNode2">Another Virtual End Node.</param>
        /// <returns>true|false</returns>
        public static Boolean operator == (VirtualEndNode? VirtualEndNode1,
                                           VirtualEndNode? VirtualEndNode2)
        {

            // If both are null, or both are same instance, return true.
            if (ReferenceEquals(VirtualEndNode1, VirtualEndNode2))
                return true;

            // If one is null, but not both, return false.
            if (VirtualEndNode1 is null || VirtualEndNode2 is null)
                return false;

            return VirtualEndNode1.Equals(VirtualEndNode2);

        }

        #endregion

        #region Operator != (VirtualEndNode1, VirtualEndNode2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="VirtualEndNode1">A Virtual End Node.</param>
        /// <param name="VirtualEndNode2">Another Virtual End Node.</param>
        /// <returns>true|false</returns>
        public static Boolean operator != (VirtualEndNode? VirtualEndNode1,
                                           VirtualEndNode? VirtualEndNode2)

            => !(VirtualEndNode1 == VirtualEndNode2);

        #endregion

        #endregion

        #region IEquatable<VirtualEndNode> Members

        #region Equals(Object)

        /// <summary>
        /// Compares two Virtual End Nodes for equality.
        /// </summary>
        /// <param name="Object">A Virtual End Node to compare with.</param>
        public override Boolean Equals(Object? Object)

            => Object is VirtualEndNode virtualEndNode &&
                   Equals(virtualEndNode);

        #endregion

        #region Equals(VirtualEndNode)

        /// <summary>
        /// Compares two Virtual End Nodes for equality.
        /// </summary>
        /// <param name="VirtualEndNode">A Virtual End Node to compare with.</param>
        public Boolean Equals(VirtualEndNode? VirtualEndNode)

            => VirtualEndNode is not null &&

               VenName.Equals(VirtualEndNode.VenName)          &&
               String. Equals(ClientID, VirtualEndNode.ClientID) &&

               Attributes.Count() == VirtualEndNode.Attributes.Count() && Attributes.All(VirtualEndNode.Attributes.Contains) &&
               Targets.   Order().SequenceEqual(VirtualEndNode.Targets.   Order()) &&

            ((!Id.              HasValue && !VirtualEndNode.Id.              HasValue) ||
              (Id.              HasValue &&  VirtualEndNode.Id.              HasValue && Id.              Value.Equals(VirtualEndNode.Id.              Value))) &&

            ((!Created.         HasValue && !VirtualEndNode.Created.         HasValue) ||
              (Created.         HasValue &&  VirtualEndNode.Created.         HasValue && Created.         Value.Equals(VirtualEndNode.Created.         Value))) &&

            ((!LastModification.HasValue && !VirtualEndNode.LastModification.HasValue) ||
              (LastModification.HasValue &&  VirtualEndNode.LastModification.HasValue && LastModification.Value.Equals(VirtualEndNode.LastModification.Value)));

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

                   $"'{VenName}'",

                   ClientID is not null
                       ? $" as '{ClientID}'"
                       : "",

                   Attributes.Any()
                       ? $" with '{Attributes.AggregateWith(", ")}'"
                       : "",

                   Targets.   Any()
                       ? $" at '{Targets.AggregateWith(", ")}'"
                       : ""

               );

        #endregion

    }

}
