using System.Collections.Generic;
using System.Windows;
using DTO;

namespace ApartmentExchange.Wpf
{
    public partial class ApartmentListWindow : Window
    {
        public ApartmentListWindow(IEnumerable<ApartmentDto> apartments)
        {
            InitializeComponent();
            DataContext = apartments;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}