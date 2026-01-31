using System.Configuration;
using System.Diagnostics.Eventing.Reader;
using System.Windows;
using System.Windows.Controls;
using ParkenBL.DTOs;
using ParkenBL.Interfaces;
using ParkenBL.Managers;
using ParkenBL.Model;
using ParkenDL_SQL;

namespace ParkenUI
{
    public partial class ReservatiesZoekenWindow : Window
    {
        IParkenRepository _parkenRepository;
        ParkenManager _parkenManager;

        public ReservatiesZoekenWindow()
        {
            InitializeComponent();
            _parkenRepository = new ParkenRepository(ConfigurationManager.ConnectionStrings["ParkenDB_Connection"].ToString());
            _parkenManager = new ParkenManager(_parkenRepository);

            Parken_ComboBox.ItemsSource = _parkenManager.GeefParken();
        }






        //TabItemKlant1
        private void Check_Klant_Click(object sender, RoutedEventArgs e)
        {
            string klantNaam = KlantNaamTextBox.Text;

            if (string.IsNullOrEmpty(klantNaam))
            {
                MessageBox.Show("Voer een klantnaam in", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                Klant_DataGrid.ItemsSource = null;
                return;
            }
            else if (_parkenManager.HeeftKlant(klantNaam))
            {
                Klant_DataGrid.ItemsSource = _parkenManager.GeefKlantenVolgensNaam(klantNaam);
            }
            else
            {
                MessageBox.Show($"Klant '{klantNaam}' bestaat niet in het systeem", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                Klant_DataGrid.ItemsSource = null;
                Reservaties_DataGrid.ItemsSource = null;
            }
        }
        private void Klant_DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Klant_DataGrid.SelectedItem != null)
            {
                Klant GeselecteerdeKlant = (Klant) Klant_DataGrid.SelectedItem;
                var reservatiesVolgensKlant = _parkenManager.ZoekReservatiesVolgensKlantId(GeselecteerdeKlant.Id);
                if (reservatiesVolgensKlant != null && reservatiesVolgensKlant.Count > 0)
                {
                    Reservaties_DataGrid.ItemsSource = reservatiesVolgensKlant;
                    Reservaties_DataGrid.IsEnabled = true;
                }
                else
                {
                    MessageBox.Show("Geen reservaties gevonden voor deze klant", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    Reservaties_DataGrid.ItemsSource = null;
                    Reservaties_DataGrid.IsEnabled = false;
                }
            }
            else
            {
                Reservaties_DataGrid.ItemsSource = null;
                Reservaties_DataGrid.IsEnabled = false;
            }
        }    
        private void TerugNaarHoofdpagina_TabItemKlant_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }



        //TabItemParkEnPeriode2
        private void ReservatieZoekenVolgensParkEnDatums_Click(object sender, RoutedEventArgs e)
        {
            if (Parken_ComboBox.SelectedItem != null && BeginDatumPicker.SelectedDate.HasValue && EindDatumPicker.SelectedDate.HasValue)
            {
                ParkInfo geselecteerdPark = (ParkInfo) Parken_ComboBox.SelectedItem;
                DateTime geselecteerdStartDatum = BeginDatumPicker.SelectedDate.Value;
                DateTime geselecteerdEindDatum = EindDatumPicker.SelectedDate.Value;

                var reservaties = _parkenManager.ZoekReservatiesVolgensParkEnPeriod(geselecteerdPark.Id, geselecteerdStartDatum, geselecteerdEindDatum);

                if (reservaties != null && reservaties.Count > 0)
                {
                    ReservatiesZoekenVolgensParkEnDatums_DataGrid.ItemsSource = reservaties;
                }
                else if (BeginDatumPicker.SelectedDate > EindDatumPicker.SelectedDate)
                {
                    MessageBox.Show("De begin datum moet voor einddatum liggen", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    ReservatiesZoekenVolgensParkEnDatums_DataGrid.ItemsSource = null;
                }
                else
                {
                    MessageBox.Show("Er zijn geen reservaties gevonden voor deze keuze", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    ReservatiesZoekenVolgensParkEnDatums_DataGrid.ItemsSource = null;
                }
            }
            else
            {
                MessageBox.Show("Gelieve een park en periode in te vullen!", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void TerugNaarHoofdpagina_TabItemParkEnPeriode_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}
