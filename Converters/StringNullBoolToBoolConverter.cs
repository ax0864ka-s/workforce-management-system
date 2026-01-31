using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Informatics.TimeStampingProgram.Converters;

public class StringNullBoolToBoolConverter : IMultiValueConverter
{
    public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
    {
        foreach (var val in value)
        {
            if (val?.GetType() == null)
            {
                return false;
            } else if (val is string strVal)
            {
                if (string.IsNullOrEmpty(strVal))
                {
                    return false;
                }
            } else if (val is bool boolVal)
            {
                if (!boolVal)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
