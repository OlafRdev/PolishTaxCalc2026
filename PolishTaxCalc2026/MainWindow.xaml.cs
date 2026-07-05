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

namespace PolishTaxCalc2026
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void fileClose(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void editCut(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(incomeInput.Text);
            incomeInput.Text = "";
        }

        private void editCopy(object sender, RoutedEventArgs e)
        {
            Clipboard.SetText(incomeInput.Text);
        }

        private void infoClick(object sender, RoutedEventArgs e)
        {
            if (TaxTabs.SelectedIndex == 0)
            {
                MessageBox.Show("Skala podatkowa\n\nSkala podatkowa jest domyślną formą opodatkowania PIT.\nW Polsce skala podatkowa składa się z dwóch stawek, oraz kwoty wolnej, składki zdrowotnej w wysokości 9% i daniny solidarnościowej.\nPrzy takiej formie opodatkowania możliwe jest skorzystanie z różnego rodzaju ulg.", "Skala podatkowa", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            else if (TaxTabs.SelectedIndex == 1)
            {
                MessageBox.Show("Podatek liniowy\n\nPodatek liniowy jest formą opodatkowania PIT, w której obowiązuje jednolita stawka podatku w wysokości 19%.\nW przypadku tej formy opodatkowania nie ma kwoty wolnej od podatku, ani możliwości skorzystania z ulg.", "Podatek liniowy", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (TaxTabs.SelectedIndex == 2)
            {
                MessageBox.Show("Ryczałt od przychodów ewidencjonowanych\n\nRyczałt od przychodów ewidencjonowanych jest formą opodatkowania PIT, w której obowiązuje zryczałtowana stawka podatku w wysokości zależnej od rodzaju prowadzonej działalności.\nW przypadku tej formy opodatkowania nie ma kwoty wolnej od podatku, ani możliwości skorzystania z ulg.", "Ryczałt od przychodów ewidencjonowanych", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}