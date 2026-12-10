
using System;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CentreLoisirs.Views
{
    public sealed partial class PageAjoutAdherent : Page
    {
        private DatabaseSingleton bd;

        public PageAjoutAdherent()
        {
            InitializeComponent();

            bd = DatabaseSingleton.getInstance();
        }

        // Méthode qui ajoute un nouvel adhérent
        private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            string prenom = txtPrenom.Text.Trim();
            string nom = txtNom.Text.Trim();
            string adresse = txtAdresse.Text.Trim();
            DateTime naissance = dateNaissance.Date.DateTime;

            txtErreur.Text = "";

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
                await bd.ajouterAdherent(
                    nom,
                    prenom,
                    adresse,
                    naissance
                );

                ContentDialog confirmation = new ContentDialog
                {
                    Title = "Adhérent ajouté",
                    Content = "Le nouvel adhérent a été ajouté avec succès.",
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

        // Méthode qui réinitialise le formulaire
        private void BtnReinitialiser_Click(object sender, RoutedEventArgs e)
        {
            txtPrenom.Text = "";
            txtNom.Text = "";
            txtAdresse.Text = "";
            dateNaissance.Date = DateTimeOffset.Now;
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
