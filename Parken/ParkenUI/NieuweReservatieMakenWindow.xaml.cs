using System.Collections.ObjectModel;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;
using ParkenBL.DTOs;
using ParkenBL.Interfaces;
using ParkenBL.Managers;
using ParkenBL.Model;
using ParkenDL_SQL;

namespace ParkenUI
{
    public partial class NieuweReservatieMakenWindow : Window
    {
        IParkenRepository _parkenRepository;
        ParkenManager _parkenManager;

        ObservableCollection<Faciliteit> AlleFaciliteiten;
        ObservableCollection<Faciliteit> GeselecteerdeFaciliteiten;

        public NieuweReservatieMakenWindow()
        {
            _parkenRepository = new ParkenRepository(ConfigurationManager.ConnectionStrings["ParkenDB_Connection"].ToString());
            _parkenManager = new ParkenManager(_parkenRepository);

            InitializeComponent();
           

            AlleFaciliteiten = new ObservableCollection<Faciliteit>(_parkenManager.GeefAlleFaciliteiten());
            AlleFaciliteiten_ListBox.ItemsSource = AlleFaciliteiten;

            GeselecteerdeFaciliteiten = new ObservableCollection<Faciliteit>();
            GeselecteerdeFaciliteiten_ListBox.ItemsSource = GeselecteerdeFaciliteiten;
        }





        //Gemeenschappelijk
        private void Check_Klant_Click(object sender, RoutedEventArgs e)
        {
            string klantName = KlantName_TextBox.Text;

            if (string.IsNullOrEmpty(klantName))
            {
                MessageBox.Show("Voer de naam van klant in", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                Klant_DataGrid.ItemsSource = null;
                return;
            }
            else if (_parkenManager.HeeftKlant(klantName))
            {
                Klant_DataGrid.ItemsSource = _parkenManager.GeefKlantenVolgensNaam(klantName);
            }
            else
            {
                MessageBox.Show($"Klant '{klantName}' bestaat niet in het systeem", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                Klant_DataGrid.ItemsSource = null;
                Locaties_ComboBox.IsEnabled = false;
            }
        }
        private void KlantenDataGrid_Gemeenschappelijk_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Klant_DataGrid.SelectedItem != null)
            {
                Locaties_ComboBox.IsEnabled = true;
                AlleFaciliteiten_ListBox.IsEnabled = true;
                GeselecteerdeFaciliteiten_ListBox.IsEnabled = true;
                FacilietitenBewegButtons.IsEnabled = true;

                Locaties_ComboBox.ItemsSource = _parkenManager.GeefParken().Select(p => p.Locatie).ToList();
            }
            else
            {
                Locaties_ComboBox.SelectedItem = null;                        
                Locaties_ComboBox.IsEnabled = false;


                VerwijderAlleFaciliteitenButton_Click(null, null);
                AlleFaciliteiten_ListBox.IsEnabled = false;
                GeselecteerdeFaciliteiten_ListBox.IsEnabled = false;
                FacilietitenBewegButtons.IsEnabled = false;
  
            }
        }






