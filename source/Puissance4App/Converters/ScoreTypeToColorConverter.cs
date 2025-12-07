using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Puissance4App.Pages;

namespace Puissance4App.Converters
{
    internal class ScoreTypeToColorConverter : BindableObject, IValueConverter
    {
        //public Color ColorHighScore { get; set; } = Colors.Red;
        //public Color ColorLastScore { get; set; } = Colors.Yellow;

        public static readonly BindableProperty ColorHighScoreProperty = BindableProperty.Create("ColorHighScore", typeof(Color), typeof(ScoreTypeToColorConverter), Colors.Green);

        public static readonly BindableProperty ColorLastScoreProperty = BindableProperty.Create("ColorLastScore", typeof(Color), typeof(ScoreTypeToColorConverter), Colors.Blue);

        public Color ColorHighScore
        {
            get => (Color)GetValue(ColorHighScoreProperty);
            set => SetValue(ColorHighScoreProperty, value);
        }
        public Color ColorLastScore
        {
            get => (Color)GetValue(ColorLastScoreProperty);
            set => SetValue(ColorLastScoreProperty, value);
        }

        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is Score.ScoreType scoreType)
            {
                switch (scoreType)
                {
                    case Score.ScoreType.HighScore:
                        return ColorHighScore;
                    case Score.ScoreType.LastScore:
                        return ColorLastScore;
                }
            }

            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
