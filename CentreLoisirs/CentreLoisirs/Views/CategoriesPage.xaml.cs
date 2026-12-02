using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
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
            if (string.IsNullOrWhiteSpace(txtNomCategorie.Text))
            {
                return;
            }

            await bd.ajouterCategorie(txtNomCategorie.Text);

            txtNomCategorie.Text = "";
        }

    }
}
