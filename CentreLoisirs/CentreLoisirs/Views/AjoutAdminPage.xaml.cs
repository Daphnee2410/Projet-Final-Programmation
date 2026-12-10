
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace CentreLoisirs.Views
{
    public sealed partial class AjoutAdminPage : Page
    {
        DatabaseSingleton bd;

        public AjoutAdminPage()
        {
            InitializeComponent();
            bd = DatabaseSingleton.getInstance();
        }

        // Méthode qui crée un nouvel administrateur
        private async void BtnCreer_Click(object sender, RoutedEventArgs e)
        {
            string nomUtilisateur = txtNomUtilisateur.Text.Trim();
            string motDePasse = txtMotDePasse.Password;
            string confirmation = txtConfirmation.Password;

            if (nomUtilisateur == "" || motDePasse == "" || confirmation == "")
            {
                await AfficherMessage("Veuillez remplir tous les champs.");
                return;
            }

            if (motDePasse != confirmation)
            {
                await AfficherMessage("Les mots de passe ne correspondent pas.");
                return;
            }

            if (motDePasse.Length < 6)
            {
                await AfficherMessage("Le mot de passe doit contenir au moins 6 caractères.");
                return;
            }

            try
            {
                bool ajoute = await bd.ajouterAdministrateur(
                    nomUtilisateur,
                    motDePasse);

                if (!ajoute)
                {
                    await AfficherMessage("Ce nom d'utilisateur existe déjà.");
                    return;
                }

                await AfficherMessage("L'administrateur a été créé avec succès.");

                Frame.GoBack();
            }
            catch (Exception ex)
            {
                await AfficherMessage("Erreur lors de la création : " + ex.Message);
            }
        }

        // Méthode qui réinitialise le formulaire
        private void BtnReinitialiser_Click(object sender, RoutedEventArgs e)
        {
            txtNomUtilisateur.Text = "";
            txtMotDePasse.Password = "";
            txtConfirmation.Password = "";
            txtMessage.Visibility = Visibility.Collapsed;
        }

        // Méthode qui retourne à la page précédente
        private void BtnAnnuler_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
        }

        // Méthode qui affiche un message à l'utilisateur
        private async System.Threading.Tasks.Task AfficherMessage(string message)
        {
            ContentDialog dialogue = new ContentDialog
            {
                Title = "Centre de Loisirs",
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            await dialogue.ShowAsync();
        }
    }
}
