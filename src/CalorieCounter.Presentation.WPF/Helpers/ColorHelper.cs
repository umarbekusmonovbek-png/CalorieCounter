using System.Windows.Media;

namespace CalorieCounter.Presentation.WPF.Helpers
{
    public static class ColorHelper
    {
        public static SolidColorBrush GetBrushFromName(string colorName)
        {
            return colorName switch
            {
                "Orange" => new SolidColorBrush(Color.FromRgb(243, 156, 18)),
                "Red" => new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                "Green" => new SolidColorBrush(Color.FromRgb(39, 174, 96)),
                "Gray" => new SolidColorBrush(Color.FromRgb(149, 165, 166)),
                _ => new SolidColorBrush(Colors.White)
            };
        }

        public static SolidColorBrush GetDefaultBrush()
        {
            return new SolidColorBrush(Colors.White);
        }

        public static SolidColorBrush GetTransparentBrush()
        {
            return new SolidColorBrush(Colors.Transparent);
        }

        public static SolidColorBrush GetTodayBrush()
        {
            return new SolidColorBrush(Color.FromRgb(52, 152, 219));
        }

        public static SolidColorBrush GetDarkSlateGrayBrush()
        {
            return new SolidColorBrush(Color.FromRgb(47, 79, 79));
        }

        public static SolidColorBrush GetLightGrayBrush()
        {
            return new SolidColorBrush(Color.FromRgb(211, 211, 211));
        }
    }
}