
using System.Linq;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CentreLoisirs.Views
{
    public sealed partial class DetailsActivitePage : Page
    {
        private Activite activite;

        public DetailsActivitePage()
        {
            InitializeComponent();
        }

        // Méthode qui reçoit l'activité sélectionnée et affiche ses séances
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            activite = e.Parameter as Activite;

            if (activite == null)
                return;

            DatabaseSingleton db = DatabaseSingleton.getInstance();

            await db.chargerSeances();

            // Affiche les informations de l'activité
            txtNomActivite.Text = activite.Nom;
            txtCategorie.Text = activite.NomType;
            txtNote.Text = activite.NoteMoyenneFormatee + " / 5";
            txtCout.Text = activite.PrixVenteFormate + " $";

            // Charge seulement les séances de cette activité
            listeSeances.ItemsSource = db.ListeSeances
                .Where(s => s.NomActivite == activite.Nom)
                .ToList();
        }

        // Méthode qui retourne à la page précédente
        private void BtnRetour_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }
    }
}
