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

using org.GraphDefined.Vanaheimr.Illias;

#endregion

namespace cloud.charging.open.protocols.OpenADRv3
{

    /// <summary>
    /// Extension methods for Report Intervals
    /// </summary>
    public static class ReportIntervalsExtensions
    {

        /// <summary>
        /// Indicates whether this report intervals value is null or empty.
        /// </summary>
        /// <param name="ReportIntervals">A report intervals value.</param>
        public static Boolean IsNullOrEmpty(this ReportIntervals? ReportIntervals)
            => !ReportIntervals.HasValue || ReportIntervals.Value.IsNullOrEmpty;

        /// <summary>
        /// Indicates whether this report intervals value is null or empty.
        /// </summary>
        /// <param name="ReportIntervals">A report intervals value.</param>
        public static Boolean IsNotNullOrEmpty(this ReportIntervals? ReportIntervals)
            => ReportIntervals.HasValue && ReportIntervals.Value.IsNotNullOrEmpty;

    }


    /// <summary>
    /// A Report Intervals
    /// </summary>
    public readonly struct ReportIntervals : IId,
                                         IEquatable<ReportIntervals>,
                                         IComparable<ReportIntervals>
    {

        #region Data

        private readonly static Dictionary<String, ReportIntervals>  lookup = new (StringComparer.OrdinalIgnoreCase);
        private readonly        String                         InternalId;

        #endregion

        #region Properties

        /// <summary>
        /// Indicates whether this report intervals value is null or empty.
        /// </summary>
        public readonly  Boolean                         IsNullOrEmpty
            => InternalId.IsNullOrEmpty();

        /// <summary>
        /// Indicates whether this report intervals value is NOT null or empty.
        /// </summary>
        public readonly  Boolean                         IsNotNullOrEmpty
            => InternalId.IsNotNullOrEmpty();

        /// <summary>
        /// The length of the report intervals value.
        /// </summary>
        public readonly  UInt64                          Length
            => (UInt64) (InternalId?.Length ?? 0);

        /// <summary>
        /// All registered log types.
        /// </summary>
        public static    IEnumerable<ReportIntervals>  All
            => lookup.Values;

        #endregion

        #region Constructor(s)

        /// <summary>
        /// Create a new report intervals value based on the given text.
        /// </summary>
        /// <param name="Text">The text representation of a report intervals value.</param>
        private ReportIntervals(String Text)
        {
            this.InternalId = Text;
        }

        #endregion


        #region (private static) Register(Text)

        private static ReportIntervals Register(String Text)

            => lookup.AddAndReturnValue(
                   Text,
                   new ReportIntervals(Text)
               );

        #endregion


        #region (static) Parse   (Text)

        /// <summary>
        /// Parse the given string as a report intervals value.
        /// </summary>
        /// <param name="Text">A text representation of a report intervals value.</param>
        public static ReportIntervals Parse(String Text)
        {

            if (TryParse(Text, out var reportIntervals))
                return reportIntervals;

            throw new ArgumentException($"Invalid text representation of a report intervals value: '{Text}'!",
                                        nameof(Text));

        }

        #endregion

        #region (static) TryParse(Text)

        /// <summary>
        /// Try to parse the given text as a report intervals value.
        /// </summary>
        /// <param name="Text">A text representation of a report intervals value.</param>
        public static ReportIntervals? TryParse(String Text)
        {

            if (TryParse(Text, out var reportIntervals))
                return reportIntervals;

            return null;

        }

        #endregion

        #region (static) TryParse(Text, out ReportIntervals)

        /// <summary>
        /// Try to parse the given text as a report intervals value.
        /// </summary>
        /// <param name="Text">A text representation of a report intervals value.</param>
        /// <param name="ReportIntervals">The parsed report intervals value.</param>
        public static Boolean TryParse(String Text, out ReportIntervals ReportIntervals)
        {

            Text = Text.Trim();

            if (Text.IsNotNullOrEmpty())
            {

                if (!lookup.TryGetValue(Text, out ReportIntervals))
                    ReportIntervals = Register(Text);

                return true;

            }

            ReportIntervals = default;
            return false;

        }

        #endregion

        #region Clone()

        /// <summary>
        /// Clone this report intervals value.
        /// </summary>
        public ReportIntervals Clone()

            => new (
                   InternalId.CloneString()
               );

        #endregion


        #region Static definitions

        /// <summary>
        /// INTERVALS: one report per interval of the event - the default.
        /// </summary>
        public static ReportIntervals  INTERVALS         { get; }
            = Register("INTERVALS");

        /// <summary>
        /// SUB_INTERVALS: the intervals of the event divided further.
        /// </summary>
        public static ReportIntervals  SUB_INTERVALS     { get; }
            = Register("SUB_INTERVALS");

        /// <summary>
        /// OPEN_INTERVALS: intervals not bound to those of the event.
        /// </summary>
        public static ReportIntervals  OPEN_INTERVALS    { get; }
            = Register("OPEN_INTERVALS");

        #endregion


        #region Operator overloading

        #region Operator == (ReportIntervals1, ReportIntervals2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ReportIntervals1">A report intervals value.</param>
        /// <param name="ReportIntervals2">Another report intervals value.</param>
        /// <returns>true|false</returns>
        public static Boolean operator == (ReportIntervals ReportIntervals1,
                                           ReportIntervals ReportIntervals2)

            => ReportIntervals1.Equals(ReportIntervals2);

        #endregion

        #region Operator != (ReportIntervals1, ReportIntervals2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ReportIntervals1">A report intervals value.</param>
        /// <param name="ReportIntervals2">Another report intervals value.</param>
        /// <returns>true|false</returns>
        public static Boolean operator != (ReportIntervals ReportIntervals1,
                                           ReportIntervals ReportIntervals2)

            => !ReportIntervals1.Equals(ReportIntervals2);

        #endregion

        #region Operator <  (ReportIntervals1, ReportIntervals2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ReportIntervals1">A report intervals value.</param>
        /// <param name="ReportIntervals2">Another report intervals value.</param>
        /// <returns>true|false</returns>
        public static Boolean operator < (ReportIntervals ReportIntervals1,
                                          ReportIntervals ReportIntervals2)

            => ReportIntervals1.CompareTo(ReportIntervals2) < 0;

        #endregion

        #region Operator <= (ReportIntervals1, ReportIntervals2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ReportIntervals1">A report intervals value.</param>
        /// <param name="ReportIntervals2">Another report intervals value.</param>
        /// <returns>true|false</returns>
        public static Boolean operator <= (ReportIntervals ReportIntervals1,
                                           ReportIntervals ReportIntervals2)

            => ReportIntervals1.CompareTo(ReportIntervals2) <= 0;

        #endregion

        #region Operator >  (ReportIntervals1, ReportIntervals2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ReportIntervals1">A report intervals value.</param>
        /// <param name="ReportIntervals2">Another report intervals value.</param>
        /// <returns>true|false</returns>
        public static Boolean operator > (ReportIntervals ReportIntervals1,
                                          ReportIntervals ReportIntervals2)

            => ReportIntervals1.CompareTo(ReportIntervals2) > 0;

        #endregion

        #region Operator >= (ReportIntervals1, ReportIntervals2)

        /// <summary>
        /// Compares two instances of this object.
        /// </summary>
        /// <param name="ReportIntervals1">A report intervals value.</param>
        /// <param name="ReportIntervals2">Another report intervals value.</param>
        /// <returns>true|false</returns>
        public static Boolean operator >= (ReportIntervals ReportIntervals1,
                                           ReportIntervals ReportIntervals2)

            => ReportIntervals1.CompareTo(ReportIntervals2) >= 0;

        #endregion

        #endregion

        #region IComparable<ReportIntervals> Members

        #region CompareTo(Object)

        /// <summary>
        /// Compares two report intervals value.
        /// </summary>
        /// <param name="Object">A report intervals value to compare with.</param>
        public Int32 CompareTo(Object? Object)

            => Object is ReportIntervals reportIntervals
                   ? CompareTo(reportIntervals)
                   : throw new ArgumentException("The given object is not a report intervals value!",
                                                 nameof(Object));

        #endregion

        #region CompareTo(ReportIntervals)

        /// <summary>
        /// Compares two report intervals value.
        /// </summary>
        /// <param name="ReportIntervals">A report intervals value to compare with.</param>
        public Int32 CompareTo(ReportIntervals ReportIntervals)

            => String.Compare(InternalId,
                              ReportIntervals.InternalId,
                              StringComparison.OrdinalIgnoreCase);

        #endregion

        #endregion

        #region IEquatable<ReportIntervals> Members

        #region Equals(Object)

        /// <summary>
        /// Compares two report intervals value for equality.
        /// </summary>
        /// <param name="Object">A report intervals value to compare with.</param>
        public override Boolean Equals(Object? Object)

            => Object is ReportIntervals reportIntervals &&
                   Equals(reportIntervals);

        #endregion

        #region Equals(ReportIntervals)

        /// <summary>
        /// Compares two report intervals value for equality.
        /// </summary>
        /// <param name="ReportIntervals">A report intervals value to compare with.</param>
        public Boolean Equals(ReportIntervals ReportIntervals)

            => String.Equals(InternalId,
                             ReportIntervals.InternalId,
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
