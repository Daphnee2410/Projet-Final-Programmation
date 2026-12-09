using CentreLoisirs.Views;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs
{
    /// <summary>
    /// The main content page displayed inside the application window.
    /// Add your UI logic, event handlers, and data binding here.
    /// </summary>
    public sealed partial class MainPage : Page
    {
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
                switch (item.Tag.ToString())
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
                }
            }
        }
    }
}
