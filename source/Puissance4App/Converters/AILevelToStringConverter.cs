using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puissance4App.Converters
{
    class AILevelToStringConverter : IValueConverter
    {
        

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is not int i)
                return null;
            switch (i)
            {
                case 1:
                    return "Easy";
                case 2:
                    return "Medium";
                case 3:
                    return "Hard";
            }

            return null;
        }


        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
