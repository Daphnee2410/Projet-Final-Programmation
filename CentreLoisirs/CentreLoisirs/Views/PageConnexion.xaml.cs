
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CentreLoisirs.Views
{
    public sealed partial class PageConnexion : Page
    {
        public PageConnexion()
        {
            InitializeComponent();
        }

        // Méthode qui ouvre la page de connexion d'un adhérent
        private void BtnConnexionAdherent_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(ConnexionAdherentPage));
        }

        // Méthode qui ouvre la page de création d'un compte adhérent
        private void BtnCreerCompte_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageAjoutAdherent));
        }

        // Méthode qui ouvre la page de connexion d'un administrateur
        private void BtnConnexionAdmin_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(ConnexionAdminPage));
        }
    }
}

