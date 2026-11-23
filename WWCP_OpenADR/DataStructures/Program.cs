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
using org.GraphDefined.Vanaheimr.Hermod.HTTP;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3
{

    /// <summary>
    /// Provides program specific metadata from a Virtual Top Node (VTN)
    /// to a Virtuel End Node (VEN).
    /// </summary>
    /// <remarks>
    /// OpenADR 3.1 keeps of a program its name, its temporal span, its
    /// descriptions, its payload descriptors and its targets. What 3.0.1 had
    /// beside them - the long name, the retailer and its long name, the
    /// program type, the country, the principal subdivision, binding events
    /// and local price - are attributes now: valuesMaps of the types
    /// PROGRAM_LONG_NAME, RETAILER_NAME, RETAILER_LONG_NAME, PROGRAM_TYPE,
    /// COUNTRY, PRINCIPAL_SUBDIVISION, BINDING_EVENTS and LOCAL. The time zone
    /// offset is gone without a successor. The targets are strings.
    /// </remarks>
    public class Program : AOpenADRObject<Program_Id>
    {

        #region Properties

        /// <summary>
        /// The short name to uniquely identify the program.
        /// </summary>
        [Mandatory]
        public String                           ProgramName             { get; }

        /// <summary>
        /// The temporal span of the program, could be years long.
        /// </summary>
        [Optional]
        public IntervalPeriod?                  IntervalPeriod          { get; }

        /// <summary>
        /// The optional enumeration of program descriptions: where a human
        /// or a machine reads what the program is.
        /// </summary>
        [Optional]
        public IEnumerable<URL>                 ProgramDescriptions     { get; }

        /// <summary>
        /// The enumeration of payload descriptors.
        /// </summary>
        [Optional]
        public IEnumerable<APayloadDescriptor>  PayloadDescriptors      { get; }

        /// <summary>
        /// The attributes of the program, e.g. its PROGRAM_LONG_NAME or its
        /// RETAILER_NAME.
        /// </summary>
        [Optional]
        public IEnumerable<ValuesMap>           Attributes              { get; }

        /// <summary>
        /// The targets of the program.
        /// </summary>
        [Optional]
        public IEnumerable<String>              Targets                 { get; }

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Create a new program.
        /// </summary>
        /// <param name="ProgramName">A short name to uniquely identify the program.</param>
        ///
        /// <param name="IntervalPeriod">An optional temporal span of the program, could be years long.</param>
        /// <param name="ProgramDescriptions">An optional enumeration of program descriptions.</param>
        /// <param name="PayloadDescriptors">An optional enumeration of payload descriptors.</param>
        /// <param name="Attributes">An optional enumeration of attributes.</param>
        /// <param name="Targets">An optional enumeration of targets.</param>
        ///
        /// <param name="Id">The optional unique identification of this program.</param>
        /// <param name="Created">The optional date and time when this program was created.</param>
        /// <param name="LastModification">The optional date and time when this program was last modified.</param>
        public Program(String                            ProgramName,

                       IntervalPeriod?                   IntervalPeriod         = null,
                       IEnumerable<URL>?                 ProgramDescriptions    = null,
                       IEnumerable<APayloadDescriptor>?  PayloadDescriptors     = null,
                       IEnumerable<ValuesMap>?           Attributes             = null,
                       IEnumerable<String>?              Targets                = null,

                       Program_Id?                       Id                     = null,
                       DateTimeOffset?                   Created                = null,
                       DateTimeOffset?                   LastModification       = null)

            : base(ObjectType.PROGRAM,
                   Id,
                   Created,
                   LastModification)

        {

            this.ProgramName           = ProgramName;

            this.IntervalPeriod        = IntervalPeriod;
            this.ProgramDescriptions   = ProgramDescriptions?.Distinct() ?? [];
            this.PayloadDescriptors    = PayloadDescriptors?. Distinct() ?? [];
            this.Attributes            = Attributes?.         Distinct() ?? [];
            this.Targets               = Targets?.            Distinct() ?? [];

            unchecked
            {

                hashCode = this.ProgramName.          GetHashCode()       * 13 +
                          (this.IntervalPeriod?.      GetHashCode() ?? 0) * 11 +
                           this.ProgramDescriptions.  CalcHashCode()      *  7 +
                           this.PayloadDescriptors.   CalcHashCode()      *  5 +
                           this.Attributes.           CalcHashCode()      *  3 +
                           this.Targets.              CalcHashCode()      *  2 +

                           base.                      GetHashCode();

            }

        }

        #endregion


        #region Documentation

        // OpenADR 3.1.0:
        //
        // program:
        //   type: object
        //   description: Server provided representation of program
        //   allOf:
        //     - $ref: '#/components/schemas/objectMetadata'
        //     - $ref: '#/components/schemas/programRequest'
        //
        // programRequest:
        //   type: object
        //   description: Client provided description of program
        //   required:
        //     - programName
        //   properties:
        //     programName:
        //       type: string
        //       description: Short name to uniquely identify program.
        //       minLength: 1
        //       maxLength: 128
        //       example: ResTOU
        //     intervalPeriod:
        //       $ref: '#/components/schemas/intervalPeriod'
        //     programDescriptions:
        //       type: array
        //       description: A list of programDescriptions
        //       items:
        //         required:
        //           - URL
        //         properties:
        //           URL:
        //             type: string
        //             format: uri
        //             minLength: 2
        //             maxLength: 8000
        //             description: A human or machine readable program description
        //             example: https://www.myCorporation.com/myProgramDescription
        //       nullable: true
        //       default: null
        //     payloadDescriptors:
        //       type: array
        //       description: A list of payloadDescriptors.
        //       items:
        //         anyOf:
        //           - $ref: '#/components/schemas/eventPayloadDescriptor'
        //           - $ref: '#/components/schemas/reportPayloadDescriptor'
        //         discriminator:
        //           propertyName: objectType
        //       nullable: true
        //       default: null
        //     attributes:
        //       type: array
        //       description: A list of valuesMap objects describing attributes.
        //       items:
        //         $ref: '#/components/schemas/valuesMap'
        //       nullable: true
        //       default: null
        //     targets:
        //       type: array
        //       description: A list of targets.
        //       items:
        //         $ref: '#/components/schemas/target'
        //       nullable: true
        //       default: null

        #endregion

        #region (static) TryParse(JSON, out Program, CustomProgramParser = null)

        // Note: The following is needed to satisfy pattern matching delegates! Do not refactor it!

        /// <summary>
        /// Try to parse the given JSON representation of a program.
        /// </summary>
        /// <param name="JSON">The JSON to be parsed.</param>
        /// <param name="Program">The parsed program.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        public static Boolean TryParse(JObject                            JSON,
                                       [NotNullWhen(true)]  out Program?  Program,
                                       [NotNullWhen(false)] out String?   ErrorResponse)

            => TryParse(JSON,
                        out Program,
                        out ErrorResponse,
                        null);


        /// <summary>
        /// Try to parse the given JSON representation of a program.
        /// </summary>
        /// <param name="JSON">The JSON to be parsed.</param>
        /// <param name="Program">The parsed program.</param>
        /// <param name="ErrorResponse">An optional error response.</param>
        /// <param name="CustomProgramParser">A delegate to parse custom programs.</param>
        public static Boolean TryParse(JObject                                JSON,
                                       [NotNullWhen(true)]  out Program?      Program,
                                       [NotNullWhen(false)] out String?       ErrorResponse,
                                       CustomJObjectParserDelegate<Program>?  CustomProgramParser)
        {

            try
            {

                Program = null;

                #region ProgramName             [mandatory]

                if (!JSON.ParseMandatoryText("programName",
                                             "program name",
                                             out String? programName,
                                             out ErrorResponse))
                {
                    return false;
                }

                #endregion

                #region IntervalPeriod          [optional]

                if (JSON.ParseOptionalJSON("intervalPeriod",
                                           "interval period",
                                           IntervalPeriod.TryParse,
                                           out IntervalPeriod? intervalPeriod,
                                           out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region ProgramDescriptions     [optional]

                // Objects of one "URL" each, as OpenADR 3 has it; not URLs.
                var programDescriptions = new List<URL>();

                if (JSON["programDescriptions"] is JArray programDescriptionsJSONArray)
                {
                    foreach (var programDescriptionJSONToken in programDescriptionsJSONArray)
                    {

                        if (programDescriptionJSONToken is not JObject programDescriptionJSON ||
                            programDescriptionJSON["URL"]?.Type != JTokenType.String           ||
                           !URL.TryParse(programDescriptionJSON["URL"]!.Value<String>()!, out var programDescription))
                        {
                            ErrorResponse = "Every one of the program descriptions must be an object with a 'URL'!";
                            return false;
                        }

                        programDescriptions.Add(programDescription);

                    }
                }

                #endregion

                #region PayloadDescriptors      [optional]

                var payloadDescriptors = new List<APayloadDescriptor>();

                if (JSON["payloadDescriptors"] is JArray payloadDescriptorJSONArray)
                {
                    foreach (var payloadDescriptorJSONToken in payloadDescriptorJSONArray)
                    {
                        if (payloadDescriptorJSONToken is JObject payloadDescriptor)
                        {
                            switch (payloadDescriptor["objectType"]?.Value<String>())
                            {

                                case "EVENT_PAYLOAD_DESCRIPTOR":
                                    if (EventPayloadDescriptor.TryParse(payloadDescriptor,
                                                                        out var eventPayloadDescriptor,
                                                                        out var errorResponse1))
                                        payloadDescriptors.Add(eventPayloadDescriptor);
                                    else
                                    {
                                        ErrorResponse = "The given JSON representation of a payload descriptor is invalid: " + errorResponse1;
                                        return false;
                                    }
                                    break;

                                case "REPORT_PAYLOAD_DESCRIPTOR":
                                    if (ReportPayloadDescriptor.TryParse(payloadDescriptor,
                                                                         out var reportPayloadDescriptor,
                                                                         out var errorResponse2))
                                        payloadDescriptors.Add(reportPayloadDescriptor);
                                    else
                                    {
                                        ErrorResponse = "The given JSON representation of a payload descriptor is invalid: " + errorResponse2;
                                        return false;
                                    }
                                    break;

                                default:
                                    ErrorResponse = "Every payload descriptor must say by its 'objectType' whether it is an EVENT_PAYLOAD_DESCRIPTOR or a REPORT_PAYLOAD_DESCRIPTOR!";
                                    return false;

                            }
                        }
                        else
                        {
                            ErrorResponse = "The given JSON representation of a payload descriptor is invalid!";
                            return false;
                        }
                    }
                }

                #endregion

                #region Attributes              [optional]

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

                #region Targets                 [optional]

                if (!OpenADRTargets.TryParse(JSON,
                                             out var targets,
                                             out ErrorResponse))
                {
                    return false;
                }

                #endregion


                #region Id                      [optional]

                if (JSON.ParseOptional("id",
                                       "program identification",
                                       Program_Id.TryParse,
                                       out Program_Id? id,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region Created                 [optional]

                if (JSON.ParseOptional("createdDateTime",
                                       "created date time",
                                       out DateTimeOffset? created,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion

                #region LastModification        [optional]

                if (JSON.ParseOptional("modificationDateTime",
                                       "modification date time",
                                       out DateTimeOffset? lastModification,
                                       out ErrorResponse))
                {
                    if (ErrorResponse is not null)
                        return false;
                }

                #endregion


                Program = new Program(

                              programName,

                              intervalPeriod,
                              programDescriptions,
                              payloadDescriptors,
                              attributes,
                              targets,

                              id,
                              created,
                              lastModification

                          );

                if (CustomProgramParser is not null)
                    Program = CustomProgramParser(JSON,
                                                  Program);

                return true;

            }
            catch (Exception e)
            {
                Program        = default;
                ErrorResponse  = "The given JSON representation of a program is invalid: " + e.Message;
                return false;
            }

        }

        #endregion

        #region ToJSON(CustomProgramSerializer = null, CustomIntervalPeriodSerializer = null, ...)

        /// <summary>
        /// Return a JSON representation of this object.
        /// </summary>
        /// <param name="CustomProgramSerializer">A delegate to serialize custom programs.</param>
        /// <param name="CustomIntervalPeriodSerializer">A delegate to serialize custom interval periods.</param>
        /// <param name="CustomEventPayloadDescriptorSerializer">A delegate to serialize custom EventPayloadDescriptor objects.</param>
        /// <param name="CustomReportPayloadDescriptorSerializer">A delegate to serialize custom ReportPayloadDescriptor objects.</param>
        /// <param name="CustomValuesMapSerializer">A delegate to serialize custom values maps.</param>
        public JObject ToJSON(CustomJObjectSerializerDelegate<Program>?                  CustomProgramSerializer                   = null,
                              CustomJObjectSerializerDelegate<IntervalPeriod>?           CustomIntervalPeriodSerializer            = null,
                              CustomJObjectSerializerDelegate<EventPayloadDescriptor>?   CustomEventPayloadDescriptorSerializer    = null,
                              CustomJObjectSerializerDelegate<ReportPayloadDescriptor>?  CustomReportPayloadDescriptorSerializer   = null,
                              CustomJObjectSerializerDelegate<ValuesMap>?                CustomValuesMapSerializer                 = null)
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

                                 new JProperty("programName",            ProgramName),

                           IntervalPeriod       is not null
                               ? new JProperty("intervalPeriod",         IntervalPeriod.ToJSON(CustomIntervalPeriodSerializer))
                               : null,

                           ProgramDescriptions.Any()
                               ? new JProperty("programDescriptions",    new JArray(ProgramDescriptions.Select(url => new JObject(new JProperty("URL", url.ToString())))))
                               : null,

                           PayloadDescriptors.Any()
                               ? new JProperty("payloadDescriptors",     new JArray(PayloadDescriptors.Select(aPayloadDescriptor => {

                                     if (aPayloadDescriptor is EventPayloadDescriptor  eventPayloadDescriptor)
                                         return eventPayloadDescriptor. ToJSON(CustomEventPayloadDescriptorSerializer);

                                     if (aPayloadDescriptor is ReportPayloadDescriptor reportPayloadDescriptor)
                                         return reportPayloadDescriptor.ToJSON(CustomReportPayloadDescriptorSerializer);

                                     return aPayloadDescriptor.ToJSON();

                                 })))
                               : null,

                           Attributes.Any()
                               ? new JProperty("attributes",             new JArray(Attributes.Select(attribute => attribute.ToJSON(CustomValuesMapSerializer))))
                               : null,

                           OpenADRTargets.ToJSON(Targets)

                       );

            return CustomProgramSerializer is not null
                       ? CustomProgramSerializer(this, json)
                       : json;

        }

        #endregion

        #region Clone()

        /// <summary>
        /// Clone this program.
        /// </summary>
        public override Program Clone()

            => new (

                   ProgramName.          CloneString(),

                   IntervalPeriod?.      Clone(),
                   ProgramDescriptions.Select(programDescription => programDescription.Clone()),
                   PayloadDescriptors. Select(payloadDescriptor  => payloadDescriptor. Clone()),
                   Attributes.         Select(attribute          => attribute.         Clone()),
                   Targets.            Select(target             => target.            CloneString()),

                   Id?.                  Clone(),
                   Created,
                   LastModification

                );

        #endregion


        #region (static) FillMetadata(Program)

        /// <summary>
        /// Fill the metadata of this program.
        /// </summary>
        /// <param name="Program">A program.</param>
        public static Program FillMetadata(Program Program)
        {

            var now = Timestamp.Now;

            return new (

                       Program.ProgramName,

                       Program.IntervalPeriod,
                       Program.ProgramDescriptions,
                       Program.PayloadDescriptors,
                       Program.Attributes,
                       Program.Targets,

                       Program.Id               ?? Program_Id.NewRandom,
                       Program.Created          ?? now,
                       Program.LastModification ?? now

                   );

        }

        #endregion


        #region Operator overloading

        #region Operator == (Program1, Program2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Program1">A program.</param>
        /// <param name="Program2">Another program.</param>
        /// <returns>true|false</returns>
        public static Boolean operator == (Program? Program1,
                                           Program? Program2)
        {

            // If both are null, or both are same instance, return true.
            if (ReferenceEquals(Program1, Program2))
                return true;

            // If one is null, but not both, return false.
            if (Program1 is null || Program2 is null)
                return false;

            return Program1.Equals(Program2);

        }

        #endregion

        #region Operator != (Program1, Program2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="Program1">A program.</param>
        /// <param name="Program2">Another program.</param>
        /// <returns>true|false</returns>
        public static Boolean operator != (Program? Program1,
                                           Program? Program2)

            => !(Program1 == Program2);

        #endregion

        #endregion

        #region IEquatable<Program> Members

        #region Equals(Object)

        /// <summary>
        /// Compares two programs for equality.
        /// </summary>
        /// <param name="Object">A program to compare with.</param>
        public override Boolean Equals(Object? Object)

            => Object is Program program &&
                   Equals(program);

        #endregion

        #region Equals(Program)

        /// <summary>
        /// Compares two programs for equality.
        /// </summary>
        /// <param name="Program">A program to compare with.</param>
        public Boolean Equals(Program? Program)

            => Program is not null &&

               ProgramName.         Equals        (Program.ProgramName) &&

             ((Id                   is null     && Program.Id                   is null) ||
              (Id                   is not null && Program.Id                   is not null && Id.                  Equals(Program.Id))) &&

             ((Created              is null     && Program.Created              is null) ||
              (Created              is not null && Program.Created              is not null && Created.             Equals(Program.Created))) &&

             ((LastModification     is null     && Program.LastModification     is null) ||
              (LastModification     is not null && Program.LastModification     is not null && LastModification.    Equals(Program.LastModification))) &&

             ((IntervalPeriod       is null     && Program.IntervalPeriod       is null) ||
              (IntervalPeriod       is not null && Program.IntervalPeriod       is not null && IntervalPeriod.      Equals(Program.IntervalPeriod))) &&

               ProgramDescriptions.Order().SequenceEqual(Program.ProgramDescriptions.Order()) &&
               // Neither payload descriptors nor valuesMaps can be ordered:
               // the same ones, in any order.
               PayloadDescriptors.Count() == Program.PayloadDescriptors.Count() && PayloadDescriptors.All(Program.PayloadDescriptors.Contains) &&
               Attributes.        Count() == Program.Attributes.        Count() && Attributes.        All(Program.Attributes.        Contains) &&
               Targets.            Order().SequenceEqual(Program.Targets.            Order());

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

                   $"'{ProgramName}'",

                   Targets.Any()
                       ? $" at '{Targets.AggregateWith(", ")}'"
                       : ""

               );

        #endregion

    }

}
