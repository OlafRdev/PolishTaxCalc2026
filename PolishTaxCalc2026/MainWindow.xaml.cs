using System.Globalization;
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

        private void FileClose(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void EditCut(object sender, RoutedEventArgs e)
        {
            (FocusManager.GetFocusedElement(this) as TextBox)?.Cut();
        }

        private void EditCopy(object sender, RoutedEventArgs e)
        {
            (FocusManager.GetFocusedElement(this) as TextBox)?.Copy();
        }

        private void EditPaste(object sender, RoutedEventArgs e)
        {
            (FocusManager.GetFocusedElement(this) as TextBox)?.Paste();
        }

        private void HelpAbout(object sender, RoutedEventArgs e)
        {
            About aboutWindow = new About();
            aboutWindow.ShowDialog();
        }

        private LumpSumRate GetLumpSumRate()
        {
            if (rate2.IsChecked == true)
            {
                return LumpSumRate.Rate2;
            }
            else if (rate3.IsChecked == true)
            {
                return LumpSumRate.Rate3;
            }
            else if (rate55.IsChecked == true)
            {
                return LumpSumRate.Rate55;
            }
            else if (rate85.IsChecked == true)
            {
                return LumpSumRate.Rate85;
            }
            else if (rate10.IsChecked == true)
            {
                return LumpSumRate.Rate10;
            }
            else if (rate12.IsChecked == true)
            {
                return LumpSumRate.Rate12;
            }
            else if (rate125.IsChecked == true)
            {
                return LumpSumRate.Rate125;
            }
            else if (rate14.IsChecked == true)
            {
                return LumpSumRate.Rate14;
            }
            else if (rate15.IsChecked == true)
            {
                return LumpSumRate.Rate15;
            }
            else if (rate17.IsChecked == true)
            {
                return LumpSumRate.Rate17;
            }
            else
            {
                return LumpSumRate.Rate12;
            }
        }

        private void InfoClick(object sender, RoutedEventArgs e)
        {
            if (TaxType.SelectedItem == UOPtab || TaxTabs.SelectedItem == ProgTaxTab)
            {
                MessageBox.Show("Skala podatkowa\n\nSkala podatkowa jest domyślną formą opodatkowania PIT.\nW Polsce skala podatkowa składa się z dwóch stawek, oraz kwoty wolnej, składki zdrowotnej w wysokości 9% i daniny solidarnościowej.\n \nPrzy takiej formie opodatkowania możliwe jest skorzystanie z różnego rodzaju ulg.", "Skala podatkowa", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            else if (TaxTabs.SelectedItem == FlatTaxTab)
            {
                MessageBox.Show("Podatek liniowy\n\nPodatek liniowy jest formą opodatkowania PIT, w której obowiązuje jednolita stawka podatku w wysokości 19%.\n \nW przypadku tej formy opodatkowania nie ma możliwości skorzystania z kwoty wolnej od podatku.", "Podatek liniowy", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else if (TaxTabs.SelectedItem == LumpSumTab)
            {
                MessageBox.Show("Ryczałt od przychodów ewidencjonowanych\n\nRyczałt od przychodów ewidencjonowanych jest formą opodatkowania PIT, w której obowiązuje zryczałtowana stawka podatku w wysokości zależnej od rodzaju prowadzonej działalności.\n \nW przypadku tej formy opodatkowania nie ma możliwości skorzystania z kwoty wolnej od podatku.", "Ryczałt od przychodów ewidencjonowanych", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CalcClick(object sender, RoutedEventArgs e)
        {
            ZusCalculator ZusCalc = new ZusCalculator();
            string SelectedTaxType = "";
            if(TaxType.SelectedItem == UOPtab)
            {
                SelectedTaxType = "UoP";

                if (!decimal.TryParse(incomeInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal income))
                {
                    MessageBox.Show("Podaj poprawne roczne wynagrodzenie brutto.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                    incomeInput.Focus();
                    return;
                }

                if (income < 0)
                {
                    MessageBox.Show("Wynagrodzenie brutto nie może być ujemne.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                    incomeInput.Focus();
                    return;
                }

                UopCalculator calculator = new UopCalculator();
                ReliefCalculator reliefCalculator = new ReliefCalculator();

                if (!int.TryParse(UOPchildrenInput.Text, out int children) || children < 0)
                {
                    MessageBox.Show("Podaj poprawną, nieujemną liczbę dzieci.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                    UOPchildrenInput.Focus();
                    return;
                }

                decimal internet = 0m;

                if (UOPinternetCheck.IsChecked == true)
                {
                    if (!decimal.TryParse(UOPinternetInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out internet) || internet < 0m || internet > 760m)
                    {
                        MessageBox.Show("Podaj kwotę ulgi na internet od 0 do 760 zł.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                        UOPinternetInput.Focus();
                        return;
                    }
                }

                decimal thermo = 0m;

                if (UOPtermoCheck.IsChecked == true)
                {
                    if (!decimal.TryParse(UOPtermoInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out thermo) || thermo < 0m || thermo > 53000m)
                    {
                        MessageBox.Show("Podaj kwotę ulgi termomodernizacyjnej od 0 do 53 000 zł.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                        UOPtermoInput.Focus();
                        return;
                    }
                }

                decimal ikze = 0m;

                if (UOPikzeCheck.IsChecked == true)
                {
                    if (!decimal.TryParse(UOPikzeInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out ikze) || ikze < 0m || ikze > 11304m)
                    {
                        MessageBox.Show("Podaj wpłatę na IKZE od 0 do 11 304 zł.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                        UOPikzeInput.Focus();
                        return;
                    }
                }

                decimal zus = calculator.CalculateSocialContributions(income);

                decimal nfz = calculator.CalculateHealthContribution(income, zus);

                decimal exemptIncome = 0m;

                if (UOPyouthCheck.IsChecked == true || UOPreturnCheck.IsChecked == true)
                {
                    exemptIncome =
                        reliefCalculator.CalcYouthExemption(income);
                }

                decimal taxableIncome = Math.Max(0m, income - exemptIncome);

                decimal taxableShare = income > 0m ? taxableIncome / income : 0m;

                decimal deductibleZus = Math.Round(zus * taxableShare, 2);

                decimal baseCosts = UOPcommuteCheck.IsChecked == true ? 3600m : 3000m;

                decimal deductibleCosts = Math.Min(baseCosts, taxableIncome);

                decimal ikzeRelief = reliefCalculator.CalcIKZE(ikze, false);

                decimal afterReliefs = taxableIncome - ikzeRelief - internet - thermo;

                if (afterReliefs < 0m) afterReliefs = 0m;

                decimal tax = calculator.CalculateTax(afterReliefs, deductibleZus, deductibleCosts);

                decimal childrenRelief = reliefCalculator.CalcChildrenRelief(children);

                tax -= childrenRelief;

                if (tax < 0m) tax = 0m;

                tax = Math.Round(tax, 0, MidpointRounding.AwayFromZero);

                decimal soltax = calculator.CalculateSolidarityTax(taxableIncome, deductibleZus, deductibleCosts);

                decimal total = zus + nfz + tax + soltax;
                decimal net = income - total;

                ResultLabel.Content =
                    $"Typ rozliczenia podatku: {SelectedTaxType:C}\n" +
                    $"Roczny PIT: {tax:C}\n" +
                    $"Roczny ZUS: {zus:C}\n" +
                    $"Roczna składka zdrowotna: {nfz:C}\n" +
                    $"Danina solidarnościowa: {soltax:C}\n" +
                    $"Obciążenia razem: {total:C}\n" +
                    $"Wynagrodzenie netto: {net:C}";
            }
            else if(TaxType.SelectedItem == JDGtab)
            {
                if (!decimal.TryParse(
                revenueInput.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal revenue))
                {
                    MessageBox.Show(
                        "Podaj poprawny przychód.",
                        "Komunikat",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    revenueInput.Focus();
                    return;
                }

                if (revenue < 0)
                {
                    MessageBox.Show(
                        "Przychód nie może być ujemny.",
                        "Komunikat",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    revenueInput.Focus();
                    return;
                }

                if (!decimal.TryParse(
                    costsInput.Text,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal costs))
                {
                    MessageBox.Show(
                        "Podaj poprawne koszty.",
                        "Komunikat",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    costsInput.Focus();
                    return;
                }

                if (costs < 0)
                {
                    MessageBox.Show(
                        "Koszty nie mogą być ujemne.",
                        "Komunikat",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    costsInput.Focus();
                    return;
                }

                decimal income = Math.Max(0m, revenue - costs);

                if (TaxTabs.SelectedItem == ProgTaxTab)
                {
                    ZusType selectedZus = ZusType.Duzy;
                    bool chorobowe = true;
                    SelectedTaxType = "JDG(skala podatkowa)";

                    if (progUlgaZUS.IsChecked == true)
                    {
                        selectedZus = ZusType.UlgaStart;
                    }
                    else if (progPrefZUS.IsChecked == true)
                    {
                        selectedZus = ZusType.Preferencyjny;
                    }
                    else if (progDuzyZUS.IsChecked == true)
                    {
                        selectedZus = ZusType.Duzy;
                    }

                    if (pChor.IsChecked == true)
                    {
                        chorobowe = true;
                    }
                    else
                    {
                        chorobowe = false;
                    }

                    ProgCalculator calculator = new ProgCalculator();
                    ReliefCalculator reliefCalculator = new ReliefCalculator();

                    decimal returnExempt = 0m;

                    if (JDGreturnCheck.IsChecked == true)
                    {
                        returnExempt = reliefCalculator.CalcReturnRelief(revenue);
                    }

                    decimal taxableRevenue = revenue - returnExempt;
                    decimal taxableShare = revenue > 0m ? taxableRevenue / revenue : 0m;

                    decimal deductibleCosts = Math.Round(costs * taxableShare, 2);
                    income = Math.Max(0m, taxableRevenue - deductibleCosts);

                    if (income < 0)
                    {
                        income = 0;
                    }

                    decimal internet = 0m;

                    if (JDGinternetCheck.IsChecked == true)
                    {
                        if (!decimal.TryParse(JDGinternetInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out internet))
                        {
                            MessageBox.Show("Podaj poprawną liczbę.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                            JDGinternetInput.Focus();
                            return;
                        }
                        if (internet > 760)
                        {
                            MessageBox.Show("Maksymalna ulga na internet to 760zł.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                            JDGinternetInput.Focus();
                            return;
                        }
                        if (internet < 0)
                        {
                            MessageBox.Show("Ulga nie może być podana jako ujemna.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                            JDGinternetInput.Focus();
                            return;
                        }
                    }

                    decimal ikze = 0m;

                    if (JDGikzeCheck.IsChecked == true)
                    {
                        if (!decimal.TryParse(JDGikzeInput.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out ikze))
                        {
                            MessageBox.Show("Podaj poprawną kwotę IKZE.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                            JDGikzeInput.Focus();
                            return;
                        }

                        if (ikze < 0)
                        {
                            MessageBox.Show("Wpłata na IKZE nie może być ujemna.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                            JDGikzeInput.Focus();
                            return;
                        }

                        if (ikze > 16956m)
                        {
                            MessageBox.Show("Maksymalna wpłata na IKZE dla osoby prowadzącej działalność gospodarczą w 2026 roku wynosi 16 956 zł.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                            JDGikzeInput.Focus();
                            return;
                        }
                    }

                    decimal ikzeRelief = reliefCalculator.CalcIKZE(ikze, true);

                    decimal internetRelief = internet;
                    decimal taxBase = income - internetRelief - ikzeRelief;

                    if (taxBase < 0)
                    {
                        taxBase = 0;
                    }

                    decimal tax;

                    tax = calculator.CalculateTax(taxBase, selectedZus, chorobowe);

                    int children = 0;

                    if (!int.TryParse(JDGchildrenInput.Text, out children))
                    {
                        MessageBox.Show("Podaj poprawną liczbę dzieci.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                        JDGchildrenInput.Focus();
                        return;
                    }
                    if (children < 0)
                    {
                        MessageBox.Show("Liczba dzieci nie może być ujemna.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Warning);
                        JDGchildrenInput.Focus();
                        return;
                    }

                    decimal childrenRelief = reliefCalculator.CalcChildrenRelief(children);

                    tax -= childrenRelief;
                    if (tax < 0) tax = 0;
                    tax = Math.Round(tax, 0, MidpointRounding.AwayFromZero);

                    decimal zus = ZusCalc.CalculateYearlyZUS(selectedZus, chorobowe);
                    decimal nfz = calculator.CalculateYearlyNFZ(income, selectedZus, chorobowe);
                    decimal soltax = calculator.CalculateSolidarityTax(income, selectedZus, chorobowe);
                    decimal total = tax + zus + nfz + soltax;
                    decimal net = revenue - costs - total;

                    ResultLabel.Content =
                        $"Typ rozliczenia podatku: {SelectedTaxType:C}\n" +
                        $"Podatek PIT: {tax:C}\n" +
                        $"Roczny ZUS: {zus:C}\n" +
                        $"Roczna składka zdrowotna: {nfz:C}\n" +
                        $"Danina solidarnościowa: {soltax:C}\n" +
                        $"Obciążenia razem: {total:C}\n" +
                        $"Dochód netto: {net:C}";
                }
                else if (TaxTabs.SelectedItem == FlatTaxTab)
                {
                    ZusType selectedZus = ZusType.Duzy;
                    bool chorobowe = true;
                    SelectedTaxType = "JDG(podatek liniowy)";

                    if (flatUlgaZUS.IsChecked == true)
                    {
                        selectedZus = ZusType.UlgaStart;
                    }
                    else if (flatPrefZUS.IsChecked == true)
                    {
                        selectedZus = ZusType.Preferencyjny;
                    }
                    else if (flatDuzyZUS.IsChecked == true)
                    {
                        selectedZus = ZusType.Duzy;
                    }

                    if (fChor.IsChecked == true)
                    {
                        chorobowe = true;
                    }
                    else
                    {
                        chorobowe = false;
                    }

                    FlatCalculator calculator = new FlatCalculator();

                    decimal tax = calculator.CalculateTax(income, selectedZus, chorobowe);
                    decimal zus = ZusCalc.CalculateYearlyZUS(selectedZus, chorobowe);
                    decimal nfz = calculator.CalculateYearlyNFZ(income, selectedZus, chorobowe);
                    decimal soltax = calculator.CalculateSolidarityTax(income, selectedZus, chorobowe);
                    decimal total = tax + zus + nfz + soltax;
                    decimal net = revenue - costs - total;

                    ResultLabel.Content =
                        $"Typ rozliczenia podatku: {SelectedTaxType:C}\n" +
                        $"Podatek PIT: {tax:C}\n" +
                        $"Roczny ZUS: {zus:C}\n" +
                        $"Roczna składka zdrowotna: {nfz:C}\n" +
                        $"Danina solidarnościowa: {soltax:C}\n" +
                        $"Obciążenia razem: {total:C}\n" +
                        $"Dochód netto: {net:C}";
                }

                else if (TaxTabs.SelectedItem == LumpSumTab)
                {
                    ZusType selectedZus = ZusType.Duzy;
                    bool chorobowe = true;
                    SelectedTaxType = "JDG(ryczałt)";

                    if (RyczaltUlgaZUS.IsChecked == true)
                    {
                        selectedZus = ZusType.UlgaStart;
                    }
                    else if (RyczaltPrefZUS.IsChecked == true)
                    {
                        selectedZus = ZusType.Preferencyjny;
                    }
                    else if (RyczaltDuzyZUS.IsChecked == true)
                    {
                        selectedZus = ZusType.Duzy;
                    }

                    if (rChor.IsChecked == true)
                    {
                        chorobowe = true;
                    }
                    else
                    {
                        chorobowe = false;
                    }

                    LumpSumCalculator calculator = new LumpSumCalculator();


                    LumpSumRate rate = GetLumpSumRate();
                    decimal zus = ZusCalc.CalculateYearlyZUS(selectedZus, chorobowe);
                    decimal zusDeductible = ZusCalc.CalculateYearlyDeductibleZUS(selectedZus, chorobowe);
                    decimal tax = calculator.CalculateTax(revenue, rate, zusDeductible);
                    decimal nfz = calculator.CalculateYearlyNFZ(revenue);
                    decimal total = tax + zus + nfz;
                    decimal net = revenue - costs - total;

                    ResultLabel.Content =
                        $"Typ rozliczenia podatku: {SelectedTaxType:C}\n" +
                        $"Podatek PIT: {tax:C}\n" +
                        $"Roczny ZUS: {zus:C}\n" +
                        $"Roczna składka zdrowotna: {nfz:C}\n" +
                        $"Obciążenia razem: {total:C}\n" +
                        $"Dochód netto: {net:C}";
                }
            }
            
        }
        private void ExportClick(object sender, RoutedEventArgs e)
        {
            Export.SaveAsText(ResultLabel.Content as string);
        }
    }
}