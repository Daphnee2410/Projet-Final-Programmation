
using System;
using CentreLoisirs.Models;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using CentreLoisirs.Views;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using Windows.Storage;
using CentreLoisirs;

namespace CentreLoisirs.Views
{
    public sealed partial class AdherentsPage : Page
    {
        DatabaseSingleton bd;
        string numeroAdherentAModifier = "";

        public AdherentsPage()
        {
            InitializeComponent();

            bd = DatabaseSingleton.getInstance();

            listeAdherents.ItemsSource = bd.ListeAdherents;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await bd.chargerAdherents();
        }

        private async void btnActualiser_Click(object sender, RoutedEventArgs e)
        {
            await bd.chargerAdherents();
        }

        private async void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            string nom = txtNom.Text;
            string prenom = txtPrenom.Text;
            string adresse = txtAdresse.Text;

            txtErreur.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(nom))
            {
                txtErreur.Text = "Veuillez entrer le nom de l'adhérent.";
                txtErreur.Visibility = Visibility.Visible;
                return;
            }

            if (string.IsNullOrWhiteSpace(prenom))
            {
                txtErreur.Text = "Veuillez entrer le prénom de l'adhérent.";
                txtErreur.Visibility = Visibility.Visible;
                return;
            }

            if (string.IsNullOrWhiteSpace(adresse))
            {
                txtErreur.Text = "Veuillez entrer l'adresse de l'adhérent.";
                txtErreur.Visibility = Visibility.Visible;
                return;
            }

            if (!dateNaissance.Date.HasValue)
            {
                txtErreur.Text = "Veuillez sélectionner une date de naissance.";
                txtErreur.Visibility = Visibility.Visible;
                return;
            }

            DateTime date = dateNaissance.Date.Value.Date;

            if (date > DateTime.Today)
            {
                txtErreur.Text = "La date de naissance ne peut pas être dans le futur.";
                txtErreur.Visibility = Visibility.Visible;
                return;
            }

            if (date > DateTime.Today.AddYears(-18))
            {
                txtErreur.Text = "Il faut avoir 18 ans.";
                txtErreur.Visibility = Visibility.Visible;
                return;
            }

            if (numeroAdherentAModifier == "")
            {
                await bd.ajouterAdherent(nom, prenom, adresse, date);
            }
            else
            {
                await bd.modifierAdherent(numeroAdherentAModifier, nom, prenom, adresse, date);
            }

            numeroAdherentAModifier = "";

            txtNom.Text = "";
            txtPrenom.Text = "";
            txtAdresse.Text = "";
            dateNaissance.Date = null;

            btnAjouter.Content = "Ajouter";

            await bd.chargerAdherents();
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;

            Adherent adherent = (Adherent)bouton.DataContext;

            numeroAdherentAModifier = adherent.NumeroIdentification;

            txtNom.Text = adherent.Nom;
            txtPrenom.Text = adherent.Prenom;
            txtAdresse.Text = adherent.Adresse;

            dateNaissance.Date = adherent.DateNaissance;

            btnAjouter.Content = "Enregistrer modification";
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;

            Adherent adherent = (Adherent)bouton.DataContext;

            await bd.supprimerAdherent(adherent.NumeroIdentification);
        }

        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;
            Adherent adherent = (Adherent)bouton.DataContext;

            Frame.Navigate(typeof(DetailsAdherent), adherent);
        }

        private async void btnExporterCSV_Click(object sender, RoutedEventArgs e)
        {
            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "Adherents";
            picker.FileTypeChoices.Add("CSV", new List<string>() { ".csv" });

            StorageFile fichier = await picker.PickSaveFileAsync();

            if (fichier != null)
            {
                List<string> lignes = new List<string>();

                lignes.Add("NumeroIdentification;Nom;Prenom;Adresse;DateNaissance;Age");

                foreach (Adherent adherent in bd.ListeAdherents)
                {
                    lignes.Add(adherent.ToString());
                }

                await FileIO.WriteLinesAsync(fichier, lignes);
            }
        }

    }
}
