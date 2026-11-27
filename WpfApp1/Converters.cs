using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WpfApp1;


public class DiscountBackgroundConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        int discount = 0;
        if (value != null)
        {
            int.TryParse(value.ToString(), out discount);
        }

        return discount > 25 ? new SolidColorBrush(Color.FromRgb(0x23, 0xE1, 0xEF)) : Brushes.White;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}


public class CardBackgroundConverter : IMultiValueConverter
{
    private static readonly Brush DiscountBrush = new SolidColorBrush(Color.FromRgb(0x23, 0xE1, 0xEF));
    private static readonly Brush EmptyBrush = new SolidColorBrush(Color.FromRgb(0xD9, 0xD9, 0xD9));

    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        int discount = 0;
        int stock = 0;

        if (values.Length > 0 && values[0] != null)
        {
            int.TryParse(values[0].ToString(), out discount);
        }

        if (values.Length > 1 && values[1] != null)
        {
            int.TryParse(values[1].ToString(), out stock);
        }

        if (discount > 25)
        {
            return DiscountBrush;
        }

        if (stock == 0)
        {
            return EmptyBrush;
        }

        return Brushes.White;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}


public class PhotoConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Load(value as string);
    }

    public static ImageSource? Load(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        try
        {
            string relative = path.Replace('\\', '/').TrimStart('/');
            string onDisk = Path.Combine(AppContext.BaseDirectory, relative.Replace('/', '\\'));
            if (File.Exists(onDisk))
            {
                return LoadUri(new Uri(onDisk, UriKind.Absolute));
            }

            return ResourceImages.Load("/" + relative);
        }
        catch
        {
            return null;
        }
    }

    public static void DeleteFile(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        try
        {
            string relative = path.Replace('\\', '/').TrimStart('/');
            if (!relative.StartsWith("Photos/"))
            {
                return;
            }

            string onDisk = Path.Combine(AppContext.BaseDirectory, relative.Replace('/', '\\'));
            if (File.Exists(onDisk))
            {
                File.Delete(onDisk);
            }
        }
        catch
        {
            
        }
    }

    private static BitmapImage LoadUri(Uri uri)
    {
        var image = new BitmapImage();
        image.BeginInit();
        image.UriSource = uri;
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
        image.EndInit();
        image.Freeze();
        return image;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}

public static class ResourceImages
{
    public static ImageSource? Load(string relativePath)
    {
        try
        {
            var info = System.Windows.Application.GetResourceStream(new Uri(relativePath, UriKind.Relative));
            if (info == null)
            {
                return null;
            }

            using var stream = info.Stream;
            var image = new BitmapImage();
            image.BeginInit();
            image.StreamSource = stream;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
        catch
        {
            return null;
        }
    }
}
