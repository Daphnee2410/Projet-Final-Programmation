
using CentreLoisirs;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CentreLoisirs.Views
{
    public sealed partial class ConnexionAdminPage : Page
    {
        public ConnexionAdminPage()
        {
            InitializeComponent();
        }

        // Méthode qui vérifie les informations de connexion administrateur
        private async void BtnConnexion_Click(object sender, RoutedEventArgs e)
        {
            string nomUtilisateur = txtNomUtilisateur.Text.Trim();
            string motDePasse = txtMotPasse.Password;

            txtErreur.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(nomUtilisateur) ||
                string.IsNullOrWhiteSpace(motDePasse))
            {
                txtErreur.Text = "Veuillez remplir tous les champs.";
                txtErreur.Visibility = Visibility.Visible;
                return;
            }

            // Vérifie qu'aucun adhérent n'est déjà connecté
            if (MainPage.AdherentConnecte != null)
            {
                txtErreur.Text = "Veuillez déconnecter l'adhérent avant de vous connecter comme administrateur.";
                txtErreur.Visibility = Visibility.Visible;
                return;
            }

            try
            {
                var administrateur = await DatabaseSingleton.getInstance()
                    .authentifierAdmin(nomUtilisateur, motDePasse);

                if (administrateur != null)
                {
                    // Enregistre l'administrateur connecté
                    MainPage.AdministrateurConnecte = administrateur;

                    // Actualise les menus après la connexion
                    MainPage.ActualiserNavigation();

                    // Affiche la page d'accueil
                    Frame.Navigate(typeof(PageAccueil));
                }
                else
                {
                    txtErreur.Text = "Nom d'utilisateur ou mot de passe invalide.";
                    txtErreur.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                txtErreur.Text = "Une erreur est survenue : " + ex.Message;
                txtErreur.Visibility = Visibility.Visible;
            }
        }
    }
}
