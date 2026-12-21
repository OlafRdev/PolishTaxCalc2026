using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PolishTaxCalc2026
{
    /// <summary>
    /// Logika interakcji dla klasy About.xaml
    /// </summary>
    public partial class About : Window
    {
        string[] miesiace = { "", "Styczeń", "Luty", "Marzec", "Kwiecień", "Maj", "Czerwiec", "Lipiec", "Sierpień", "Wrzesień", "Październik", "Listopad", "Grudzień" };
        int rok = 2026;
        public About()
        {
            InitializeComponent(); 
            Date.Text = $"OlafRdev, {miesiace[12]} {rok}";
        }

        private void Info_Click(object sender, RoutedEventArgs e)
        {
            string message = "Wyniki mają charakter orientacyjny i nie stanowią porady podatkowej ani prawnej.\n \nKalkulator stosuje uproszczenia (m.in. pełny rok składek ZUS, brak wszystkich ulg i szczególnych przypadków).\n \nPrzed podjęciem decyzji skonsultuj się z doradcą podatkowym lub sprawdź dane na podatki.gov.pl i zus.pl.";
            MessageBox.Show(message, "Informacje użytkowe", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
