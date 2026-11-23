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

using org.GraphDefined.Vanaheimr.Illias;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3
{

    /// <summary>
    /// Extension methods for Value Types
    /// </summary>
    public static class ValueTypeExtensions
    {

        /// <summary>
        /// Indicates whether this value type is null or empty.
        /// </summary>
        /// <param name="ValueType">A value type.</param>
        public static Boolean IsNullOrEmpty(this ValueType? ValueType)
            => !ValueType.HasValue || ValueType.Value.IsNullOrEmpty;

        /// <summary>
        /// Indicates whether this value type is null or empty.
        /// </summary>
        /// <param name="ValueType">A value type.</param>
        public static Boolean IsNotNullOrEmpty(this ValueType? ValueType)
            => ValueType.HasValue && ValueType.Value.IsNotNullOrEmpty;

    }


    /// <summary>
    /// A Value Type
    /// </summary>
    public readonly struct ValueType : IId,
                                       IEquatable<ValueType>,
                                       IComparable<ValueType>
    {

        #region Data

        private readonly static Dictionary<String, ValueType>  lookup = new (StringComparer.OrdinalIgnoreCase);
        private readonly        String                         InternalId;

        #endregion

        #region Properties

        /// <summary>
        /// Indicates whether this value type is null or empty.
        /// </summary>
        public readonly  Boolean                         IsNullOrEmpty
            => InternalId.IsNullOrEmpty();

        /// <summary>
        /// Indicates whether this value type is NOT null or empty.
        /// </summary>
        public readonly  Boolean                         IsNotNullOrEmpty
            => InternalId.IsNotNullOrEmpty();

        /// <summary>
        /// The length of the value type.
        /// </summary>
        public readonly  UInt64                          Length
            => (UInt64) (InternalId?.Length ?? 0);

        /// <summary>
        /// All registered log types.
        /// </summary>
        public static    IEnumerable<ValueType>  All
            => lookup.Values;

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Create a new value type based on the given text.
        /// </summary>
        /// <param name="Text">The text representation of a value type.</param>
        private ValueType(String Text)
        {
            this.InternalId = Text;
        }

        #endregion


        #region (private static) Register(Text)

        private static ValueType Register(String Text)

            => lookup.AddAndReturnValue(
                   Text,
                   new ValueType(Text)
               );

        #endregion


        #region (static) Parse   (Text)

        /// <summary>
        /// Parse the given string as a value type.
        /// </summary>
        /// <param name="Text">A text representation of a value type.</param>
        public static ValueType Parse(String Text)
        {

            if (TryParse(Text, out var valueType))
                return valueType;

            throw new ArgumentException($"Invalid text representation of a value type: '{Text}'!",
                                        nameof(Text));

        }

        #endregion

        #region (static) TryParse(Text)

        /// <summary>
        /// Try to parse the given text as a value type.
        /// </summary>
        /// <param name="Text">A text representation of a value type.</param>
        public static ValueType? TryParse(String Text)
        {

            if (TryParse(Text, out var valueType))
                return valueType;

            return null;

        }

        #endregion

        #region (static) TryParse(Text, out ValueType)

        /// <summary>
        /// Try to parse the given text as a value type.
        /// </summary>
        /// <param name="Text">A text representation of a value type.</param>
        /// <param name="ValueType">The parsed value type.</param>
        public static Boolean TryParse(String Text, out ValueType ValueType)
        {

            Text = Text.Trim();

            if (Text.IsNotNullOrEmpty())
            {

                if (!lookup.TryGetValue(Text, out ValueType))
                    ValueType = Register(Text);

                return true;

            }

            ValueType = default;
            return false;

        }

        #endregion

        #region Clone()

        /// <summary>
        /// Clone this value type.
        /// </summary>
        public ValueType Clone()

            => new (
                   InternalId.CloneString()
               );

        #endregion


        #region Static definitions

        /// <summary>
        /// PRICE
        /// </summary>
        public static ValueType  PRICE    { get; }
            = Register("PRICE");


        #region New event payload types of OpenADR 3.1

        /// <summary>
        /// PRICE_ALTERNATE: the price of a second form of energy, as the program defines it.
        /// </summary>
        public static ValueType  PRICE_ALTERNATE                { get; }
            = Register("PRICE_ALTERNATE");

        /// <summary>
        /// DISPATCH_INSTRUCTION: instructions a VEN maps to the control actions of its resources.
        /// </summary>
        public static ValueType  DISPATCH_INSTRUCTION           { get; }
            = Register("DISPATCH_INSTRUCTION");

        /// <summary>
        /// CONTROL_LEVEL_OFFSET: an integer from -10 to +10, 0 being normal.
        /// </summary>
        public static ValueType  CONTROL_LEVEL_OFFSET           { get; }
            = Register("CONTROL_LEVEL_OFFSET");

        /// <summary>
        /// CONTROL_LEVEL_OFFSET_PERCENT: a fraction from -1.0 to +1.0.
        /// </summary>
        public static ValueType  CONTROL_LEVEL_OFFSET_PERCENT   { get; }
            = Register("CONTROL_LEVEL_OFFSET_PERCENT");

        #endregion

        #region Program attributes of OpenADR 3.1

        // What 3.0.1 had as fields of a program, 3.1 has as its attributes:
        // valuesMaps of these types. Its timeZoneOffset has no successor.

        /// <summary>
        /// PROGRAM_LONG_NAME: the long name of the program, for people.
        /// </summary>
        public static ValueType  PROGRAM_LONG_NAME              { get; }
            = Register("PROGRAM_LONG_NAME");

        /// <summary>
        /// RETAILER_NAME: the short name of the retailer offering the program.
        /// </summary>
        public static ValueType  RETAILER_NAME                  { get; }
            = Register("RETAILER_NAME");

        /// <summary>
        /// RETAILER_LONG_NAME: the long name of the retailer, for people.
        /// </summary>
        public static ValueType  RETAILER_LONG_NAME             { get; }
            = Register("RETAILER_LONG_NAME");

        /// <summary>
        /// PROGRAM_TYPE: a categorization the program defines.
        /// </summary>
        public static ValueType  PROGRAM_TYPE                   { get; }
            = Register("PROGRAM_TYPE");

        /// <summary>
        /// COUNTRY: an ISO 3166-1 alpha-2 country code.
        /// </summary>
        public static ValueType  COUNTRY                        { get; }
            = Register("COUNTRY");

        /// <summary>
        /// PRINCIPAL_SUBDIVISION: an ISO 3166-2 subdivision, e.g. a state.
        /// </summary>
        public static ValueType  PRINCIPAL_SUBDIVISION          { get; }
            = Register("PRINCIPAL_SUBDIVISION");

        /// <summary>
        /// BINDING_EVENTS: whether the events of the program are fixed once sent.
        /// </summary>
        public static ValueType  BINDING_EVENTS                 { get; }
            = Register("BINDING_EVENTS");

        /// <summary>
        /// LOCAL: whether the events are adapted from a grid event (3.0.1's localPrice).
        /// </summary>
        public static ValueType  LOCAL                          { get; }
            = Register("LOCAL");

        #endregion

        #endregion


        #region Operator overloading

        #region Operator == (ValueType1, ValueType2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ValueType1">A value type.</param>
        /// <param name="ValueType2">Another value type.</param>
        /// <returns>true|false</returns>
        public static Boolean operator == (ValueType ValueType1,
                                           ValueType ValueType2)

            => ValueType1.Equals(ValueType2);

        #endregion

        #region Operator != (ValueType1, ValueType2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ValueType1">A value type.</param>
        /// <param name="ValueType2">Another value type.</param>
        /// <returns>true|false</returns>
        public static Boolean operator != (ValueType ValueType1,
                                           ValueType ValueType2)

            => !ValueType1.Equals(ValueType2);

        #endregion

        #region Operator <  (ValueType1, ValueType2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ValueType1">A value type.</param>
        /// <param name="ValueType2">Another value type.</param>
        /// <returns>true|false</returns>
        public static Boolean operator < (ValueType ValueType1,
                                          ValueType ValueType2)

            => ValueType1.CompareTo(ValueType2) < 0;

        #endregion

        #region Operator <= (ValueType1, ValueType2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ValueType1">A value type.</param>
        /// <param name="ValueType2">Another value type.</param>
        /// <returns>true|false</returns>
        public static Boolean operator <= (ValueType ValueType1,
                                           ValueType ValueType2)

            => ValueType1.CompareTo(ValueType2) <= 0;

        #endregion

        #region Operator >  (ValueType1, ValueType2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ValueType1">A value type.</param>
        /// <param name="ValueType2">Another value type.</param>
        /// <returns>true|false</returns>
        public static Boolean operator > (ValueType ValueType1,
                                          ValueType ValueType2)

            => ValueType1.CompareTo(ValueType2) > 0;

        #endregion

        #region Operator >= (ValueType1, ValueType2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ValueType1">A value type.</param>
        /// <param name="ValueType2">Another value type.</param>
        /// <returns>true|false</returns>
        public static Boolean operator >= (ValueType ValueType1,
                                           ValueType ValueType2)

            => ValueType1.CompareTo(ValueType2) >= 0;

        #endregion

        #endregion

        #region IComparable<ValueType> Members

        #region CompareTo(Object)

        /// <summary>
        /// Compares two value type.
        /// </summary>
        /// <param name="Object">A value type to compare with.</param>
        public Int32 CompareTo(Object? Object)

            => Object is ValueType valueType
                   ? CompareTo(valueType)
                   : throw new ArgumentException("The given object is not a value type!",
                                                 nameof(Object));

        #endregion

        #region CompareTo(ValueType)

        /// <summary>
        /// Compares two value type.
        /// </summary>
        /// <param name="ValueType">A value type to compare with.</param>
        public Int32 CompareTo(ValueType ValueType)

            => String.Compare(InternalId,
                              ValueType.InternalId,
                              StringComparison.OrdinalIgnoreCase);

        #endregion

        #endregion

        #region IEquatable<ValueType> Members

        #region Equals(Object)

        /// <summary>
        /// Compares two value type for equality.
        /// </summary>
        /// <param name="Object">A value type to compare with.</param>
        public override Boolean Equals(Object? Object)

            => Object is ValueType valueType &&
                   Equals(valueType);

        #endregion

        #region Equals(ValueType)

        /// <summary>
        /// Compares two value type for equality.
        /// </summary>
        /// <param name="ValueType">A value type to compare with.</param>
        public Boolean Equals(ValueType ValueType)

            => String.Equals(InternalId,
                             ValueType.InternalId,
                             StringComparison.OrdinalIgnoreCase);

        #endregion

        #endregion

        #region (override) GetHashCode()

        /// <summary>
        /// Return the hash code of this object.
        /// </summary>
        public override Int32 GetHashCode()

            => InternalId?.ToLower().GetHashCode() ?? 0;

        #endregion

        #region (override) ToString()

        /// <summary>
        /// Return a text representation of this object.
        /// </summary>
        public override String ToString()

            => InternalId ?? "";

        #endregion

    }

}
