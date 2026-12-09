using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CentreLoisirs.Views
{
    public sealed partial class StatistiquesPage : Page
    {
        public StatistiquesPage()
        {
            InitializeComponent();

            Loaded += StatistiquesPage_Loaded;
        }

        // Méthode qui charge les statistiques lorsque la page est ouverte
        private async void StatistiquesPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                DatabaseSingleton db = DatabaseSingleton.getInstance();

                int adherents = await db.nombreAdherents();
                int activites = await db.nombreActivites();
                int seances = await db.nombreSeances();
                int inscriptions = await db.nombreInscriptions();

                txtNombreAdherents.Text = adherents.ToString();
                txtNombreActivites.Text = activites.ToString();
                txtNombreSeances.Text = seances.ToString();
                txtNombreInscriptions.Text = inscriptions.ToString();

                // Charger l'activité ayant le plus de séances
                txtActivitePlusSeances.Text = await db.activiteAvecPlusDeSeances();

                ListeStatistiquesActivites.ItemsSource = await db.chargerStatistiquesActivites();

                // Charger les prix moyens par participant
                ListePrixMoyenActivites.ItemsSource = await db.chargerPrixMoyenActivites();

                // Charger la moyenne générale des appréciations
                decimal moyenne = await db.chargerMoyenneGenerale();

                txtMoyenneGenerale.Text = moyenne.ToString("F1") + " / 5";

                // Charger la moyenne des participants par mois
                ListeMoyenneParticipantsMois.ItemsSource = await db.chargerMoyenneParticipantsParMois();

            }
            catch (Exception ex)
            {
                ContentDialog erreur = new ContentDialog
                {
                    Title = "Erreur",
                    Content = ex.Message,
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await erreur.ShowAsync();
            }
        }
    }
}