
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CentreLoisirs;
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

                actualiserListeActivites();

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
                await afficherMessage("Erreur", ex.Message);
            }
        }

        // Méthode qui actualise les activités affichées selon la recherche
        private void actualiserListeActivites()
        {
            string recherche = txtRecherche.Text.Trim().ToLower();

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

        // Méthode qui recherche les activités selon le texte entré
        private void TxtRecherche_TextChanged(
            AutoSuggestBox sender,
            AutoSuggestBoxTextChangedEventArgs args)
        {
            actualiserListeActivites();
        }

        // Méthode qui affiche les séances de l'activité sélectionnée et permet de s'inscrire
        private async void BtnConsulterSeances_Click(
            object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Activite activite = bouton?.DataContext as Activite;

            if (activite == null)
                return;

            if (MainPage.AdherentConnecte == null)
            {
                await afficherMessage(
                    "Connexion requise",
                    "Vous devez être connecté comme adhérent pour vous inscrire à une séance.");

                return;
            }

            try
            {
                await bd.chargerSeances();

                List<Seance> seances = bd.ListeSeances
                    .Where(s => s.NomActivite == activite.Nom)
                    .ToList();

                if (seances.Count == 0)
                {
                    await afficherMessage(
                        "Aucune séance",
                        "Aucune séance n'est disponible pour cette activité.");

                    return;
                }

                ComboBox choixSeance = new ComboBox
                {
                    Width = 350,
                    PlaceholderText = "Choisissez une séance",
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };

                foreach (Seance seance in seances)
                {
                    choixSeance.Items.Add(
                        "Séance #" + seance.IdSeance +
                        " | " + seance.DateHeureDebut.ToString("yyyy-MM-dd HH:mm") +
                        " | Places disponibles : " + seance.PlacesDisponibles);
                }

                choixSeance.SelectedIndex = 0;

                StackPanel contenu = new StackPanel
                {
                    Spacing = 12
                };

                contenu.Children.Add(new TextBlock
                {
                    Text = "Activité : " + activite.Nom,
                    FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
                });

                contenu.Children.Add(new TextBlock
                {
                    Text = "Sélectionnez la séance à laquelle vous souhaitez participer."
                });

                contenu.Children.Add(choixSeance);

                ContentDialog dialogue = new ContentDialog
                {
                    Title = "Choisir une séance",
                    Content = contenu,
                    PrimaryButtonText = "M'inscrire",
                    CloseButtonText = "Annuler",
                    DefaultButton = ContentDialogButton.Primary,
                    XamlRoot = this.XamlRoot
                };

                ContentDialogResult resultat = await dialogue.ShowAsync();

                if (resultat != ContentDialogResult.Primary)
                    return;

                if (choixSeance.SelectedIndex < 0)
                    return;

                Seance seanceChoisie = seances[choixSeance.SelectedIndex];

                if (seanceChoisie.PlacesDisponibles <= 0)
                {
                    await afficherMessage(
                        "Séance complète",
                        "Il ne reste plus de places disponibles pour cette séance.");

                    return;
                }

                await bd.inscrireAdherent(
                    seanceChoisie.IdSeance,
                    MainPage.AdherentConnecte.NumeroIdentification);

                await bd.chargerSeances();

                await afficherMessage(
                    "Inscription réussie",
                    "Vous êtes maintenant inscrit à la séance du " +
                    seanceChoisie.DateHeureDebut.ToString("yyyy-MM-dd HH:mm") +
                    " pour l'activité " + activite.Nom + ".");
            }
            catch (Exception ex)
            {
                await afficherMessage("Inscription impossible", ex.Message);
            }
        }

        // Méthode qui permet à un adhérent d'évaluer une activité
        private async void BtnEvaluerActivite_Click(
            object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Activite activite = bouton?.DataContext as Activite;

            if (activite == null)
                return;

            if (MainPage.AdherentConnecte == null)
            {
                await afficherMessage(
                    "Connexion requise",
                    "Vous devez être connecté comme adhérent pour évaluer une activité.");

                return;
            }

            try
            {
                ComboBox choixNote = new ComboBox
                {
                    Width = 250,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    PlaceholderText = "Choisissez une note"
                };

                choixNote.Items.Add("1 étoile");
                choixNote.Items.Add("2 étoiles");
                choixNote.Items.Add("3 étoiles");
                choixNote.Items.Add("4 étoiles");
                choixNote.Items.Add("5 étoiles");

                choixNote.SelectedIndex = 4;

                StackPanel contenu = new StackPanel
                {
                    Spacing = 12
                };

                contenu.Children.Add(new TextBlock
                {
                    Text = "Activité : " + activite.Nom,
                    FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
                });

                contenu.Children.Add(new TextBlock
                {
                    Text = "Quelle note souhaitez-vous attribuer à cette activité ?"
                });

                contenu.Children.Add(choixNote);

                ContentDialog dialogue = new ContentDialog
                {
                    Title = "Évaluer l'activité",
                    Content = contenu,
                    PrimaryButtonText = "Enregistrer ma note",
                    CloseButtonText = "Annuler",
                    DefaultButton = ContentDialogButton.Primary,
                    XamlRoot = this.XamlRoot
                };

                ContentDialogResult resultat = await dialogue.ShowAsync();

                if (resultat != ContentDialogResult.Primary)
                    return;

                int note = choixNote.SelectedIndex + 1;

                await bd.noterActivite(
                    MainPage.AdherentConnecte.NumeroIdentification,
                    activite.Nom,
                    note);

                // Recharge les activités pour actualiser les moyennes
                await bd.chargerActivites();

                actualiserListeActivites();

                await afficherMessage(
                    "Évaluation enregistrée",
                    "Merci ! Votre note de " + note +
                    "/5 a été enregistrée pour " + activite.Nom + ".");
            }
            catch (Exception ex)
            {
                await afficherMessage("Évaluation impossible", ex.Message);
            }
        }

        // Méthode qui affiche un message dans une fenêtre
        private async System.Threading.Tasks.Task afficherMessage(
            string titre, string message)
        {
            ContentDialog dialogue = new ContentDialog
            {
                Title = titre,
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            await dialogue.ShowAsync();
        }
    }
}
