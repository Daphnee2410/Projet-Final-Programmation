
using System;
using System.Collections.Generic;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage;

namespace CentreLoisirs.Views
{
    public sealed partial class ActivitesPage : Page
    {
        DatabaseSingleton bd;
        string nomActiviteAModifier = "";

        public ActivitesPage()
        {
            InitializeComponent();

            bd = DatabaseSingleton.getInstance();

            listeActivites.ItemsSource = bd.ListeActivites;
            cmbType.ItemsSource = bd.ListeTypesActivites;
        }

        // Méthode qui charge les types et les activités
        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await bd.chargerTypesActivites();
            await bd.chargerActivites();
        }

        // Méthode qui ajoute ou modifie une activité
        private async void AjouterActivite_Click(object sender, RoutedEventArgs e)
        {
            string nom = txtNomActivite.Text.Trim();

            decimal coutOrganisation;
            decimal prixVente;

            txtErreur.Text = "";

            if (string.IsNullOrWhiteSpace(nom))
            {
                txtErreur.Text = "Veuillez entrer un nom.";
                return;
            }

            if (!decimal.TryParse(txtCoutOrganisation.Text, out coutOrganisation))
            {
                txtErreur.Text = "Veuillez entrer un coût valide.";
                return;
            }

            if (!decimal.TryParse(txtPrixVente.Text, out prixVente))
            {
                txtErreur.Text = "Veuillez entrer un prix valide.";
                return;
            }

            if (cmbType.SelectedItem == null)
            {
                txtErreur.Text = "Veuillez sélectionner un type.";
                return;
            }

            string nomType = cmbType.SelectedItem.ToString();

            if (prixVente < coutOrganisation)
            {
                txtErreur.Text = "Le prix de vente doit être supérieur ou égal au coût.";
                return;
            }

            try
            {
                if (nomActiviteAModifier == "")
                {
                    await bd.ajouterActivite(
                        nom, coutOrganisation, prixVente, nomType);
                }
                else
                {
                    await bd.modifierActivite(
                        nomActiviteAModifier, nom,
                        coutOrganisation, prixVente, nomType);

                    nomActiviteAModifier = "";
                    btnAjouter.Content = "Ajouter";
                }

                txtNomActivite.Text = "";
                txtCoutOrganisation.Text = "";
                txtPrixVente.Text = "";
                cmbType.SelectedItem = null;
                txtErreur.Text = "";
            }
            catch (Exception ex)
            {
                txtErreur.Text = "Erreur : " + ex.Message;
            }
        }

        // Méthode qui prépare une activité pour sa modification
        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;
            Activite activite = (Activite)bouton.DataContext;

            nomActiviteAModifier = activite.Nom;

            txtNomActivite.Text = activite.Nom;
            txtCoutOrganisation.Text = activite.CoutOrganisation.ToString();
            txtPrixVente.Text = activite.PrixVente.ToString();

            cmbType.SelectedItem = activite.NomType;

            btnAjouter.Content = "Enregistrer";
            txtErreur.Text = "";
        }

        // Méthode qui supprime une activité
        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;
            Activite activite = (Activite)bouton.DataContext;

            try
            {
                await bd.supprimerActivite(activite.Nom);
            }
            catch (Exception ex)
            {
                txtErreur.Text = "Impossible de supprimer : " + ex.Message;
            }
        }

        // Méthode qui exporte les activités en CSV
        private async void btnExporterCSV_Click(object sender, RoutedEventArgs e)
        {
            var picker = new Windows.Storage.Pickers.FileSavePicker();

            var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(
                GestionFenetre.FenetrePrincipale);

            WinRT.Interop.InitializeWithWindow.Initialize(picker, hWnd);

            picker.SuggestedFileName = "Activites";
            picker.FileTypeChoices.Add("CSV", new List<string>() { ".csv" });

            StorageFile fichier = await picker.PickSaveFileAsync();

            if (fichier != null)
            {
                List<string> lignes = new List<string>();

                lignes.Add("Nom;CoutOrganisation;PrixVente;NomType;NoteMoyenne");

                foreach (Activite activite in bd.ListeActivites)
                {
                    lignes.Add(activite.ToString());
                }

                await FileIO.WriteLinesAsync(fichier, lignes);
            }
        }

        // Méthode qui ouvre les détails de l'activité sélectionnée
        private void btnDetails_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Activite activite = bouton.DataContext as Activite;

            Frame.Navigate(typeof(DetailsActivitePage), activite);
        }
    }
}
