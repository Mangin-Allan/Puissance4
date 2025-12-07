using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ModelPuissance4;

namespace Puissance4App.Converters
{
    internal class PieceToColorConverter : BindableObject, IValueConverter
    {
        public static readonly BindableProperty Color1Property = BindableProperty.Create("Color1", typeof(Color), typeof(BoxToColorConverter), Colors.Green);

        public static readonly BindableProperty Color2Property = BindableProperty.Create("Color2", typeof(Color), typeof(BoxToColorConverter), Colors.Blue);

        public static readonly BindableProperty ColorUnknowProperty = BindableProperty.Create("UnknowColor", typeof(Color), typeof(BoxToColorConverter), Colors.DarkSalmon);

        public Color Color1
        {
            get => (Color)GetValue(Color1Property);
            set => SetValue(Color1Property, value);
        }
        public Color Color2
        {
            get => (Color)GetValue(Color2Property);
            set => SetValue(Color2Property, value);
        }
        public Color ColorUnknow
        {
            get => (Color)GetValue(ColorUnknowProperty);
            set => SetValue(ColorUnknowProperty, value);
        }



        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Piece piece)
            {
                if ((Piece.Yellow & piece) == Piece.Yellow) return Color1;
                else if ((Piece.Red & piece) == Piece.Red) return Color2;
                return ColorUnknow;
            }
            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