        //TabItemv1
        private void Eerste_Locatie_ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Locaties_ComboBox.SelectedItem != null)
            {
                Eerste_park_ComboBox.IsEnabled = true;
                Eerste_park_ComboBox.ItemsSource = _parkenManager.GeefParken()
                    .Where(p => p.Locatie == Locaties_ComboBox.SelectedItem.ToString())
                    .Select(p => p.Naam).ToList();
            }
            else
            {
                Eerste_park_ComboBox.SelectedItem = null;
                Eerste_park_ComboBox.IsEnabled = false; 
            }
        }
        private void Eerste_Park_ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Eerste_park_ComboBox.SelectedItem != null)
            {
                Eerste_AantalPersonen_ComboBox.IsEnabled = true;

                int parkId = _parkenManager.GeefParken()
                    .Where(p => p.Locatie == Locaties_ComboBox.SelectedItem.ToString()
                    && p.Naam == Eerste_park_ComboBox.SelectedItem.ToString())
                    .Select(p => p.Id)
                    .FirstOrDefault();

                Eerste_AantalPersonen_ComboBox.ItemsSource = _parkenManager.GeefDeMaxVanCapaciteitenVolgensParkId(parkId);
            }
            else
            {
                Eerste_BeginDatumPicker.SelectedDate = null;
                Eerste_EindDatumPicker.SelectedDate = null;
                Eerste_AantalPersonen_ComboBox.SelectedItem = null;
                Eerste_AantalPersonen_ComboBox.IsEnabled = false;
                Eerste_Huizen_ListBox.ItemsSource = null;
            }
        }
        private void Eerste_HuizenBekijken_Click(object sender, RoutedEventArgs e)
        {
            if (Eerste_park_ComboBox.SelectedItem == null || Eerste_BeginDatumPicker.SelectedDate == null || Eerste_EindDatumPicker.SelectedDate == null
                || Eerste_AantalPersonen_ComboBox.SelectedItem == null || Klant_DataGrid.SelectedItem == null)
            {
                MessageBox.Show("Je moet alle verplichte velden invullen", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            else
            {
                if (Eerste_BeginDatumPicker.SelectedDate > Eerste_EindDatumPicker.SelectedDate)
                {
                    MessageBox.Show("De begindatum moet voor de eindedatum liggen", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    Eerste_Huizen_ListBox.ItemsSource = null;
                    return;
                }
                else if (Eerste_BeginDatumPicker.SelectedDate < DateTime.Today || Eerste_EindDatumPicker.SelectedDate < DateTime.Today)
                {
                    MessageBox.Show("Je kunt niet reserveren voor de datum van vandaag", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    Eerste_Huizen_ListBox.ItemsSource = null;
                    return;
                }
                else
                {
                    int parkId = _parkenManager.GeefParken()
                        .Where(p => p.Locatie == Locaties_ComboBox.SelectedItem.ToString()
                        && p.Naam == Eerste_park_ComboBox.SelectedItem.ToString())
                        .Select(p => p.Id)
                        .FirstOrDefault();

                    int aantalPersonen = (int)Eerste_AantalPersonen_ComboBox.SelectedItem;
                    DateTime startDatum = Eerste_BeginDatumPicker.SelectedDate.Value;
                    DateTime eindDatum = Eerste_EindDatumPicker.SelectedDate.Value;

                    Eerste_Huizen_ListBox.ItemsSource = _parkenManager.GeefAlleBeschikbareHuizen(parkId, aantalPersonen, startDatum, eindDatum);

                    if (Eerste_Huizen_ListBox.ItemsSource == null || (Eerste_Huizen_ListBox.ItemsSource as List<HuisInfo>).Count == 0)
                    {
                        MessageBox.Show("Er is geen huis zoals je vereisten voldoet", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }
        private void Eerste_VoegReservatieToeAanDB_Click(object sender, RoutedEventArgs e)
        {
            if (Klant_DataGrid.SelectedItem == null || Eerste_park_ComboBox.SelectedItem == null || Eerste_BeginDatumPicker.SelectedDate == null
                || Eerste_EindDatumPicker.SelectedDate == null || Eerste_AantalPersonen_ComboBox.SelectedItem == null)
            {
                MessageBox.Show("Je moet alle verplichte velden invullen", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            else
            {
                if (Eerste_Huizen_ListBox.SelectedItem != null)
                {
                    Klant GeselecteerdeKlant = (Klant)Klant_DataGrid.SelectedItem;
                    HuisInfo GeselecteerdeHuis = (HuisInfo)Eerste_Huizen_ListBox.SelectedItem;

                    _parkenManager.VoegNieuweReservatieToe(GeselecteerdeKlant.Id, (DateTime)Eerste_BeginDatumPicker.SelectedDate, (DateTime)Eerste_EindDatumPicker.SelectedDate, GeselecteerdeHuis.Id);

                    MessageBox.Show($"Boeking succesvol", "Info", MessageBoxButton.OK, MessageBoxImage.Information);

                    var nieuweReservatieWindow = new NieuweReservatieMakenWindow();
                    nieuweReservatieWindow.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("Je moet eerst een huis selecteren", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }
        }
        private void Eerste_TerugNaarHoofdpagina_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }









        //TabItem 2
        private void VoegFaciliteitToeButton_Click(object sender, RoutedEventArgs e)
        {
            List<Faciliteit> faciliteiten = new();
            foreach (Faciliteit f in AlleFaciliteiten_ListBox.SelectedItems)
            {
                faciliteiten.Add(f);
            }

            foreach (Faciliteit f in faciliteiten)
            {
                GeselecteerdeFaciliteiten.Add(f);
                AlleFaciliteiten.Remove(f);
            }

            GeselecteerdeFaciliteiten_ListBox_SelectionChanged(null, null);
        }
        private void VoegAlleFaciliteitenToeButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (Faciliteit f in AlleFaciliteiten.ToList())
            {
                GeselecteerdeFaciliteiten.Add(f);
                AlleFaciliteiten.Remove(f);
            }

            GeselecteerdeFaciliteiten_ListBox_SelectionChanged(null, null);
        }
        private void VerwijderFaciliteitButton_Click(object sender, RoutedEventArgs e)
        {
            List<Faciliteit> faciliteiten = new();

            foreach (Faciliteit f in GeselecteerdeFaciliteiten_ListBox.SelectedItems)
            {
                faciliteiten.Add(f);
            }

            foreach (Faciliteit f in faciliteiten)
            {
                GeselecteerdeFaciliteiten.Remove(f);
                AlleFaciliteiten.Add(f);
            }

            GeselecteerdeFaciliteiten_ListBox_SelectionChanged(null, null);
        }
        private void VerwijderAlleFaciliteitenButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (Faciliteit f in GeselecteerdeFaciliteiten.ToList())
            {
                AlleFaciliteiten.Add(f);
            }

            GeselecteerdeFaciliteiten.Clear();

            GeselecteerdeFaciliteiten_ListBox_SelectionChanged(null, null);
        }
        private void GeselecteerdeFaciliteiten_ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (GeselecteerdeFaciliteiten != null && GeselecteerdeFaciliteiten.Count > 0)
            {
                Tweede_ParkComboBox.IsEnabled = true;
                var faciliteiten = GeselecteerdeFaciliteiten.ToList();
                Tweede_ParkComboBox.ItemsSource = _parkenManager.GeefParkenVolgensFaciliteiten(faciliteiten);
            }
            else
            {
                Tweede_ParkComboBox.IsEnabled = false;
                Tweede_ParkComboBox.ItemsSource = null;
            }
        }
        private void Tweede_Park_ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Tweede_ParkComboBox.SelectedItem != null)
            {
                Tweede_AantalPersonen_ComboBox.IsEnabled = true;
                ParkInfo GeselecteerdePark = (ParkInfo)Tweede_ParkComboBox.SelectedItem;
                Tweede_AantalPersonen_ComboBox.ItemsSource = _parkenManager.GeefDeMaxVanCapaciteitenVolgensParkId(GeselecteerdePark.Id);
            }
            else
            {
                Tweede_AantalPersonen_ComboBox.SelectedItem = null;
                Tweede_AantalPersonen_ComboBox.IsEnabled = false;
                Tweede_Huizen_ListBox.ItemsSource = null;
                Tweede_BeginDatumPicker.SelectedDate = null;
                Tweede_EindDatumPicker.SelectedDate = null;

            }
        }
        private void Tweede_HuizenBekijken_Click(object sender, RoutedEventArgs e)
        {
            if (Tweede_ParkComboBox.SelectedItem == null || Tweede_BeginDatumPicker.SelectedDate == null || Tweede_EindDatumPicker.SelectedDate == null
                || Tweede_AantalPersonen_ComboBox.SelectedItem == null || Klant_DataGrid.SelectedItem == null)
            {
                MessageBox.Show("Je moet alle verplichte velden invullen", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            else
            {
                if (Tweede_BeginDatumPicker.SelectedDate > Tweede_EindDatumPicker.SelectedDate)
                {
                    MessageBox.Show("De begindatum moet voor de eindedatum liggen", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    Tweede_Huizen_ListBox.ItemsSource = null;
                    return;
                }
                else if (Tweede_BeginDatumPicker.SelectedDate < DateTime.Today || Tweede_EindDatumPicker.SelectedDate < DateTime.Today)
                {
                    MessageBox.Show("Je kunt niet reserveren voor de datum van vandaag", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    Tweede_Huizen_ListBox.ItemsSource = null;
                    return;
                }
                else
                {
                    int GeselecteerdeParkId = (Tweede_ParkComboBox.SelectedItem as ParkInfo).Id;
                    int GeselecteerdeAantalPersonen = (int)Tweede_AantalPersonen_ComboBox.SelectedItem;
                    DateTime GeselecteerdeStartDatum = Tweede_BeginDatumPicker.SelectedDate.Value;
                    DateTime GeselecteerdeEindDatum = Tweede_EindDatumPicker.SelectedDate.Value;

                    Tweede_Huizen_ListBox.ItemsSource = _parkenManager.GeefAlleBeschikbareHuizen(GeselecteerdeParkId, GeselecteerdeAantalPersonen, GeselecteerdeStartDatum, GeselecteerdeEindDatum);

                    if (Tweede_Huizen_ListBox.ItemsSource == null || (Tweede_Huizen_ListBox.ItemsSource as List<HuisInfo>).Count == 0)
                    {
                        MessageBox.Show("Er is geen huis dat volgens je vereisten voldoet", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }
        private void Tweede_VoegReservatieToeAanDB_Click(object sender, RoutedEventArgs e)
        {
            if (Klant_DataGrid.SelectedItem == null || Tweede_ParkComboBox.SelectedItem == null || Tweede_BeginDatumPicker.SelectedDate == null
                || Tweede_EindDatumPicker.SelectedDate == null || Tweede_AantalPersonen_ComboBox.SelectedItem == null)
            {
                MessageBox.Show("Je moet alle verplichte velden invullen", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            else
            {
                if (Tweede_Huizen_ListBox.SelectedItem != null)
                {
                    Klant GeselecteerdeKlant = (Klant)Klant_DataGrid.SelectedItem;
                    HuisInfo GeselecteerdeHuis = (HuisInfo)Tweede_Huizen_ListBox.SelectedItem;
                    _parkenManager.VoegNieuweReservatieToe(GeselecteerdeKlant.Id, (DateTime)Tweede_BeginDatumPicker.SelectedDate, (DateTime)Tweede_EindDatumPicker.SelectedDate, GeselecteerdeHuis.Id);
                    MessageBox.Show($"Boeking succesvol", "Info", MessageBoxButton.OK, MessageBoxImage.Information);

                    var nieuweReservatieWindow = new NieuweReservatieMakenWindow();
                    nieuweReservatieWindow.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("Je moet eerst een huis kiezen", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
            }
        }
        private void Tweede_TerugNaarHoofdpagina_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}
