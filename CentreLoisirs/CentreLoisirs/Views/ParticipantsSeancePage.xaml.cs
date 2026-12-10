
using System;
using System.Collections.Generic;
using System.Linq;
using CentreLoisirs.Models;
using CentreLoisirs.Singletons;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

namespace CentreLoisirs.Views
{
    public sealed partial class ParticipantsSeancePage : Page
    {
        private DatabaseSingleton bd;
        private Seance seanceSelectionnee;
        private List<Adherent> participants = new List<Adherent>();

        public ParticipantsSeancePage()
        {
            InitializeComponent();

            bd = DatabaseSingleton.getInstance();
        }

        // Méthode qui reçoit la séance sélectionnée
        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            seanceSelectionnee = e.Parameter as Seance;

            if (seanceSelectionnee == null)
                return;

            txtNomActivite.Text = seanceSelectionnee.NomActivite;
            txtNumeroSeance.Text = "Séance #" + seanceSelectionnee.IdSeance;
            txtDate.Text = seanceSelectionnee.DateHeureDebut.ToString("dd MMMM yyyy");
            txtHeure.Text =
                seanceSelectionnee.DateHeureDebut.ToString("HH:mm")
                + " à "
                + seanceSelectionnee.DateHeureFin.ToString("HH:mm");

            await ChargerParticipants();
        }

        // Méthode qui charge les participants de la séance
        private async System.Threading.Tasks.Task ChargerParticipants()
        {
            participants = await bd.chargerParticipants(seanceSelectionnee.IdSeance);

            txtNombreParticipants.Text = participants.Count
                + " / " + seanceSelectionnee.PlacesMax;

            txtPlacesDisponibles.Text =
                Math.Max(0, seanceSelectionnee.PlacesMax - participants.Count)
                + " place(s) disponible(s)";

            FiltrerParticipants();
        }

        // Méthode qui filtre les participants selon la recherche
        private void TxtRecherche_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            FiltrerParticipants();
        }

        private void FiltrerParticipants()
        {
            string recherche = txtRecherche.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(recherche))
            {
                ListeParticipants.ItemsSource = participants.ToList();
                return;
            }

            ListeParticipants.ItemsSource = participants
                .Where(a =>
                    a.Prenom.ToLower().Contains(recherche)
                    || a.Nom.ToLower().Contains(recherche)
                    || a.NumeroIdentification.ToLower().Contains(recherche))
                .ToList();
        }

        // Méthode qui affiche les détails d'un participant
        private async void BtnDetails_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Adherent adherent = bouton.DataContext as Adherent;

            if (adherent == null)
                return;

            ContentDialog details = new ContentDialog
            {
                Title = adherent.Prenom + " " + adherent.Nom,
                Content =
                    "Identification : " + adherent.NumeroIdentification
                    + "\nAdresse : " + adherent.Adresse
                    + "\nÂge : " + adherent.Age + " ans",
                CloseButtonText = "Fermer",
                XamlRoot = this.XamlRoot
            };

            await details.ShowAsync();
        }

        // Méthode qui inscrit un adhérent à la séance
        private async void BtnInscrire_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await bd.chargerAdherents();

                ComboBox choixAdherent = new ComboBox
                {
                    ItemsSource = bd.ListeAdherents,
                    PlaceholderText = "Choisir un adhérent",
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };

                choixAdherent.ItemTemplate = CreerModeleAdherent();

                StackPanel contenu = new StackPanel
                {
                    Spacing = 12
                };

                contenu.Children.Add(new TextBlock
                {
                    Text = "Sélectionne l'adhérent à inscrire."
                });

                contenu.Children.Add(choixAdherent);

                ContentDialog dialogue = new ContentDialog
                {
                    Title = "Inscrire un adhérent",
                    Content = contenu,
                    PrimaryButtonText = "Inscrire",
                    CloseButtonText = "Annuler",
                    XamlRoot = this.XamlRoot
                };

                ContentDialogResult resultat = await dialogue.ShowAsync();

                if (resultat != ContentDialogResult.Primary)
                    return;

                Adherent adherent = choixAdherent.SelectedItem as Adherent;

                if (adherent == null)
                    return;

                if (participants.Any(a =>
                    a.NumeroIdentification == adherent.NumeroIdentification))
                {
                    await AfficherMessage("Cet adhérent est déjà inscrit à cette séance.");
                    return;
                }

                if (participants.Count >= seanceSelectionnee.PlacesMax)
                {
                    await AfficherMessage("Cette séance est complète.");
                    return;
                }

                await bd.inscrireAdherent(
                    seanceSelectionnee.IdSeance,
                    adherent.NumeroIdentification
                );

                await ChargerParticipants();

                await AfficherMessage("L'adhérent a été inscrit avec succès.");
            }
            catch (Exception ex)
            {
                await AfficherMessage("Erreur : " + ex.Message);
            }
        }

        // Méthode qui crée l'affichage des adhérents dans la liste de sélection
        private DataTemplate CreerModeleAdherent()
        {
            string xaml =
                "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>"
                + "<StackPanel Padding='5'>"
                + "<TextBlock Text='{Binding Prenom}'/>"
                + "<TextBlock Text='{Binding Nom}'/>"
                + "<TextBlock Text='{Binding NumeroIdentification}'/>"
                + "</StackPanel>"
                + "</DataTemplate>";

            return (DataTemplate)Microsoft.UI.Xaml.Markup.XamlReader.Load(xaml);
        }

        private async void BtnRetirer_Click(object sender, RoutedEventArgs e)
        {
            Button bouton = sender as Button;
            Adherent adherent = bouton.DataContext as Adherent;

            if (adherent == null || seanceSelectionnee == null)
                return;

            ContentDialog confirmation = new ContentDialog
            {
                Title = "Retirer le participant",
                Content = $"Voulez-vous vraiment retirer {adherent.Prenom} {adherent.Nom} de cette séance ?",
                PrimaryButtonText = "Retirer",
                CloseButtonText = "Annuler",
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await confirmation.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                try
                {
                    await bd.supprimerInscription(
                        seanceSelectionnee.IdSeance,
                        adherent.NumeroIdentification
                    );

                    await ChargerParticipants();

                    await AfficherMessage("L'adhérent a été retiré de la séance.");
                }
                catch (Exception ex)
                {
                    await AfficherMessage("Erreur : " + ex.Message);
                }
            }
        }


        // Méthode qui affiche un message
        private async System.Threading.Tasks.Task AfficherMessage(string message)
        {
            ContentDialog dialogue = new ContentDialog
            {
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            await dialogue.ShowAsync();
        }
    }
}
