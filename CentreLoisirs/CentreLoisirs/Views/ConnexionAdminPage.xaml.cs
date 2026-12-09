using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ConnexionAdminPage : Page
    {
        public ConnexionAdminPage()
        {
            InitializeComponent();
        }

        private async void BtnConnexion_Click(object sender, RoutedEventArgs e)
        {
            string nomUtilisateur = txtNomUtilisateur.Text.Trim();
            string motDePasse = txtMotPasse.Password;

            if (string.IsNullOrWhiteSpace(nomUtilisateur) || string.IsNullOrWhiteSpace(motDePasse))
            {
                txtErreur.Text = "Veuillez remplir tous les champs";
                return;
            }

            try
            {
                var administrateur = await DatabaseSingleton.getInstance().authentifierAdmin(nomUtilisateur, motDePasse);

                if (administrateur != null)
                {
                    Frame.Navigate(typeof(MainPage));
                }
                else
                {
                    txtErreur.Text = "Nom d'utilisateur ou mot de passe invalide";
                    return;
                }
            }
            catch (Exception )
            {
                txtErreur.Text = "Une erreur est survenue";
                return;
            }
        }
    }
}
