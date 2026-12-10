
using CentreLoisirs.Views;
using CentreLoisirs.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CentreLoisirs
{
    public sealed partial class MainPage : Page
    {
        // Administrateur actuellement connecté
        internal static Administrateur? AdministrateurConnecte { get; set; }

        // Adhérent actuellement connecté
        internal static Adherent? AdherentConnecte { get; set; }

        // Instance principale de l'application
        private static MainPage? Instance { get; set; }



        public MainPage()
        {
            InitializeComponent();

            Instance = this;

            // Méthode qui affiche la page de choix de connexion au démarrage
            ContentFrame.Navigate(typeof(PageConnexion));

            // Méthode qui actualise les menus selon l'utilisateur connecté
            ActualiserNavigation();
        }

        // Méthode qui affiche ou cache les menus administratifs
        internal static void ActualiserNavigation()
        {
            if (Instance == null)
                return;

            bool estAdmin = AdministrateurConnecte != null;
            bool utilisateurConnecte = estAdmin || AdherentConnecte != null;

            // Affiche les menus administratifs uniquement pour un administrateur
            Instance.ItemAdherents.Visibility = estAdmin ? Visibility.Visible : Visibility.Collapsed;
            Instance.ItemActivites.Visibility = estAdmin ? Visibility.Visible : Visibility.Collapsed;
            Instance.ItemCategories.Visibility = estAdmin ? Visibility.Visible : Visibility.Collapsed;
            Instance.ItemSeances.Visibility = estAdmin ? Visibility.Visible : Visibility.Collapsed;
            Instance.ItemStatistiques.Visibility = estAdmin ? Visibility.Visible : Visibility.Collapsed;
            Instance.ItemExportation.Visibility = estAdmin ? Visibility.Visible : Visibility.Collapsed;
            Instance.ItemAjoutAdmin.Visibility = estAdmin ? Visibility.Visible : Visibility.Collapsed;
            Instance.ItemAjoutAdherent.Visibility = estAdmin ? Visibility.Visible : Visibility.Collapsed;
            // Le même bouton sert à se connecter et à se déconnecter
            Instance.ItemConnexion.Content = utilisateurConnecte ? "Déconnexion" : "Connexion";
            Instance.ItemConnexion.Tag = utilisateurConnecte ? "Deconnexion" : "Connexion";
        }

        // Méthode qui permet de naviguer entre les différentes pages
        private async void NavView_SelectionChanged(
            NavigationView sender,
            NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is not NavigationViewItem item)
                return;

            string choix = item.Tag?.ToString() ?? "";

            // Permet à tout le monde d'accéder à l'accueil
            if (choix == "Accueil")
            {
                ContentFrame.Navigate(typeof(PageAccueil));
                return;
            }

            // Permet d'accéder à la page de connexion seulement si personne n'est connecté
            if (choix == "Connexion")
            {
                if (AdministrateurConnecte == null && AdherentConnecte == null)
                {
                    ContentFrame.Navigate(typeof(PageConnexion));
                }

                return;
            }

            // Gère la déconnexion de l'administrateur ou de l'adhérent
            if (choix == "Deconnexion")
            {
                ContentDialog confirmation = new ContentDialog
                {
                    Title = "Déconnexion",
                    Content = "Voulez-vous vraiment vous déconnecter ?",
                    PrimaryButtonText = "Oui, me déconnecter",
                    CloseButtonText = "Annuler",
                    DefaultButton = ContentDialogButton.Close,
                    XamlRoot = this.XamlRoot
                };

                ContentDialogResult resultat = await confirmation.ShowAsync();

                if (resultat == ContentDialogResult.Primary)
                {
                    // Ferme les sessions de l'administrateur et de l'adhérent
                    AdministrateurConnecte = null;
                    AdherentConnecte = null;

                    // Actualise les menus
                    ActualiserNavigation();

                    // Retourne à la page de choix de connexion
                    ContentFrame.Navigate(typeof(PageConnexion));

                    NavView.SelectedItem = null;
                }

                return;
            }

            // Vérifie que seul un administrateur peut accéder aux sections administratives
            if (AdministrateurConnecte == null)
            {
                ContentFrame.Navigate(typeof(PageAccueil));
                return;
            }

            // Navigation vers les pages administratives
            switch (choix)
            {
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

                case "AjoutAdmin":
                    ContentFrame.Navigate(typeof(AjoutAdminPage));
                    break;

                case "AjoutAdherent":
                    ContentFrame.Navigate(typeof(PageAjoutAdherent));
                    break;
            }
        }
    }
}
