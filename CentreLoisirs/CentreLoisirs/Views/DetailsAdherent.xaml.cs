using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using CentreLoisirs.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using CentreLoisirs.Models;
using System.Collections.Generic;
using CentreLoisirs.Singletons;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class DetailsAdherent : Page
    {
        DatabaseSingleton bd;
        Adherent adherent;
        public DetailsAdherent()
        {
            InitializeComponent();
            bd = DatabaseSingleton.getInstance();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Adherent)
            {
                adherent = (Adherent)e.Parameter;

                txtNom.Text = adherent.Prenom + " " + adherent.Nom;
                txtNumero.Text = "Numéro d'identification : " + adherent.NumeroIdentification;
                txtAdresse.Text = "Adresse : " + adherent.Adresse;
                txtDateNaissance.Text = "Date de naissance : " + adherent.DateNaissance.ToString("dd/MM/yyyy");
                txtAge.Text = "Âge : " + adherent.Age + " ans";

                List<string> activites = new List<string>();

                await bd.chargerActivitesAdherent(adherent.NumeroIdentification, activites);

                listeActivites.ItemsSource = activites;
            }
        }

        private void btnRetour_Click(object sender, RoutedEventArgs e)
        {
            Frame.GoBack();
        }
    }
}
