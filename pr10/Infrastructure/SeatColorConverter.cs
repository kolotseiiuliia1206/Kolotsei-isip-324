using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace CinemaApp.Infrastructure
{
    // Конвертер: определяет цвет места 
    public class SeatColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 3) return new SolidColorBrush(Colors.Pink);

            int seatNumber = (int)values[0];
            var occupiedSeats = values[1] as ObservableCollection<int>;
            int selectedSeat = (int)values[2];

            // Занятое место — серое
            if (occupiedSeats != null && occupiedSeats.Contains(seatNumber))
                return new SolidColorBrush(Color.FromRgb(204, 204, 204)); 

            // Выбранное место — тёмно-розовое
            if (seatNumber == selectedSeat)
                return new SolidColorBrush(Color.FromRgb(199, 21, 133)); 

            // Свободное место — розовое
            return new SolidColorBrush(Color.FromRgb(255, 105, 180)); 
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // свободно ли место
    public class SeatEnabledConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2) return true;

            int seatNumber = (int)values[0];
            var occupiedSeats = values[1] as ObservableCollection<int>;

            return occupiedSeats == null || !occupiedSeats.Contains(seatNumber);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}