using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Converters
{
    // «Скидка красным» (пункт 8, способ 1: колонка «Скидка, %» в списке).
    // value — decimal DiscountPercent из App.Context. Красный берётся ИЗ РЕСУРСА (пункт 6, балл),
    // а не Brushes.Red — один источник цветов на весь интерфейс.
    [ValueConversion(typeof(decimal), typeof(Brush))]
    public class DiscountColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Brush red = Application.Current.TryFindResource("BrushDiscountRed") as Brush ?? Brushes.Red;
            Brush normal = Application.Current.TryFindResource("BrushText") as Brush ?? Brushes.Black;
            return value is decimal d && d > 0 ? red : normal;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();   // показ односторонний
        }
    }
}