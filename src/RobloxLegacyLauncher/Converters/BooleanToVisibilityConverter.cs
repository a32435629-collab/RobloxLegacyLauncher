namespace RobloxLegacyLauncher.Converters;
public sealed class BooleanToVisibilityConverter : System.Windows.Data.IValueConverter
{
 public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture) => value is true ? System.Windows.Visibility.Visible : System.Windows.Visibility.Collapsed;
 public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture) => value is System.Windows.Visibility.Visible;
}
