using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace ChatApplication
{
    public class ChatColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2) return Brushes.Gray;

            string messageSender = values[0] as string;
            string windowOwner = values[1] as string;

            return messageSender == windowOwner ?
                new SolidColorBrush((Color)ColorConverter.ConvertFromString("#ff5050")) :
                new SolidColorBrush((Color)ColorConverter.ConvertFromString("#0066ff"));
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => null;
    }

    public class ChatAlignmentConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2) return HorizontalAlignment.Left;

            string messageSender = values[0] as string;
            string windowOwner = values[1] as string;

            return messageSender == windowOwner ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) => null;
    }
}