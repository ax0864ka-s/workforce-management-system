using System;

namespace Informatics.TimeStampingProgram.Helpers
{
    public static class DateTimeUtils
    {
        /// Returns the last second (23:59:59) of the specified date.
        public static DateTime EndOfDaySecond(DateTime dt)
        {
            return dt.Date.AddDays(1).AddSeconds(-1);
        }
    }
}
