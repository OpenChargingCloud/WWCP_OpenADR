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
    /// A resource of a Virtual End Node, as OpenADR 3.1 has it: an object of
    /// its own below "/resources", no longer inside the ven.
    /// </summary>
    /// <remarks>
    /// Two may write one, as a ven. The business logic (BL) writes a
    /// BL_RESOURCE_REQUEST, which names the clientID of the VEN and may grant
    /// targets; a VEN writes a VEN_RESOURCE_REQUEST, which may carry neither.
    /// Both name the ven the resource is of by its venID. What a VTN answers
    /// is a resource with "objectType": "RESOURCE", as the examples of the
    /// User Guide have it.
    /// </remarks>
    public class Resource : AOpenADRObject<Resource_Id>
    {

        #region Properties

        /// <summary>
        /// The name of the resource, which is expected to be unique within
        /// the scope of its ven. AGGREGATED_REPORT stands for the data of more
        /// than one resource.
        /// </summary>
        [Mandatory]
        public String                  ResourceName         { get; }

        /// <summary>
        /// The identification of the Virtual End Node (VEN) this resource is
        /// of: required since OpenADR 3.1, where it is no longer in the path.
        /// </summary>
        [Mandatory]
        public VirtualEndNode_Id       VirtualEndNodeId     { get; }

        /// <summary>
        /// Who the VTN knows the VEN by: the clientID its token stands for.
        /// The business logic names it; for a VEN that writes its own
        /// resource, the VTN takes it from the token.
        /// </summary>
        [Optional]
        public String?                 ClientID             { get; }

        /// <summary>
        /// The optional enumeration of valuesMap objects describing attributes.
        /// </summary>
        [Optional]
        public IEnumerable<ValuesMap>  Attributes           { get; }

        /// <summary>
        /// The targets the business logic granted the VEN by this resource:
        /// with those of its ven, what decides which programs and events it
        /// may read.
        /// </summary>
        [Optional]
        public IEnumerable<String>     Targets              { get; }

        /// <summary>
        /// What the JSON this resource was read from said it was: RESOURCE
        /// for what a VTN answers, BL_RESOURCE_REQUEST or VEN_RESOURCE_REQUEST
        /// for what is written to one; null where it said nothing.
        /// </summary>
        [Optional]
        public ObjectType?             RequestObjectType    { get; }

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Create a new resource.
        /// </summary>
        /// <param name="ResourceName">The name of the resource, unique within the scope of its ven.</param>
        /// <param name="VirtualEndNodeId">The identification of the ven this resource is of.</param>
        /// <param name="ClientID">Who the VTN knows the VEN by.</param>
        /// <param name="Attributes">An optional enumeration of valuesMap objects describing attributes.</param>
        /// <param name="Targets">The optional targets the business logic granted the VEN by this resource.</param>
        /// <param name="RequestObjectType">What the JSON this resource was read from said it was.</param>
        ///
        /// <param name="Id">The optional unique identification of this resource.</param>
        /// <param name="Created">The optional date and time when this resource was created.</param>
        /// <param name="LastModification">The optional date and time when this resource was last modified.</param>
        public Resource(String                   ResourceName,
                        VirtualEndNode_Id        VirtualEndNodeId,
                              String?                  ClientID            = null,
                              IEnumerable<ValuesMap>?  Attributes          = null,
                              IEnumerable<String>?     Targets             = null,
                              ObjectType?              RequestObjectType   = null,

                              Resource_Id?             Id                  = null,
                              DateTimeOffset?          Created             = null,
                              DateTimeOffset?          LastModification    = null)

            : base(ObjectType.RESOURCE,
                   Id,
                   Created,
                   LastModification)

        {

            this.ResourceName       = ResourceName;
            this.VirtualEndNodeId   = VirtualEndNodeId;
            this.ClientID           = ClientID;
            this.Attributes         = Attributes?.Distinct() ?? [];
            this.Targets            = Targets?.   Distinct() ?? [];
            this.RequestObjectType  = RequestObjectType;

            unchecked
            {

                hashCode =  this.ResourceName.    GetHashCode() * 11 ^
                            this.VirtualEndNodeId.GetHashCode() *  7 ^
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
        // resource:
        //   allOf:
        //     - $ref: '#/components/schemas/objectMetadata'
        //     - $ref: '#/components/schemas/BlResourceRequest'
        //
        // BlResourceRequest:
        //   required: [ objectType, clientID, resourceName, venID ]
        //   properties:
        //     objectType:    enum [ BL_RESOURCE_REQUEST ]
        //     clientID:      $ref clientID
        //     targets:       array of $ref target
        //     resourceName:  $ref resourceName
        //     venID:         $ref objectID
        //     attributes:    array of $ref valuesMap
        //
        // VenResourceRequest:
        //   required: [ objectType, resourceName, venID ]
        //   properties:
        //     objectType:    enum [ VEN_RESOURCE_REQUEST ]
        //     resourceName:  $ref resourceName
        //     venID:         $ref objectID
        //     attributes:    array of $ref valuesMap

        #endregion

        #region (static) TryParse(JSON, out Resource, CustomResourceParser = null)

        // Note: The following is needed to satisfy pattern matching delegates! Do not refactor it!

        /// <summary>
        /// Try to parse the given JSON representation of a resource.
        /// </summary>
        /// <param name="JSON">The JSON to be parsed.</param>
        /// <param name="Resource">The parsed resource.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        public static Boolean TryParse(JObject                                   JSON,
                                       [NotNullWhen(true)]  out Resource?        Resource,
                                       [NotNullWhen(false)] out String?          ErrorResponse)

            => TryParse(JSON,
                        out Resource,
                        out ErrorResponse,
                        null);


        /// <summary>
        /// Try to parse the given JSON representation of a resource: one a VTN
        /// answers with, a BL_RESOURCE_REQUEST or a VEN_RESOURCE_REQUEST.
        /// </summary>
        /// <param name="JSON">The JSON to be parsed.</param>
        /// <param name="Resource">The parsed resource.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        /// <param name="CustomResourceParser">A delegate to parse custom resources.</param>
        public static Boolean TryParse(JObject                                       JSON,
                                       [NotNullWhen(true)]  out Resource?            Resource,
                                       [NotNullWhen(false)] out String?              ErrorResponse,
                                       CustomJObjectParserDelegate<Resource>?        CustomResourceParser)
        {

            try
            {

                Resource = null;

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
                    objectType != OpenADRv3.ObjectType.RESOURCE            &&
                    objectType != OpenADRv3.ObjectType.BL_RESOURCE_REQUEST &&
                    objectType != OpenADRv3.ObjectType.VEN_RESOURCE_REQUEST)
                {
                    ErrorResponse = $"The object type of a resource must be RESOURCE, BL_RESOURCE_REQUEST or VEN_RESOURCE_REQUEST, not '{objectType}'!";
                    return false;
                }

                #endregion

                #region ResourceName        [mandatory]

                if (!JSON.ParseMandatoryText("resourceName",
                                             "resource name",
                                             out String? resourceName,
                                             out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region VirtualEndNodeId    [mandatory]

                if (!JSON.ParseMandatory("venID",
                                         "ven identification",
                                         VirtualEndNode_Id.TryParse,
                                         out VirtualEndNode_Id venId,
                                         out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region ClientID            [optional]

                // Required of the business logic, which names the VEN it
                // writes a resource for; never written by a VEN.
                if (!OpenADRClientID.TryParse(JSON,
                                              objectType == OpenADRv3.ObjectType.BL_RESOURCE_REQUEST,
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

                if (objectType == OpenADRv3.ObjectType.VEN_RESOURCE_REQUEST &&
                   (clientID is not null || targets.Count > 0))
                {
                    ErrorResponse = "A VEN_RESOURCE_REQUEST carries neither a clientID nor targets: the VTN takes the one from the token, and only the business logic grants the other!";
                    return false;
                }

                #endregion


                #region Id                  [optional]

                if (JSON.ParseOptional("id",
                                       "resource identification",
                                       Resource_Id.TryParse,
                                       out Resource_Id? id,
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


                Resource = new Resource(

                                     resourceName,
                                     venId,
                                     clientID,
                                     attributes,
                                     targets,
                                     objectType,

                                     id,
                                     created,
                                     lastModification

                                 );

                if (CustomResourceParser is not null)
                    Resource = CustomResourceParser(JSON,
                                                    Resource);

                return true;

            }
            catch (Exception e)
            {
                Resource        = default;
                ErrorResponse   = "The given JSON representation of a resource is invalid: " + e.Message;
                return false;
            }

        }

        #endregion

        #region ToJSON(CustomResourceSerializer = null, CustomValuesMapSerializer = null)

        /// <summary>
        /// Return a JSON representation of this object, as a VTN answers with
        /// it: with "objectType": "RESOURCE" and its metadata.
        /// </summary>
        /// <param name="CustomResourceSerializer">A delegate to serialize custom resources.</param>
        /// <param name="CustomValuesMapSerializer">A delegate to serialize custom values maps.</param>
        public JObject ToJSON(CustomJObjectSerializerDelegate<Resource>?       CustomResourceSerializer         = null,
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

                                 new JProperty("resourceName",           ResourceName),
                                 new JProperty("venID",                  VirtualEndNodeId.      ToString()),

                           Attributes.Any()
                               ? new JProperty("attributes",             new JArray(Attributes.Select(attribute => attribute.ToJSON(CustomValuesMapSerializer))))
                               : null,

                           OpenADRTargets.ToJSON(Targets)

                       );

            return CustomResourceSerializer is not null
                       ? CustomResourceSerializer(this, json)
                       : json;

        }

        #endregion

        #region ToRequestJSON(ByTheBusinessLogic, CustomValuesMapSerializer = null)

        /// <summary>
        /// Return the JSON this resource is written to a VTN as: a
        /// BL_RESOURCE_REQUEST, with its clientID and targets, or a
        /// VEN_RESOURCE_REQUEST, with neither; without metadata, which the VTN
        /// keeps.
        /// </summary>
        /// <param name="ByTheBusinessLogic">Whether the business logic writes it, or the VEN itself.</param>
        /// <param name="CustomValuesMapSerializer">A delegate to serialize custom values maps.</param>
        public JObject ToRequestJSON(Boolean                                      ByTheBusinessLogic,
                                     CustomJObjectSerializerDelegate<ValuesMap>?  CustomValuesMapSerializer   = null)

            => JSONObject.Create(

                         new JProperty("objectType",   (ByTheBusinessLogic
                                                            ? OpenADRv3.ObjectType.BL_RESOURCE_REQUEST
                                                            : OpenADRv3.ObjectType.VEN_RESOURCE_REQUEST).ToString()),

                   ByTheBusinessLogic && ClientID is not null
                       ? new JProperty(OpenADRClientID.PropertyName, ClientID)
                       : null,

                         new JProperty("resourceName", ResourceName),
                         new JProperty("venID",        VirtualEndNodeId.ToString()),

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
        /// Clone this resource.
        /// </summary>
        public override Resource Clone()

            => new (

                   ResourceName.CloneString(),
                   VirtualEndNodeId.Clone(),
                   ClientID?. CloneString(),
                   Attributes.Select(attribute => attribute.Clone()),
                   Targets.   Select(target    => target.   CloneString()),
                   RequestObjectType?.Clone(),

                   Id?.       Clone(),
                   Created,
                   LastModification

                );

        #endregion


        #region (static) FillMetadata(Resource)

        /// <summary>
        /// Fill the metadata of this resource.
        /// </summary>
        /// <param name="Resource">A resource.</param>
        public static Resource FillMetadata(Resource Resource)
        {

            var now = Timestamp.Now;

            return new (

                       Resource.ResourceName,
                       Resource.VirtualEndNodeId,
                       Resource.ClientID,
                       Resource.Attributes,
                       Resource.Targets,
                       Resource.RequestObjectType,

                       Resource.Id               ?? Resource_Id.NewRandom,
                       Resource.Created          ?? now,
                       Resource.LastModification ?? now

                   );

        }

        #endregion


        #region Operator overloading

        #region Operator == (Resource1, Resource2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Resource1">A resource.</param>
        /// <param name="Resource2">Another resource.</param>
        /// <returns>true|false</returns>
        public static Boolean operator == (Resource? Resource1,
                                           Resource? Resource2)
        {

            // If both are null, or both are same instance, return true.
            if (ReferenceEquals(Resource1, Resource2))
                return true;

            // If one is null, but not both, return false.
            if (Resource1 is null || Resource2 is null)
                return false;

            return Resource1.Equals(Resource2);

        }

        #endregion

        #region Operator != (Resource1, Resource2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Resource1">A resource.</param>
        /// <param name="Resource2">Another resource.</param>
        /// <returns>true|false</returns>
        public static Boolean operator != (Resource? Resource1,
                                           Resource? Resource2)

            => !(Resource1 == Resource2);

        #endregion

        #endregion

        #region IEquatable<Resource> Members

        #region Equals(Object)

        /// <summary>
        /// Compares two resources for equality.
        /// </summary>
        /// <param name="Object">A resource to compare with.</param>
        public override Boolean Equals(Object? Object)

            => Object is Resource resource &&
                   Equals(resource);

        #endregion

        #region Equals(Resource)

        /// <summary>
        /// Compares two resources for equality.
        /// </summary>
        /// <param name="Resource">A resource to compare with.</param>
        public Boolean Equals(Resource? Resource)

            => Resource is not null &&

               ResourceName.    Equals(Resource.ResourceName)     &&
               VirtualEndNodeId.Equals(Resource.VirtualEndNodeId) &&
               String. Equals(ClientID, Resource.ClientID) &&

               Attributes.Count() == Resource.Attributes.Count() && Attributes.All(Resource.Attributes.Contains) &&
               Targets.   Order().SequenceEqual(Resource.Targets.   Order()) &&

            ((!Id.              HasValue && !Resource.Id.              HasValue) ||
              (Id.              HasValue &&  Resource.Id.              HasValue && Id.              Value.Equals(Resource.Id.              Value))) &&

            ((!Created.         HasValue && !Resource.Created.         HasValue) ||
              (Created.         HasValue &&  Resource.Created.         HasValue && Created.         Value.Equals(Resource.Created.         Value))) &&

            ((!LastModification.HasValue && !Resource.LastModification.HasValue) ||
              (LastModification.HasValue &&  Resource.LastModification.HasValue && LastModification.Value.Equals(Resource.LastModification.Value)));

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

                   $"'{ResourceName}' of '{VirtualEndNodeId}'",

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
