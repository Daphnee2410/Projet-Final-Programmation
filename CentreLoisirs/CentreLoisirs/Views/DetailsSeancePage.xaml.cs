
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;

namespace CentreLoisirs.Views
{
    public sealed partial class DetailsSeancePage : Page
    {
        private Seance seanceSelectionnee;

        public DetailsSeancePage()
        {
            InitializeComponent();
        }

        // Méthode qui reçoit la séance sélectionnée et charge ses informations
        protected override async void OnNavigatedTo(
            Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is not Seance seance)
                return;

            seanceSelectionnee = seance;

            txtNomActivite.Text = seance.NomActivite;
            txtNumeroSeance.Text = "Séance #" + seance.IdSeance;

            txtDate.Text = seance.DateHeureDebut.ToString("dd MMMM yyyy");
            txtHeureDebut.Text = seance.DateHeureDebut.ToString("HH:mm");
            txtHeureFin.Text = seance.DateHeureFin.ToString("HH:mm");

            txtDuree.Text = (seance.DateHeureFin - seance.DateHeureDebut)
                .TotalMinutes.ToString("0") + " minutes";

            txtPlacesMax.Text = seance.PlacesMax.ToString();

            DatabaseSingleton db = DatabaseSingleton.getInstance();

            try
            {
                List<Adherent> participants =
                    await db.chargerParticipants(seance.IdSeance);

                int nombreParticipants = participants.Count;
                int placesDisponibles = Math.Max(
                    0,
                    seance.PlacesMax - nombreParticipants);

                txtNombreParticipants.Text = nombreParticipants.ToString();
                txtPlacesDisponibles.Text = placesDisponibles.ToString();

                double tauxOccupation = seance.PlacesMax > 0
                    ? (double)nombreParticipants / seance.PlacesMax * 100
                    : 0;

                txtTauxOccupation.Text = tauxOccupation.ToString("F0") + "%";

                txtStatut.Text = placesDisponibles > 0
                    ? "Places disponibles"
                    : "Séance complète";

                ListeParticipants.ItemsSource = participants;

                txtAucunParticipant.Visibility = nombreParticipants == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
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

        // Méthode qui retourne à la page précédente
        private void BtnRetour_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
        }

        // Méthode qui ouvre la page de modification de la séance
        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            if (seanceSelectionnee != null)
            {
                Frame.Navigate(
                    typeof(ModifierSeancePage),
                    seanceSelectionnee);
            }
        }
    }
}
