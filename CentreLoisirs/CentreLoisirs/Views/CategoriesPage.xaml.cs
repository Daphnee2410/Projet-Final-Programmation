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
using MySql.Data.MySqlClient;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class CategoriesPage : Page
    {
        DatabaseSingleton bd;

        int idCategorieAModifier = 0;

        public CategoriesPage()
        {
            this.InitializeComponent();

            bd = DatabaseSingleton.getInstance();

            listeCategories.ItemsSource = bd.ListeCategories;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await bd.chargerCategories();
        }


        private async void btnAjouter_Click(object sender, RoutedEventArgs e)
        {
            string nom = txtNomCategorie.Text.Trim();

            if (string.IsNullOrWhiteSpace(nom))
            {
                txtErreur.Text = "Veuillez entrer un nom.";
                return;
            }

            foreach (Categorie categorie in bd.ListeCategories)
            {
                if (categorie.IdCategorie != idCategorieAModifier &&
                    categorie.Nom.ToLower() == nom.ToLower())
                {
                    txtErreur.Text = "Cette catégorie existe déjà.";
                    return;
                }
            }

            if (idCategorieAModifier == 0)
            {
                await bd.ajouterCategorie(nom);
            }
            else
            {
                await bd.modifierCategorie(idCategorieAModifier, nom);

                idCategorieAModifier = 0;
                btnAjouter.Content = "Ajouter";
            }

            txtNomCategorie.Text = "";
            txtErreur.Text = "";
        }
        private void btnModifier_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;
            Categorie categorie = (Categorie)bouton.DataContext;

            txtNomCategorie.Text = categorie.Nom;
            idCategorieAModifier = categorie.IdCategorie;

            btnAjouter.Content = "Enregistrer";
            txtErreur.Text = "";
        }

        private async void btnSupprimer_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = (Button)sender;
            Categorie categorie = (Categorie)bouton.DataContext;

            await bd.supprimerCategorie(categorie.IdCategorie);
        }

    }
}
