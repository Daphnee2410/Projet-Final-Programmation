
using System;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CentreLoisirs.Views
{
    public sealed partial class GestionSeancesPage : Page
    {
        public GestionSeancesPage()
        {
            InitializeComponent();

            Loaded += GestionSeancesPage_Loaded;
        }

        // Méthode qui charge les séances lorsque la page est ouverte
        private async void GestionSeancesPage_Loaded(object sender, RoutedEventArgs e)
        {
            DatabaseSingleton db = DatabaseSingleton.getInstance();

            await db.chargerSeances();

            SeancesListView.ItemsSource = db.ListeSeances;
        }

        // Méthode qui supprime une séance après confirmation
        private async void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Seance seance = bouton.DataContext as Seance;

            ContentDialog confirmation = new ContentDialog
            {
                Title = "Supprimer la séance",
                Content = "Veux-tu vraiment supprimer cette séance ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await confirmation.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                try
                {
                    DatabaseSingleton db = DatabaseSingleton.getInstance();

                    await db.supprimerSeance(seance.IdSeance);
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

        // Méthode qui ouvre la page d'ajout d'une séance
        private void BtnNouvelleSeance_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(AjoutSeancePage));
        }

        // Méthode qui ouvre la page de modification de la séance sélectionnée
        private void BtnModifier_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Seance seance = bouton.DataContext as Seance;

            Frame.Navigate(typeof(ModifierSeancePage), seance);
        }

        // Méthode qui affiche la fiche des participants d'une séance
        private async void BtnParticipants_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Seance seance = bouton.DataContext as Seance;

            try
            {
                DatabaseSingleton db = DatabaseSingleton.getInstance();

                var participants = await db.chargerParticipants(seance.IdSeance);

                StackPanel contenu = new StackPanel
                {
                    Spacing = 12
                };

                contenu.Children.Add(new TextBlock
                {
                    Text = "Nombre de participants : " + participants.Count,
                    FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
                });

                if (participants.Count == 0)
                {
                    contenu.Children.Add(new TextBlock
                    {
                        Text = "Aucun participant inscrit à cette séance."
                    });
                }
                else
                {
                    foreach (Adherent adherent in participants)
                    {
                        Border carte = new Border
                        {
                            Padding = new Thickness(12),
                            CornerRadius = new CornerRadius(8),
                            Background = Microsoft.UI.Xaml.Application.Current.Resources[
        "CardBackgroundFillColorDefaultBrush"]
        as Microsoft.UI.Xaml.Media.Brush
                        };

                        StackPanel informations = new StackPanel
                        {
                            Spacing = 5
                        };

                        informations.Children.Add(new TextBlock
                        {
                            Text = adherent.Prenom + " " + adherent.Nom,
                            FontSize = 17,
                            FontWeight = Microsoft.UI.Text.FontWeights.Bold
                        });

                        informations.Children.Add(new TextBlock
                        {
                            Text = "Identification : " + adherent.NumeroIdentification
                        });

                        informations.Children.Add(new TextBlock
                        {
                            Text = "Adresse : " + adherent.Adresse
                        });

                        informations.Children.Add(new TextBlock
                        {
                            Text = "Âge : " + adherent.Age + " ans"
                        });

                        informations.Children.Add(new TextBlock
                        {
                            Text = "Note : " +
                                (adherent.Note.HasValue
                                    ? adherent.Note.Value + "/5"
                                    : "Aucune note")
                        });

                        carte.Child = informations;

                        contenu.Children.Add(carte);
                    }
                }

                ScrollViewer defilement = new ScrollViewer
                {
                    Content = contenu,
                    MaxHeight = 450,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto
                };

                ContentDialog dialogue = new ContentDialog
                {
                    Title = "Participants - " + seance.NomActivite,
                    Content = defilement,
                    CloseButtonText = "Fermer",
                    XamlRoot = this.XamlRoot
                };

                await dialogue.ShowAsync();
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
