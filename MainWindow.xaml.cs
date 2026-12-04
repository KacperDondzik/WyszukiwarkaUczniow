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
using System.Collections.Generic;


namespace WyszukiwarkaUczniow
{
    public partial class MainWindow : Window
    {
        private readonly Klasa klasa;

        public MainWindow()
        {
            InitializeComponent();
            klasa = new Klasa(@"C:\Users\kdondzik\Desktop\probnyinf04\konsolowa\KonsolaUczniowie\uczniowie.txt");
            OdswiezListe(string.Empty);
        }

        private void TxtSzukaj_TextChanged(object sender, TextChangedEventArgs e)
        {
            OdswiezListe(txtSzukaj.Text);
        }

        private void OdswiezListe(string fraza)
        {
            List<Uczen> przefiltrowani = klasa.WyszukajPoNazwisku(fraza);
            dgUczniowie.ItemsSource = przefiltrowani;
            txtIloscRekordow.Text = przefiltrowani.Count.ToString();
        }
    }
}