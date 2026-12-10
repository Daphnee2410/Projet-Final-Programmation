
using System;
using System.Collections.ObjectModel;
using System.Linq;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CentreLoisirs.Views
{
    public sealed partial class PageAccueil : Page
    {
        private DatabaseSingleton bd;

        private ObservableCollection<Activite> activitesAffichees =
            new ObservableCollection<Activite>();

        public PageAccueil()
        {
            InitializeComponent();

            bd = DatabaseSingleton.getInstance();

            listeActivites.ItemsSource = activitesAffichees;
        }

        // Méthode qui charge les données de la page d'accueil
        private async void PageAccueil_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                await bd.chargerActivites();

                activitesAffichees.Clear();

                foreach (Activite activite in bd.ListeActivites)
                {
                    activitesAffichees.Add(activite);
                }

                txtNombreAdherents.Text =
                    (await bd.nombreAdherents()).ToString();

                txtNombreActivites.Text =
                    (await bd.nombreActivites()).ToString();

                txtNombreSeances.Text =
                    (await bd.nombreSeances()).ToString();

                txtAucuneActivite.Visibility =
                    activitesAffichees.Count == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            catch (Exception ex)
            {
                ContentDialog dialogue = new ContentDialog
                {
                    Title = "Erreur",
                    Content = ex.Message,
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await dialogue.ShowAsync();
            }
        }

        // Méthode qui recherche les activités selon le texte entré
        private void TxtRecherche_TextChanged(
            AutoSuggestBox sender,
            AutoSuggestBoxTextChangedEventArgs args)
        {
            string recherche = sender.Text.Trim().ToLower();

            activitesAffichees.Clear();

            foreach (Activite activite in bd.ListeActivites)
            {
                if (activite.Nom.ToLower().Contains(recherche) ||
                    activite.NomType.ToLower().Contains(recherche))
                {
                    activitesAffichees.Add(activite);
                }
            }

            txtAucuneActivite.Visibility =
                activitesAffichees.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // Méthode qui affiche les séances de l'activité sélectionnée
        private async void BtnConsulterSeances_Click(
            object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;

            Activite activite = bouton.DataContext as Activite;

            if (activite == null)
                return;

            try
            {
                await bd.chargerSeances();

                var seances = bd.ListeSeances
                    .Where(s => s.NomActivite == activite.Nom)
                    .ToList();

                string contenu = "";

                foreach (Seance seance in seances)
                {
                    contenu += "Séance #" + seance.IdSeance + "\n";
                    contenu += "Début : " +
                        seance.DateHeureDebut.ToString("yyyy-MM-dd HH:mm") + "\n";
                    contenu += "Fin : " +
                        seance.DateHeureFin.ToString("yyyy-MM-dd HH:mm") + "\n";
                    contenu += "Places disponibles : " +
                        seance.PlacesDisponibles + "\n\n";
                }

                if (string.IsNullOrWhiteSpace(contenu))
                    contenu = "Aucune séance disponible pour cette activité.";

                ContentDialog dialogue = new ContentDialog
                {
                    Title = "Séances - " + activite.Nom,
                    Content = contenu,
                    CloseButtonText = "Fermer",
                    XamlRoot = this.XamlRoot
                };

                await dialogue.ShowAsync();
            }
            catch (Exception ex)
            {
                ContentDialog dialogue = new ContentDialog
                {
                    Title = "Erreur",
                    Content = ex.Message,
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await dialogue.ShowAsync();
            }
        }
    }
}
