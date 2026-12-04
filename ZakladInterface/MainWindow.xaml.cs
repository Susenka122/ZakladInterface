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
using ZakladInterface.Tridy;

namespace ZakladInterface
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Vytvoření dvou samostatných zařízení

        List<IOvladani> zarizeni;

        public MainWindow()
        {
            InitializeComponent();

            AktualizujStav();

            zarizeni =
                [
                new Lampa(),
                new Ventilator(),
                new Projektor()
                ];

            foreach (var zar in zarizeni)
            {
                cmbZarizeni.Items.Add(zarizeni);
            }

        }

        // Zapnutí vybraného zařízení
        private void BtnZapnout_Click(
            object sender, RoutedEventArgs e)
        {

            int index = cmbZarizeni.SelectedIndex;

            if (index < 0 || index >= zarizeni.Count)
            {
                MessageBox.Show("Vyberte zařízení.");
                return;
            }
    
            IOvladani vybraneZarizeni = zarizeni[index];
            zarizeni[index].Zapni();

            AktualizujStav();
        }

        // Vypnutí vybraného zařízení
        private void BtnVypnout_Click(
            object sender, RoutedEventArgs e)
        {

            int index = cmbZarizeni.SelectedIndex;

            if (index < 0 || index >= zarizeni.Count)
            {
                MessageBox.Show("Vyberte zařízení.");
                return;
            }

            IOvladani vybraneZarizeni = zarizeni[index];
            zarizeni[index].Vypni();

            AktualizujStav();
        }

        // Změna vybraného zařízení
        private void CmbZarizeni_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            // Ochrana při inicializaci okna
            if (txtStav == null)
                return;

            AktualizujStav();
        }

        // Zobrazení aktuálního stavu
        private void AktualizujStav()
        {

            int index = cmbZarizeni.SelectedIndex;

            if (index < 0 || index >= zarizeni.Count)
            {
                txtStav.Text = "Vyberte zařízení.";
                return;
            }

            if(index == 0)
            {
                if (zarizeni[index].JeZapnuto)
                    txtStav.Text = "Lampa je zapnutá.";
                else
                    txtStav.Text = "Lampa je vypnutá.";
            }

            if (index == 1)
            {
                if (zarizeni[index].JeZapnuto)
                    txtStav.Text = "Ventilátor je zapnutý.";
                else
                    txtStav.Text = "Ventilátor je vypnutý.";
            }

            if (index == 2)
            {
                if (zarizeni[index].JeZapnuto)
                    txtStav.Text = "Projektor je zapnutý.";
                else
                    txtStav.Text = "Projektor je vypnutý.";
            }


            string stavLampy;
            string stavVentilatoru;
            string stavProjektoru;


            if (zarizeni[index] is Lampa lampa1)
            {
                stavLampy = lampa1.JeZapnuto ? "Zapnuto" : "Vypnuto";
            }

            if (zarizeni[index] is Ventilator ventilator1)
            {
                stavVentilatoru = ventilator1.JeZapnuto ? "Zapnuto" : "Vypnuto";
            }

            if (zarizeni[index] is Projektor projektor1)
            {
                stavProjektoru = projektor1.JeZapnuto ? "Zapnuto" : "Vypnuto";
            }


            txtPrehled.Text =
                $"Lampa: {stavLampy}\n" +
                $"Ventilátor: {stavVentilatoru}\n" +
                $"Projektor: {stavProjektoru}";
        }
    }
}