using System.IO;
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
using WpfAppPenztargep.Models;

namespace WpfAppPenztargep
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Penztargep penztar;

        public MainWindow()
        {
            InitializeComponent();

            Random rnd = new Random();
            penztar = new Penztargep("$" + rnd.Next(0, (int)(Math.Pow(2, 24))) + rnd.Next(0, (int)(Math.Pow(2, 24))) + rnd.Next(0, (int)(Math.Pow(2, 24))));

            penztar.Rogzit(3425, EFizetesiMod.Bankkartya);
            penztar.Rogzit(430, EFizetesiMod.Keszpenz);
            penztar.Rogzit(45630, EFizetesiMod.Keszpenz);
        }

        private void Button_Rogzit_Click(object sender, RoutedEventArgs e)
        {
            int osszeg;
            if (!int.TryParse(txtOsszeg.Text, out osszeg))
            {
                MessageBox.Show("Szabalytalan szamformatum!");
                return;
            }
            EFizetesiMod hogyfizetett = rdoBankkartya.IsChecked == true ? EFizetesiMod.Bankkartya : EFizetesiMod.Keszpenz;
            penztar.Rogzit(osszeg, hogyfizetett);
            labOsszforgalom.Content = penztar.NapiForgalom;
            labTetelszam.Content = penztar.TetelekSzama;
            labOsszesKeszpenz.Content = penztar.NapiKeszpenzesForgalom;
            labOsszeBankkartya.Content = penztar.NapiBankartyasForgalom;
            labUtolsoTetel.Content = penztar.Tetelek.Last().Idopont;
        }
        private void Button_Export_Click(object sender, RoutedEventArgs e)
        {
            dgRacs.Items.Refresh();
            dgRacs.ItemsSource = penztar.Tetelek;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            for(int i = 0; i < 100; i++)
            {
                EFizetesiMod hogyfizetett = rnd.Next(0,2) ==1 ? EFizetesiMod.Bankkartya : EFizetesiMod.Keszpenz;
                penztar.Rogzit(rnd.Next(0, 1000), hogyfizetett);


            }
            
        }
    }
}