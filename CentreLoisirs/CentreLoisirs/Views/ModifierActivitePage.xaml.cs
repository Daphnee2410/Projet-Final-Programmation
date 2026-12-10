
using System;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CentreLoisirs.Views
{
    public sealed partial class ModifierActivitePage : Page
    {
        private Activite activiteSelectionnee;
        private DatabaseSingleton bd;

        public ModifierActivitePage()
        {
            InitializeComponent();

            bd = DatabaseSingleton.getInstance();
        }

        // Méthode qui récupère l'activité sélectionnée et remplit le formulaire
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            activiteSelectionnee = e.Parameter as Activite;

            if (activiteSelectionnee == null)
                return;

            try
            {
                await bd.chargerTypesActivites();

                cmbType.ItemsSource = bd.ListeTypesActivites;

                txtNom.Text = activiteSelectionnee.Nom;
                numCout.Value = (double)activiteSelectionnee.CoutOrganisation;
                numPrix.Value = (double)activiteSelectionnee.PrixVente;
                txtImageUrl.Text = activiteSelectionnee.ImageUrl ?? "";

                cmbType.SelectedItem = activiteSelectionnee.NomType;
            }
            catch (Exception ex)
            {
                txtErreur.Text = "Erreur : " + ex.Message;
            }
        }

        // Méthode qui enregistre les modifications
        private async void BtnEnregistrer_Click(object sender, RoutedEventArgs e)
        {
            string nom = txtNom.Text.Trim();
            string urlImage = txtImageUrl.Text.Trim();

            txtErreur.Text = "";

            if (string.IsNullOrWhiteSpace(nom))
            {
                txtErreur.Text = "Veuillez entrer un nom.";
                return;
            }

            if (cmbType.SelectedItem == null)
            {
                txtErreur.Text = "Veuillez sélectionner un type.";
                return;
            }

            if (double.IsNaN(numCout.Value) ||
                double.IsNaN(numPrix.Value) ||
                numCout.Value < 0 ||
                numPrix.Value < 0)
            {
                txtErreur.Text = "Veuillez entrer un coût et un prix valides.";
                return;
            }

            decimal coutOrganisation = (decimal)numCout.Value;
            decimal prixVente = (decimal)numPrix.Value;

            if (prixVente < coutOrganisation)
            {
                txtErreur.Text = "Le prix de vente doit être supérieur ou égal au coût.";
                return;
            }

            string nomType = cmbType.SelectedItem.ToString();

            try
            {
                await bd.modifierActivite(
                    activiteSelectionnee.Nom,
                    nom,
                    coutOrganisation,
                    prixVente,
                    nomType,
                    urlImage
                );

                if (Frame.CanGoBack)
                    Frame.GoBack();
            }
            catch (Exception ex)
            {
                txtErreur.Text = "Erreur : " + ex.Message;
            }
        }

        // Méthode qui supprime l'activité après confirmation
        private async void BtnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            if (activiteSelectionnee == null)
                return;

            ContentDialog confirmation = new ContentDialog
            {
                Title = "Supprimer l'activité",
                Content = "Veux-tu vraiment supprimer cette activité ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await confirmation.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                try
                {
                    await bd.supprimerActivite(activiteSelectionnee.Nom);

                    if (Frame.CanGoBack)
                        Frame.GoBack();
                }
                catch (Exception ex)
                {
                    txtErreur.Text = "Impossible de supprimer : " + ex.Message;
                }
            }
        }

        // Méthode qui retourne à la page précédente
        private void BtnRetour_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
                Frame.GoBack();
        }
    }
}
