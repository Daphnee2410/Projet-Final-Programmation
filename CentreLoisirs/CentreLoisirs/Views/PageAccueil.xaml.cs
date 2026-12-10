
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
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

        // Méthode qui affiche les séances de l'activité sélectionnée et permet de s'inscrire
        private async void BtnConsulterSeances_Click(
            object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;

            Activite activite = bouton?.DataContext as Activite;

            if (activite == null)
                return;

            // Vérifie que l'utilisateur est connecté comme adhérent
            if (MainPage.AdherentConnecte == null)
            {
                ContentDialog messageConnexion = new ContentDialog
                {
                    Title = "Connexion requise",
                    Content = "Vous devez être connecté comme adhérent pour vous inscrire à une séance.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await messageConnexion.ShowAsync();
                return;
            }

            try
            {
                // Charge les séances de la base de données
                await bd.chargerSeances();

                List<Seance> seances = bd.ListeSeances
                    .Where(s => s.NomActivite == activite.Nom)
                    .ToList();

                if (seances.Count == 0)
                {
                    ContentDialog aucuneSeance = new ContentDialog
                    {
                        Title = "Aucune séance",
                        Content = "Aucune séance n'est disponible pour cette activité.",
                        CloseButtonText = "OK",
                        XamlRoot = this.XamlRoot
                    };

                    await aucuneSeance.ShowAsync();
                    return;
                }

                // Crée la liste des séances à afficher
                ComboBox choixSeance = new ComboBox
                {
                    Width = 350,
                    PlaceholderText = "Choisissez une séance",
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };

                foreach (Seance seance in seances)
                {
                    string description =
                        "Séance #" + seance.IdSeance +
                        " | " + seance.DateHeureDebut.ToString("yyyy-MM-dd HH:mm") +
                        " | Places disponibles : " + seance.PlacesDisponibles;

                    choixSeance.Items.Add(description);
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

                // Affiche la fenêtre de choix et d'inscription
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

                // Récupère la séance sélectionnée
                Seance seanceChoisie = seances[choixSeance.SelectedIndex];

                // Vérifie si la séance possède encore des places
                if (seanceChoisie.PlacesDisponibles <= 0)
                {
                    ContentDialog complet = new ContentDialog
                    {
                        Title = "Séance complète",
                        Content = "Il ne reste plus de places disponibles pour cette séance.",
                        CloseButtonText = "OK",
                        XamlRoot = this.XamlRoot
                    };

                    await complet.ShowAsync();
                    return;
                }

                // Inscrit l'adhérent dans la séance choisie
                await bd.inscrireAdherent(
                    seanceChoisie.IdSeance,
                    MainPage.AdherentConnecte.NumeroIdentification
                );

                // Actualise les séances et les statistiques
                await bd.chargerSeances();

                txtNombreSeances.Text =
                    (await bd.nombreSeances()).ToString();

                ContentDialog confirmation = new ContentDialog
                {
                    Title = "Inscription réussie",
                    Content = "Vous êtes maintenant inscrit à la séance du " +
                              seanceChoisie.DateHeureDebut.ToString("yyyy-MM-dd HH:mm") +
                              " pour l'activité " + activite.Nom + ".",
                    CloseButtonText = "Super !",
                    XamlRoot = this.XamlRoot
                };

                await confirmation.ShowAsync();
            }
            catch (Exception ex)
            {
                ContentDialog erreur = new ContentDialog
                {
                    Title = "Inscription impossible",
                    Content = ex.Message,
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await erreur.ShowAsync();
            }
        }
    }
}
