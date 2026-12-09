
using CentreLoisirs.Views;
using CentreLoisirs.Models;
using Microsoft.UI.Xaml.Controls;

namespace CentreLoisirs
{
    public sealed partial class MainPage : Page
    {
        // Administrateur actuellement connecté
        internal static Administrateur? AdministrateurConnecte { get; set; }

        public MainPage()
        {
            InitializeComponent();

            // Méthode qui affiche la page d'accueil au démarrage
            ContentFrame.Navigate(typeof(PageAccueil));
        }

        // Méthode qui permet de naviguer entre les différentes pages
        private void NavView_SelectionChanged(
            NavigationView sender,
            NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is NavigationViewItem item)
            {
                string choix = item.Tag.ToString();

                // Vérifie si l'utilisateur est connecté
                if (AdministrateurConnecte == null &&
                    choix != "Accueil" &&
                    choix != "ConnexionAdmin")
                {
                    ContentFrame.Navigate(typeof(ConnexionAdminPage));
                    return;
                }

                switch (choix)
                {
                    case "Accueil":
                        ContentFrame.Navigate(typeof(PageAccueil));
                        break;

                    case "Adherents":
                        ContentFrame.Navigate(typeof(AdherentsPage));
                        break;

                    case "Activites":
                        ContentFrame.Navigate(typeof(ActivitesPage));
                        break;

                    case "Categories":
                        ContentFrame.Navigate(typeof(CategoriesPage));
                        break;

                    case "Seances":
                        ContentFrame.Navigate(typeof(GestionSeancesPage));
                        break;

                    case "Statistiques":
                        ContentFrame.Navigate(typeof(StatistiquesPage));
                        break;

                    case "Exportation":
                        ContentFrame.Navigate(typeof(ExportCSVPage));
                        break;

                    case "ConnexionAdmin":
                        ContentFrame.Navigate(typeof(ConnexionAdminPage));
                        break;

                    case "Deconnexion":
                        // Méthode qui ferme la session administrateur
                        AdministrateurConnecte = null;
                        ContentFrame.Navigate(typeof(ConnexionAdminPage));
                        break;
                }
            }
        }
    }
}
