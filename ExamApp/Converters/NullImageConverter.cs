using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Converters
{
    // «Если фото в БД нет — заглушка» (пункт 5, способ 1: в XAML колонки «Фото»).
    // value — byte[] из App.Context (EF) / из BuildStub: NULL в БД -> null.
    [ValueConversion(typeof(byte[]), typeof(ImageSource))]
    public class NullImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is byte[] bytes && bytes != null && bytes.Length > 0)
            {
                var img = new BitmapImage();
                img.BeginInit();
                img.CacheOption = BitmapCacheOption.OnLoad;   // данные копируются сразу
                img.StreamSource = new MemoryStream(bytes);    // байты БД -> картинка
                img.EndInit();
                img.Freeze();                                  // можно из другого потока
                return img;
            }

            // Фото нет (NULL в БД) -> placeholder рядом с exe (Content, копируется при сборке).
            return new BitmapImage(new Uri(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Resources", "Images", "placeholder.png")));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();   // показ односторонний: назад не пишем
        }
    }
}