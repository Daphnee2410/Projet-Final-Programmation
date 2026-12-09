using Microsoft.UI.Xaml;
using CentreLoisirs.Views;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CentreLoisirs
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            GestionFenetre.FenetrePrincipale = this;

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);

            AppWindow.SetIcon("Assets/AppIcon.ico");

            // Méthode qui affiche le menu principal au démarrage
            RootFrame.Navigate(typeof(MainPage));
        }
    }
}
