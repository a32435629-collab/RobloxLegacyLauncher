namespace RobloxLegacyLauncher.Converters;
public sealed class ProgressToPercentageConverter : System.Windows.Data.IValueConverter
{
 public object Convert(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture) => value is double progress ? progress.ToString("P0", culture) : "0%";
 public object ConvertBack(object value, System.Type targetType, object parameter, System.Globalization.CultureInfo culture) => System.Windows.Data.Binding.DoNothing;
}
