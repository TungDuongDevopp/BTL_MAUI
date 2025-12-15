using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace NganSach.UI.Converters;

    public class ActiveBgConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var active = Preferences.Get("ActiveRoute", "");
            return active == (string)value ? Color.FromArgb("#3B82F6") : Colors.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class ActiveBorderConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var active = Preferences.Get("ActiveRoute", "");
            return active == (string)value ? Color.FromArgb("#3B82F6") : Color.FromArgb("#60A5FA");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class ActiveTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var active = Preferences.Get("ActiveRoute", "");
            return active == (string)value ? Colors.White : Color.FromArgb("#3B82F6");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }


