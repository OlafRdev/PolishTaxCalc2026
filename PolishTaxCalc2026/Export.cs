using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;

namespace PolishTaxCalc2026
{
    internal class Export
    {
        public static void SaveAsText(string? content)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show("Najpierw wykonaj obliczenia.", "Komunikat", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new SaveFileDialog
            {
                Filter = "Plik tekstowy (*.txt)|*.txt",
                DefaultExt = ".txt",
                FileName = $"Podatek {DateTime.Now:dd-MM-yyyy HH.mm}.txt"
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                string text =
                    "PolishTaxCalc2026" + Environment.NewLine +
                    $"Data obliczeń: {DateTime.Now:dd-MM-yyyy HH:mm}" + Environment.NewLine +
                    Environment.NewLine +
                    content.Replace("\r\n", "\n").Replace("\n", Environment.NewLine) + Environment.NewLine;
                File.WriteAllText(dialog.FileName, text, new UTF8Encoding(true));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie udało się zapisać pliku:\n{ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
