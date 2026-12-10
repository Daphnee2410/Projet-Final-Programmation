
using CentreLoisirs;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CentreLoisirs.Views
{
    public sealed partial class ConnexionAdherentPage : Page
    {
        public ConnexionAdherentPage()
        {
            InitializeComponent();

        }

        // Méthode qui vérifie les informations de connexion de l'adhérent
        private async void BtnConnexion_Click(object sender, RoutedEventArgs e)
        {
            string numero = txtNumero.Text.Trim();
            string motDePasse = txtMotDePasse.Password;

            txtErreur.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(numero) ||
                string.IsNullOrWhiteSpace(motDePasse))
            {
                txtErreur.Text = "Veuillez remplir tous les champs.";
                txtErreur.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                var adherent = await DatabaseSingleton.getInstance()
                    .authentifierAdherent(numero, motDePasse);

                if (adherent != null)
                {
                    // Enregistre l'adhérent connecté
                    MainPage.AdherentConnecte = adherent;

                    // Actualise les menus selon la connexion
                    MainPage.ActualiserNavigation();

                    // Affiche la page d'accueil
                    Frame.Navigate(typeof(PageAccueil));
                }
                else
                {
                    txtErreur.Text =
                        "Numéro d'identification ou mot de passe invalide.";

                    txtErreur.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                txtErreur.Text = "Une erreur est survenue : " + ex.Message;
                txtErreur.Visibility = Visibility.Visible;
            }
        }

        // Méthode qui retourne à la page de choix de connexion
        private void BtnRetour_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageConnexion));
        }
    }
}
