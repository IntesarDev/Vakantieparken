using System.Windows;

namespace ParkenUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NieuweReservatieMaken_Click(object sender, RoutedEventArgs e)
        {
            var nieuweReservatieWindow = new NieuweReservatieMakenWindow();
            nieuweReservatieWindow.Show();
            this.Close();
        }

        private void ReservatiesZoeken_Click(object sender, RoutedEventArgs e)
        {
            var reservatiesZoekenWindow = new ReservatiesZoekenWindow();
            reservatiesZoekenWindow.Show();
            this.Close();
        }

        private void HuizenInOnderhoudZetten_Click(object sender, RoutedEventArgs e)
        {
            var huisInOnderhoudWindow = new HuizenInOnderhoudZettenWindow();
            huisInOnderhoudWindow.Show();
            this.Close();
        }

        private void GeaffecteerdeReservatiesWeergeven_Click(object sender, RoutedEventArgs e)
        {
            var geaffecteerdeKlantenWindow = new GeaffecteerdeReservatiesWindow();
            geaffecteerdeKlantenWindow.Show();
            this.Close();
        }
    }
}