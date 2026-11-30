using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using DTO;
using System.Collections.ObjectModel;

namespace ApartmentExchange.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ObservableCollection<ApartmentDto> _apartments = new()
        {
            new ApartmentDto { City = "ירושלים", Street = "יפו", Details = "דירה מרווחת" }
        };

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string city = CityBox.Text.Trim();
            string street = StreetBox.Text.Trim();
            string details = DetailsBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(city))
            {
                StatusText.Text = "יש להזין עיר.";
                CityBox.Focus();
                return;
            }

            _apartments.Add(new ApartmentDto
            {
                City = city,
                Street = street,
                Details = details.Length == 0 ? null : details
            });

            CityBox.Clear();
            StreetBox.Clear();
            DetailsBox.Clear();
            StatusText.Text = "הדירה נוספה.";
            CityBox.Focus();
        }

        private void ShowList_Click(object sender, RoutedEventArgs e)
        {
            var window = new ApartmentListWindow(_apartments)
            {
                Owner = this
            };

            window.ShowDialog();
        }
    }
}