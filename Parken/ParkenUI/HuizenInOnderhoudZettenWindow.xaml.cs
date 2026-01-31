using System.Configuration;
using System.Windows;
using ParkenBL.DTOs;
using ParkenBL.Interfaces;
using ParkenBL.Managers;
using ParkenBL.Model;
using ParkenDL_SQL;

namespace ParkenUI
{
    public partial class HuizenInOnderhoudZettenWindow : Window
    {
        private IParkenRepository _parkenRepository;
        private ParkenManager _parkenManager;

        public HuizenInOnderhoudZettenWindow()
        {
            InitializeComponent();
            _parkenRepository = new ParkenRepository(ConfigurationManager.ConnectionStrings["ParkenDB_Connection"].ToString());
            _parkenManager = new ParkenManager(_parkenRepository);

            Park_ComboBox.ItemsSource = _parkenManager.GeefParken();
        }




        private void Parken_ComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (Park_ComboBox.SelectedItem != null)
            {
                ParkInfo geselecteerdPark = (ParkInfo) Park_ComboBox.SelectedItem;
                var huizenList = _parkenManager.GeefActieveHuizenVolgensParkId(geselecteerdPark.Id);

                if (huizenList != null || huizenList.Count > 0)
                {
                    Huizen_ComboBox.ItemsSource = huizenList;
                    Huizen_ComboBox.IsEnabled = true;
                  
                    Reservaties_DataGrid.ItemsSource = null;
                    Reservaties_DataGrid.IsEnabled = false;
                }
                else
                {
                    MessageBox.Show("Er zijn nu geen actieve huizen bij dit park", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    Reservaties_DataGrid.ItemsSource = null;
                }
            }
            else
            {
                Huizen_ComboBox.SelectedItem = null;
                Huizen_ComboBox.IsEnabled = false;
            }
        }

        private void Huizen_ComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (Huizen_ComboBox.SelectedItem != null)
            {
                HuisInfo geselecteerdHuis = (HuisInfo)Huizen_ComboBox.SelectedItem;

                var reservatiesList = _parkenManager.GeefReservatiesVolgensHuisID(geselecteerdHuis.Id);

                if (reservatiesList != null || reservatiesList.Count > 0)
                {
                    Reservaties_DataGrid.ItemsSource = reservatiesList;
                    Reservaties_DataGrid.IsEnabled = true;
                }
                else
                {
                    MessageBox.Show("Er is  geen reservatie gekoppeld aan dit huis", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                    Reservaties_DataGrid.ItemsSource = null;
                }                
            }
            else
            {
                Reservaties_DataGrid.ItemsSource = null;
                Reservaties_DataGrid.IsEnabled = false;
            }
        }

        private void ZetHuisInOnderhoud_Click(object sender, RoutedEventArgs e)
        {
            HuisInfo geselecteerdHuis = (HuisInfo)Huizen_ComboBox.SelectedItem;

            if (geselecteerdHuis == null || Park_ComboBox.SelectedItem == null)
            {
                MessageBox.Show("Gelieve een park en een huis in te vullen", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            else
            {
                List<Reservatie> reservatiesList = (List<Reservatie>) Reservaties_DataGrid.ItemsSource;
                _parkenManager.MaakReservatiesGeaffecteerdEnHuisNietActief(((HuisInfo)Huizen_ComboBox.SelectedItem).Id, reservatiesList);

                MessageBox.Show($"Huis '{geselecteerdHuis.Straat} {geselecteerdHuis.HuisNr}' succesvol in onderhoud geplaatst", "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
                var huisInOnderhoudWindow = new HuizenInOnderhoudZettenWindow();
                huisInOnderhoudWindow.Show();
                Close();
            }
        }
        private void TerugNaarHoofdpagina_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}
