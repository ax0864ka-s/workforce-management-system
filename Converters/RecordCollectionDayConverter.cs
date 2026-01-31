using Informatics.TimeStampingProgram.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Converters;

//Takes an ObservableCollection as object and the number of a day in a month as parameter
//and returns true if a WorkShift or WorkRecord exists for that day.
public class RecordCollectionDayConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        // Try to parse the parameter to int
        int day;
        if (parameter is int i)
            day = i;
        else if (parameter is string s && int.TryParse(s, out var parsed))
            day = parsed;
        else
            return false;

        if (value is ObservableCollection<WorkShift> workShifts && workShifts != null)
        {
            return workShifts.Any(ws => ws.StartTime.Day == day);
        }
        else if (value is ObservableCollection<WorkRecord> workRecords && workRecords != null)
        {
            return workRecords.Any(wr => wr.ClockInTime.Day == day);
        }
        else
        {
            return false;
        }
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
