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
using CentreLoisirs.Models;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class AdherentsPage : Page
    {
        DatabaseSingleton bd;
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
    }
}
