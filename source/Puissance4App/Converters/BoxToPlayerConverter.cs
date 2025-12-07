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
    internal class BoxToPlayerConverter : BindableObject, IValueConverter
    {

        public static readonly BindableProperty TextPlayer1Property = BindableProperty.Create("TextPlayer1", typeof(string), typeof(BoxToPlayerConverter), "P1");

        public static readonly BindableProperty TextPlayer2Property = BindableProperty.Create("TextPlayer2", typeof(string), typeof(BoxToPlayerConverter), "P2");

        public static readonly BindableProperty TextEmptyProperty = BindableProperty.Create("TextEmpty", typeof(string), typeof(BoxToPlayerConverter), ".");

        public string TextPlayer1
        {
            get => (string)GetValue(TextPlayer1Property);
            set => SetValue(TextPlayer1Property, value);
        }
        public string TextPlayer2
        {
            get => (string)GetValue(TextPlayer2Property);
            set => SetValue(TextPlayer2Property, value);
        }
        public string TextEmpty
        {
            get => (string)GetValue(TextEmptyProperty);
            set => SetValue(TextEmptyProperty, value);
        }



        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Box box)
            {
                if ((Piece.Player1 & box.CurrentPiece) == Piece.Player1) return TextPlayer1;
                else if ((Piece.Player2 & box.CurrentPiece) == Piece.Player2) return TextPlayer2;
                return TextEmpty;
            }
            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
