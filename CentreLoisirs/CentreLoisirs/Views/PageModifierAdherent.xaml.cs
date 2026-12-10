
using System;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CentreLoisirs.Views
{
    public sealed partial class PageModifierAdherent : Page
    {
        private Adherent adherentSelectionne;
        private DatabaseSingleton bd;

        public PageModifierAdherent()
        {
            InitializeComponent();

            bd = DatabaseSingleton.getInstance();
        }

        // Méthode qui récupère l'adhérent sélectionné et remplit le formulaire
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            adherentSelectionne = e.Parameter as Adherent;

            if (adherentSelectionne == null)
                return;

            AfficherInformations();
        }

        // Méthode qui affiche les informations de l'adhérent
        private void AfficherInformations()
        {
            txtNumero.Text = adherentSelectionne.NumeroIdentification;
            txtPrenom.Text = adherentSelectionne.Prenom;
            txtNom.Text = adherentSelectionne.Nom;
            txtAdresse.Text = adherentSelectionne.Adresse;
            dateNaissance.Date =
                new DateTimeOffset(adherentSelectionne.DateNaissance);
        }

        // Méthode qui enregistre les modifications
        private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            string prenom = txtPrenom.Text.Trim();
            string nom = txtNom.Text.Trim();
            string adresse = txtAdresse.Text.Trim();
            DateTime naissance = dateNaissance.Date.DateTime;

            txtErreur.Text = "";

            if (adherentSelectionne == null)
                return;

            if (string.IsNullOrWhiteSpace(prenom))
            {
                txtErreur.Text = "Veuillez entrer le prénom.";
                return;
            }

            if (string.IsNullOrWhiteSpace(nom))
            {
                txtErreur.Text = "Veuillez entrer le nom.";
                return;
            }

            if (string.IsNullOrWhiteSpace(adresse))
            {
                txtErreur.Text = "Veuillez entrer l'adresse.";
                return;
            }

            if (naissance.Date >= DateTime.Today)
            {
                txtErreur.Text = "Veuillez entrer une date de naissance valide.";
                return;
            }

            try
            {
                await bd.modifierAdherent(
                    adherentSelectionne.NumeroIdentification,
                    nom,
                    prenom,
                    adresse,
                    naissance
                );

                ContentDialog confirmation = new ContentDialog
                {
                    Title = "Modification réussie",
                    Content = "Les informations de l'adhérent ont été modifiées.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };

                await confirmation.ShowAsync();

                if (Frame.CanGoBack)
                    Frame.GoBack();
            }
            catch (Exception ex)
            {
                txtErreur.Text = "Erreur : " + ex.Message;
            }
        }

        // Méthode qui supprime l'adhérent après confirmation
        private async void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (adherentSelectionne == null)
                return;

            ContentDialog confirmation = new ContentDialog
            {
                Title = "Supprimer l'adhérent",
                Content = "Veux-tu vraiment supprimer cet adhérent ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await confirmation.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                try
                {
                    await bd.supprimerAdherent(
                        adherentSelectionne.NumeroIdentification
                    );

                    if (Frame.CanGoBack)
                        Frame.GoBack();
                }
                catch (Exception ex)
                {
                    txtErreur.Text = "Impossible de supprimer : " + ex.Message;
                }
            }
        }

        // Méthode qui réinitialise les champs avec les informations originales
        private void BtnReinitialiser_Click(object sender, RoutedEventArgs e)
        {
            if (adherentSelectionne == null)
                return;

            AfficherInformations();
            txtErreur.Text = "";
        }

        // Méthode qui retourne à la page précédente
        private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
        }
    }
}
