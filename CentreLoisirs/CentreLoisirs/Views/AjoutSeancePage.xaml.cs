
using System;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CentreLoisirs.Views
{
    public sealed partial class AjoutSeancePage : Page
    {
        public AjoutSeancePage()
        {
            InitializeComponent();

            Loaded += AjoutSeancePage_Loaded;
        }

        // Méthode qui charge les activités dans la liste
        private async void AjoutSeancePage_Loaded(object sender, RoutedEventArgs e)
        {
            DatabaseSingleton db = DatabaseSingleton.getInstance();

            await db.chargerActivites();

            cmbActivite.ItemsSource = db.ListeActivites;
        }

        // Méthode qui crée une nouvelle séance
        private async void BtnCreer_Click(object sender, RoutedEventArgs e)
        {
            if (cmbActivite.SelectedItem == null)
            {
                await AfficherErreur("Veuillez sélectionner une activité.");
                return;
            }

            if (nbPlaces.Value < 1 || double.IsNaN(nbPlaces.Value))
            {
                await AfficherErreur("Le nombre de places doit être supérieur à zéro.");
                return;
            }

            Activite activite = cmbActivite.SelectedItem as Activite;

            DateTime debut = dateSeance.Date.Date.Add(heureDebut.Time);
            DateTime fin = dateSeance.Date.Date.Add(heureFin.Time);

            if (fin <= debut)
            {
                await AfficherErreur("L'heure de fin doit être après l'heure de début.");
                return;
            }

            try
            {
                DatabaseSingleton db = DatabaseSingleton.getInstance();

                await db.ajouterSeance(
                    activite.Nom,
                    debut,
                    fin,
                    (int)nbPlaces.Value);

                Frame.GoBack();
            }
            catch (Exception ex)
            {
                await AfficherErreur(ex.Message);
            }
        }

        // Méthode qui annule la création
        private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        // Méthode qui réinitialise le formulaire
        private void BtnReinitialiser_Click(object sender, RoutedEventArgs e)
        {
            cmbActivite.SelectedIndex = -1;
            dateSeance.Date = DateTimeOffset.Now;
            heureDebut.Time = TimeSpan.FromHours(9);
            heureFin.Time = TimeSpan.FromHours(10);
            nbPlaces.Value = 20;
        }

        // Méthode qui affiche un message d'erreur
        private async System.Threading.Tasks.Task AfficherErreur(string message)
        {
            ContentDialog erreur = new ContentDialog
            {
                Title = "Attention",
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            await erreur.ShowAsync();
        }
    }
}
