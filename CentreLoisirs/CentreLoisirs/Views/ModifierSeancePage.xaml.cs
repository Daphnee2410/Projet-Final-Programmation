
using System;
using System.Linq;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CentreLoisirs.Views
{
    public sealed partial class ModifierSeancePage : Page
    {
        private Seance seanceAModifier;

        public ModifierSeancePage()
        {
            InitializeComponent();
        }

        // Méthode qui reçoit la séance sélectionnée et charge les activités
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            seanceAModifier = e.Parameter as Seance;

            if (seanceAModifier == null)
            {
                return;
            }

            DatabaseSingleton db = DatabaseSingleton.getInstance();

            await db.chargerActivites();

            cmbActivite.ItemsSource = db.ListeActivites;

            // Charge les informations de la séance
            txtIdSeance.Text = seanceAModifier.IdSeance.ToString();

            cmbActivite.SelectedItem = db.ListeActivites.FirstOrDefault(
                a => a.Nom == seanceAModifier.NomActivite);

            dateSeance.Date = new DateTimeOffset(seanceAModifier.DateHeureDebut);

            heureDebut.Time = seanceAModifier.DateHeureDebut.TimeOfDay;
            heureFin.Time = seanceAModifier.DateHeureFin.TimeOfDay;

            nbPlaces.Value = seanceAModifier.PlacesMax;
            nbParticipants.Value = seanceAModifier.NombreParticipants;
        }

        // Méthode qui enregistre les modifications de la séance
        private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            if (seanceAModifier == null)
            {
                return;
            }

            if (cmbActivite.SelectedItem == null)
            {
                await AfficherErreur("Veuillez sélectionner une activité.");
                return;
            }

            if (double.IsNaN(nbPlaces.Value) ||
                nbPlaces.Value < seanceAModifier.NombreParticipants)
            {
                await AfficherErreur(
                    "La capacité maximale ne peut pas être inférieure au nombre de participants inscrits.");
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

                await db.modifierSeance(
                    seanceAModifier.IdSeance,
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

        // Méthode qui annule la modification
        private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
        }

        // Méthode qui restaure les informations originales
        private void BtnReinitialiser_Click(object sender, RoutedEventArgs e)
        {
            if (seanceAModifier == null)
            {
                return;
            }

            DatabaseSingleton db = DatabaseSingleton.getInstance();

            cmbActivite.SelectedItem = db.ListeActivites.FirstOrDefault(
                a => a.Nom == seanceAModifier.NomActivite);

            dateSeance.Date = new DateTimeOffset(seanceAModifier.DateHeureDebut);

            heureDebut.Time = seanceAModifier.DateHeureDebut.TimeOfDay;
            heureFin.Time = seanceAModifier.DateHeureFin.TimeOfDay;

            nbPlaces.Value = seanceAModifier.PlacesMax;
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
