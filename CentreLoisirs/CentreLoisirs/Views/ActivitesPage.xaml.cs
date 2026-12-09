using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using CentreLoisirs;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ActivitesPage : Page
    {
        DatabaseSingleton bd;
        int idActiviteAModifier = 0;
        public ActivitesPage()
        {
            this.InitializeComponent();

            bd = DatabaseSingleton.getInstance();

            listeActivites.ItemsSource = bd.ListeActivites;

            cmbCategorie.ItemsSource = bd.ListeCategories;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await bd.chargerCategories();
            await bd.chargerActivites();
        }


        private async void AjouterActivite_Click(object sender, RoutedEventArgs e)
        {
            string nom = txtNomActivite.Text.Trim();
            string imageUrl = txtImageUrl.Text.Trim();

            decimal coutOrganisation;
            decimal prixVente;

            if (string.IsNullOrWhiteSpace(nom))
            {
                txtErreur.Text = "Veuillez entrer un nom.";
                return;
            }

            if (!decimal.TryParse(txtCoutOrganisation.Text, out coutOrganisation))
            {
                txtErreur.Text = "Veuillez entrer un coût d'organisation valide.";
                return;
            }

            if (!decimal.TryParse(txtPrixVente.Text, out prixVente))
            {
                txtErreur.Text = "Veuillez entrer un prix de vente valide.";
                return;
            }

            if (cmbCategorie.SelectedItem == null)
            {
                txtErreur.Text = "Veuillez sélectionner une catégorie.";
                return;
            }

            Categorie categorie = (Categorie)cmbCategorie.SelectedItem;

            if (idActiviteAModifier == 0)
            {
                await bd.ajouterActivite(nom, imageUrl, coutOrganisation, prixVente, categorie.IdCategorie);
            }
            else
            {
                await bd.modifierActivite(idActiviteAModifier, nom, imageUrl, coutOrganisation, prixVente, categorie.IdCategorie);

                idActiviteAModifier = 0;
                btnAjouter.Content = "Ajouter";
            }

            txtNomActivite.Text = "";
            txtImageUrl.Text = "";
            txtCoutOrganisation.Text = "";
            txtPrixVente.Text = "";
            cmbCategorie.SelectedItem = null;
            txtErreur.Text = "";
        }

        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;
            Activite activite = (Activite)bouton.DataContext;

            txtNomActivite.Text = activite.Nom;
            txtImageUrl.Text = activite.ImageUrl;
            txtCoutOrganisation.Text = activite.CoutOrganisation.ToString();
            txtPrixVente.Text = activite.PrixVente.ToString();

            foreach (Categorie categorie in bd.ListeCategories)
            {
                if (categorie.IdCategorie == activite.IdCategorie)
                {
                    cmbCategorie.SelectedItem = categorie;
                }
            }

            idActiviteAModifier = activite.IdActivite;

            btnAjouter.Content = "Enregistrer";
            txtErreur.Text = "";
        }


        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;
            Activite activite = (Activite)bouton.DataContext;

            await bd.supprimerActivite(activite.IdActivite);
        }

        private async void btnExporterCSV_Click(object sender, RoutedEventArgs e)
        {
            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(GestionFenetre.FenetrePrincipale);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "Activites";
            picker.FileTypeChoices.Add("CSV", new List<string>() { ".csv" });

            StorageFile fichier = await picker.PickSaveFileAsync();

            if (fichier != null)
            {
                List<string> lignes = new List<string>();

                lignes.Add("IdActivite;Nom;ImageUrl;CoutOrganisation;PrixVente;IdCategorie;NomCategorie;NoteMoyenne");

                foreach (Activite activite in bd.ListeActivites)
                {
                    lignes.Add(activite.ToString());
                }

                await FileIO.WriteLinesAsync(fichier, lignes);
            }
        }

    }
}
