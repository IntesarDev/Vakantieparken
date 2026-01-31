using System.Configuration;
using System.Windows;
using ParkenBL.Interfaces;
using ParkenBL.Managers;
using ParkenDL_SQL;

namespace ParkenUI
{
    public partial class GeaffecteerdeReservatiesWindow : Window
    {
        private IParkenRepository _parkenRepository;
        private ParkenManager _parkenManager;
        public GeaffecteerdeReservatiesWindow()
        {
            InitializeComponent();
            _parkenRepository = new ParkenRepository(ConfigurationManager.ConnectionStrings["ParkenDB_Connection"].ToString());
            _parkenManager = new ParkenManager(_parkenRepository);
            ReservatiesDataGrid.ItemsSource = _parkenManager.GeefGeaffecteerdeReservaties();
        }

        private void TerugNaarHoofdpagina_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
    }
}
