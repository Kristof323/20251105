using System;
using System.IO;
using System.Linq;
using System.Windows;

namespace WpfFilmek
{
    public partial class MainWindow : Window
    {
        private string filePath = "filmek.txt";
        private bool ujAdatVan = false;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void MenuMegnyitas_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    listBoxAdatok.Items.Clear();
                    foreach (var sor in File.ReadAllLines(filePath))
                        listBoxAdatok.Items.Add(sor);
                }
                else
                {
                    MessageBox.Show("A fájl nem található!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba: {ex.Message}");
            }
        }

        private void BtnHozzaadas_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtUjAdat.Text))
            {
                listBoxAdatok.Items.Add(txtUjAdat.Text.Trim());
                txtUjAdat.Clear();
                ujAdatVan = true;
            }
        }

        private void MenuMentes_Click(object sender, RoutedEventArgs e)
        {
            var valasz = MessageBox.Show("Biztos mented a módosításokat?",
                "Mentés megerősítés", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (valasz == MessageBoxResult.Yes)
            {
                File.WriteAllLines(filePath, listBoxAdatok.Items.Cast<string>());
                ujAdatVan = false;
                MessageBox.Show("Adatok sikeresen mentve.", "Mentés", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void MenuKilepes_Click(object sender, RoutedEventArgs e)
        {
            if (ujAdatVan)
            {
                var valasz = MessageBox.Show("Nem mentett adatok vannak. Biztos kilépsz?",
                    "Kilépés megerősítés", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (valasz == MessageBoxResult.No) return;
            }

            Close();
        }

        private void MenuNevjegy_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Kedvenc filmek\n\n© 2025 Kristóf\nMinden jog fenntartva.",
                "Névjegy", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
