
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


        // Méthode qui ouvre la page des participants de la séance sélectionnée
        private void BtnParticipants_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Seance seance = bouton.DataContext as Seance;

            if (seance != null)
            {
                Frame.Navigate(typeof(ParticipantsSeancePage), seance);
            }
        }



        // Méthode qui ouvre les détails de la séance sélectionnée
        private void BtnDetails_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Seance seance = bouton.DataContext as Seance;

            if (seance != null)
            {
                Frame.Navigate(typeof(DetailsSeancePage), seance);
            }
        }

    }
}
