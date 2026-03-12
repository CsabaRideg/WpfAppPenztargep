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
            if (int.TryParse(txtOsszeg.Text, out osszeg))
            {

            }
        }
        private void Button_Export_Click(object sender, RoutedEventArgs e)
        {
            kiiro.Items.Clear();
            kiiro.Items.Add("Exportálás...");
            foreach (var item in penztar.GetCSVLine())
            {
                kiiro.Items.Add(item);
            }
        }
    }
}