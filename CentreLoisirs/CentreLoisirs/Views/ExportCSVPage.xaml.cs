
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace CentreLoisirs.Views
{
    public sealed partial class ExportCSVPage : Page
    {
        private DatabaseSingleton bd;
        private ObservableCollection<string> historique =
            new ObservableCollection<string>();

        public ExportCSVPage()
        {
            InitializeComponent();

            bd = DatabaseSingleton.getInstance();
            listeHistorique.ItemsSource = historique;
        }

        // Méthode qui construit le contenu CSV selon les options sélectionnées
        private async Task<string> ConstruireCSV()
        {
            List<string> lignes = new List<string>();

            string separateur = ",";

            if (cmbSeparateur.SelectedIndex == 1)
                separateur = ";";
            else if (cmbSeparateur.SelectedIndex == 2)
                separateur = "\t";

            // Exporter les adhérents
            if (chkAdherents.IsChecked == true)
            {
                await bd.chargerAdherents();

                lignes.Add("ADHERENTS");

                if (chkEntetes.IsChecked == true)
                    lignes.Add("NumeroIdentification" + separateur +
                        "Nom" + separateur + "Prenom" + separateur +
                        "Adresse" + separateur + "DateNaissance" +
                        separateur + "Age");

                foreach (Adherent a in bd.ListeAdherents)
                {
                    lignes.Add(a.NumeroIdentification + separateur +
                        a.Nom + separateur +
                        a.Prenom + separateur +
                        a.Adresse + separateur +
                        a.DateNaissance.ToString("yyyy-MM-dd") +
                        separateur + a.Age);
                }
                lignes.Add("DEBUG - Nombre de lignes CSV : " + lignes.Count);

                lignes.Add("");
            }

            // Exporter les activités
            if (chkActivites.IsChecked == true)
            {
                await bd.chargerActivites();

                lignes.Add("ACTIVITES");

                if (chkEntetes.IsChecked == true)
                    lignes.Add("Nom" + separateur +
                        "CoutOrganisation" + separateur +
                        "PrixVente" + separateur +
                        "NomType" + separateur + "NoteMoyenne");

                foreach (Activite a in bd.ListeActivites)
                {
                    lignes.Add(a.Nom + separateur +
                        a.CoutOrganisation + separateur +
                        a.PrixVente + separateur +
                        a.NomType + separateur +
                        a.NoteMoyenne);
                }

                lignes.Add("");
            }

            // Exporter les séances
            if (chkSeances.IsChecked == true)
            {
                await bd.chargerSeances();

                lignes.Add("SEANCES");

                if (chkEntetes.IsChecked == true)
                    lignes.Add("Id" + separateur +
                        "Activite" + separateur +
                        "Debut" + separateur +
                        "Fin" + separateur +
                        "PlacesMax" + separateur +
                        "Participants" + separateur +
                        "PlacesDisponibles");

                foreach (Seance s in bd.ListeSeances)
                {
                    lignes.Add(s.IdSeance + separateur +
                        s.NomActivite + separateur +
                        s.DateHeureDebut.ToString("yyyy-MM-dd HH:mm") +
                        separateur +
                        s.DateHeureFin.ToString("yyyy-MM-dd HH:mm") +
                        separateur + s.PlacesMax +
                        separateur + s.NombreParticipants +
                        separateur + s.PlacesDisponibles);
                }

                lignes.Add("");
            }

            // Exporter les participants
            if (chkParticipants.IsChecked == true)
            {
                await bd.chargerSeances();

                lignes.Add("PARTICIPANTS");

                if (chkEntetes.IsChecked == true)
                    lignes.Add("IdSeance" + separateur +
                        "NumeroAdherent" + separateur +
                        "Nom" + separateur +
                        "Prenom" + separateur +
                        "Adresse" + separateur +
                        "Age" + separateur + "Note");

                foreach (Seance s in bd.ListeSeances)
                {
                    List<Adherent> participants =
                        await bd.chargerParticipants(s.IdSeance);

                    foreach (Adherent a in participants)
                    {
                        lignes.Add(s.IdSeance + separateur +
                            a.NumeroIdentification + separateur +
                            a.Nom + separateur +
                            a.Prenom + separateur +
                            a.Adresse + separateur +
                            a.Age + separateur +
                            (a.Note.HasValue ? a.Note.Value.ToString() : ""));
                    }
                }

                lignes.Add("");
            }

            // Exporter les administrateurs
            if (chkAdministrateurs.IsChecked == true)
            {
                List<string[]> administrateurs =
                    await bd.chargerAdministrateursExport();

                lignes.Add("ADMINISTRATEURS");

                if (chkEntetes.IsChecked == true)
                    lignes.Add("Identifiant" + separateur + "NomUtilisateur");

                foreach (string[] a in administrateurs)
                {
                    lignes.Add(a[0] + separateur + a[1]);
                }

                lignes.Add("");
            }

            // Exporter les statistiques
            if (chkStatistiques.IsChecked == true)
            {
                lignes.Add("STATISTIQUES");

                var statistiques = await bd.chargerStatistiquesActivites();

                lignes.Add("Statistiques par activité");

                if (chkEntetes.IsChecked == true)
                    lignes.Add("Activite" + separateur +
                        "Participants" + separateur + "NoteMoyenne");

                foreach (var s in statistiques)
                {
                    lignes.Add(s.NomActivite + separateur +
                        s.NombreParticipants + separateur +
                        s.NoteMoyenne);
                }

                lignes.Add("");
                lignes.Add("Activité avec le plus de séances");
                lignes.Add(await bd.activiteAvecPlusDeSeances());

                lignes.Add("");
                lignes.Add("Prix moyen par activité et participant");

                var prix = await bd.chargerPrixMoyenActivites();

                if (chkEntetes.IsChecked == true)
                    lignes.Add("Activite" + separateur +
                        "NumeroAdherent" + separateur +
                        "Prenom" + separateur +
                        "Nom" + separateur + "PrixMoyen");

                foreach (var p in prix)
                {
                    lignes.Add(p.NomActivite + separateur +
                        p.NumeroAdherent + separateur +
                        p.Prenom + separateur +
                        p.NomAdherent + separateur +
                        p.PrixMoyen);
                }

                lignes.Add("");
                lignes.Add("Moyenne générale des notes");
                lignes.Add((await bd.chargerMoyenneGenerale()).ToString());

                lignes.Add("");
                lignes.Add("Moyenne des participants par mois");

                var moyennes =
                    await bd.chargerMoyenneParticipantsParMois();

                if (chkEntetes.IsChecked == true)
                    lignes.Add("Annee" + separateur +
                        "Mois" + separateur + "MoyenneParticipants");

                foreach (var m in moyennes)
                {
                    lignes.Add(m.Annee + separateur +
                        m.Mois + separateur +
                        m.MoyenneParticipants);
                }
            }

            return string.Join(Environment.NewLine, lignes);
        }

        // Méthode qui prévisualise les données sélectionnées
        private async void BtnPrevisualiser_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                if (!OptionsSelectionnees())
                    return;

                string contenu = await ConstruireCSV();

                ScrollViewer defilement = new ScrollViewer
                {
                    Content = new TextBlock
                    {
                        Text = contenu,
                        TextWrapping = TextWrapping.NoWrap,
                        FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("Consolas"),
                        Margin = new Thickness(10)
                    },
                    MinWidth = 600,
                    MinHeight = 400,
                    MaxHeight = 450,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto
                };

                ContentDialog dialogue = new ContentDialog
                {
                    Title = "Prévisualisation des données",
                    Content = defilement,
                    CloseButtonText = "Fermer",
                    XamlRoot = this.XamlRoot
                };

                await dialogue.ShowAsync();
            }
            catch (Exception ex)
            {
                await AfficherErreur(ex.Message);
            }
        }

        // Méthode qui exporte les données sélectionnées dans un fichier CSV
        private async void BtnExporter_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                if (!OptionsSelectionnees())
                    return;

                string contenu = await ConstruireCSV();

                FileSavePicker picker = new FileSavePicker();

                var hWnd = WinRT.Interop.WindowNative.GetWindowHandle(
                    GestionFenetre.FenetrePrincipale);

                WinRT.Interop.InitializeWithWindow.Initialize(
                    picker, hWnd);

                picker.SuggestedFileName =
                    string.IsNullOrWhiteSpace(txtNomFichier.Text)
                    ? "ExportCentreLoisirs"
                    : txtNomFichier.Text.Replace(".csv", "");

                picker.FileTypeChoices.Add(
                    "Fichier CSV", new List<string> { ".csv" });

                StorageFile fichier = await picker.PickSaveFileAsync();

                if (fichier == null)
                    return;

                // Ajouter le BOM UTF-8 pour les accents dans Excel
                await FileIO.WriteTextAsync(fichier, "\uFEFF" + contenu);

                historique.Insert(0,
                    fichier.Name + " - " +
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm"));

                await AfficherMessage("Exportation terminée avec succès !");
            }
            catch (Exception ex)
            {
                await AfficherErreur(ex.Message);
            }
        }

        // Méthode qui vérifie qu'au moins une catégorie est sélectionnée
        private bool OptionsSelectionnees()
        {
            if (chkAdherents.IsChecked != true &&
                chkActivites.IsChecked != true &&
                chkSeances.IsChecked != true &&
                chkParticipants.IsChecked != true &&
                chkAdministrateurs.IsChecked != true &&
                chkStatistiques.IsChecked != true)
            {
                _ = AfficherErreur("Sélectionnez au moins une catégorie à exporter.");
                return false;
            }

            return true;
        }

        // Méthode qui réinitialise les paramètres d'exportation
        private void BtnReinitialiser_Click(
            object sender, RoutedEventArgs e)
        {
            chkAdherents.IsChecked = true;
            chkActivites.IsChecked = true;
            chkSeances.IsChecked = true;
            chkParticipants.IsChecked = true;
            chkAdministrateurs.IsChecked = false;
            chkStatistiques.IsChecked = false;

            txtNomFichier.Text = "ExportCentreLoisirs.csv";
            cmbSeparateur.SelectedIndex = 0;
            chkEntetes.IsChecked = true;
        }

        // Méthode qui affiche un message d'erreur
        private async Task AfficherErreur(string message)
        {
            ContentDialog dialogue = new ContentDialog
            {
                Title = "Erreur",
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            await dialogue.ShowAsync();
        }

        // Méthode qui affiche un message de confirmation
        private async Task AfficherMessage(string message)
        {
            ContentDialog dialogue = new ContentDialog
            {
                Title = "Succès",
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            await dialogue.ShowAsync();
        }
    }
}
