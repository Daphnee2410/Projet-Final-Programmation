using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using CentreLoisirs.Models;
using Microsoft.UI.Xaml.Media.Imaging;
using MySql.Data.MySqlClient;

namespace CentreLoisirs.Singletons
{
    internal class DatabaseSingleton
    {
        string connectionString;
        ObservableCollection<Adherent> listeAdherents;

        static DatabaseSingleton instance = null;

        private DatabaseSingleton()
        {
            // Chaine de connexion
            connectionString = "Server=cours.cegep3r.info;" +
                 "Port=3306;" +
                 "Database=a2026_420335-345ri_eq11;" +
                 "Uid=2463261;" +
                 "Pwd=2463261;";

            listeAdherents = new ObservableCollection<Adherent>();
        }

        // Methode qui retourne l'instance du singleton
        public static DatabaseSingleton getInstance()
        {
            if (instance == null)
                instance = new DatabaseSingleton();

            return instance;
        }

        // Methode qui retourne la liste des adherents
        public ObservableCollection<Adherent> ListeAdherents => listeAdherents;

        // Methode qui charge tous les adherents
        public async Task chargerAdherents()
        {
            List<Adherent> tempListe = new List<Adherent>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "SELECT * FROM adherent";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                Adherent adherent = new Adherent
                {
                    NumeroIdentification = r.GetString("numero_id"),
                    Nom = r.GetString("nom"),
                    Prenom = r.GetString("prenom"),
                    Adresse = r.GetString("adresse"),
                    DateNaissance = r.GetDateTime("date_naissance"),
                    Age = r["age"] == DBNull.Value ? 0 : Convert.ToInt32(r["age"])
                };

                tempListe.Add(adherent);
            }

            listeAdherents.Clear();

            foreach (Adherent adherent in tempListe)
                listeAdherents.Add(adherent);
        }

        // Methode qui retourne le nombre d'adherents
        public async Task<int> nombreAdherents()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "SELECT COUNT(*) FROM adherent";

            await con.OpenAsync();

            var res = await commande.ExecuteScalarAsync();

            if (res is not null)
                return Convert.ToInt32(res);
            else
                return 0;
        }

        // Méthode qui retourne le nombre d'activités
        public async Task<int> nombreActivites()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "SELECT COUNT(*) FROM activite";

            await con.OpenAsync();

            return Convert.ToInt32(await commande.ExecuteScalarAsync());
        }

        // Méthode qui retourne le nombre de séances
        public async Task<int> nombreSeances()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "SELECT COUNT(*) FROM seance";

            await con.OpenAsync();

            return Convert.ToInt32(await commande.ExecuteScalarAsync());
        }

        // Méthode qui retourne le nombre d'inscriptions
        public async Task<int> nombreInscriptions()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "SELECT COUNT(*) FROM inscription";

            await con.OpenAsync();

            return Convert.ToInt32(await commande.ExecuteScalarAsync());
        }

        // Méthode qui ajoute un adhérent
        public async Task ajouterAdherent(string nom, string prenom, string adresse, DateTime dateNaissance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            await con.OpenAsync();

            // Générer le numéro d'identification selon l'année de naissance
            string prefixe = "AT-" + dateNaissance.Year + "-";

            commande.CommandText = @"SELECT IFNULL(MAX(CAST(SUBSTRING(numero_id, 9) AS UNSIGNED)), 0) + 1
                             FROM adherent
                             WHERE numero_id LIKE @prefixe";

            commande.Parameters.AddWithValue("@prefixe", prefixe + "%");

            int prochainNumero = Convert.ToInt32(await commande.ExecuteScalarAsync());

            string numeroId = prefixe + prochainNumero.ToString("D3");

            // Ajouter le nouvel adhérent
            commande.Parameters.Clear();

            commande.CommandText = @"INSERT INTO adherent
                             (numero_id, nom, prenom, adresse, date_naissance)
                             VALUES (@numero, @nom, @prenom, @adresse, @dateNaissance)";

            commande.Parameters.AddWithValue("@numero", numeroId);
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.AddWithValue("@dateNaissance", dateNaissance);

            await commande.ExecuteNonQueryAsync();

            await chargerAdherents();
        }

        // Methode qui modifie un adherent
        public async Task modifierAdherent(string numeroIdentification, string nom, string prenom, string adresse, DateTime dateNaissance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "UPDATE adherent SET nom=@nom, prenom=@prenom, adresse=@adresse, date_naissance=@dateNaissance WHERE numero_id=@numero";

            commande.Parameters.AddWithValue("@numero", numeroIdentification);
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.AddWithValue("@dateNaissance", dateNaissance);

            await con.OpenAsync();

            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
                await chargerAdherents();
        }

        // Methode qui supprime un adherent
        public async Task supprimerAdherent(string numeroIdentification)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "DELETE FROM adherent WHERE numero_id = @numero";

            commande.Parameters.AddWithValue("@numero", numeroIdentification);

            await con.OpenAsync();

            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Adherent adherent = listeAdherents.FirstOrDefault(a => a.NumeroIdentification == numeroIdentification);

                if (adherent != null)
                    listeAdherents.Remove(adherent);
            }
        }

        // Methode qui recherche les adherents selon leur nom
        public async Task rechercheParNom(string recherche)
        {
            List<Adherent> tempListe = new List<Adherent>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "SELECT * FROM adherent WHERE nom LIKE @recherche";

            commande.Parameters.AddWithValue("@recherche", $"{recherche}%");

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                Adherent adherent = new Adherent
                {
                    NumeroIdentification = r.GetString("numero_id"),
                    Nom = r.GetString("nom"),
                    Prenom = r.GetString("prenom"),
                    Adresse = r.GetString("adresse"),
                    DateNaissance = r.GetDateTime("date_naissance"),
                    Age = r["age"] == DBNull.Value ? 0 : Convert.ToInt32(r["age"])
                };

                tempListe.Add(adherent);
            }

            listeAdherents.Clear();

            foreach (Adherent adherent in tempListe)
                listeAdherents.Add(adherent);
        }

        // Méthode qui charge les activités auxquelles un adhérent a participé
        public async Task chargerActivitesAdherent(string numeroIdentification, List<string> listeActivites)
        {
            listeActivites.Clear();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT DISTINCT Seance.nom_activite
        FROM Inscription
        INNER JOIN Seance
            ON Inscription.seance_id = Seance.id
        WHERE Inscription.numero_adherent = @numero";

            commande.Parameters.AddWithValue("@numero", numeroIdentification);

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                string nomActivite = r.GetString("nom_activite");
                listeActivites.Add(nomActivite);
            }
        }


        // Liste qui contient toutes les activités
        public ObservableCollection<Activite> ListeActivites { get; set; }
            = new ObservableCollection<Activite>();

        // Liste qui contient tous les types d'activités
        public ObservableCollection<string> ListeTypesActivites { get; set; }
            = new ObservableCollection<string>();

        // Méthode qui charge tous les types d'activités
        public async Task chargerTypesActivites()
        {
            List<string> tempListe = new List<string>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "SELECT nom_type FROM TypeActivite ORDER BY nom_type";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                tempListe.Add(r.GetString("nom_type"));
            }

            ListeTypesActivites.Clear();

            foreach (string type in tempListe)
            {
                ListeTypesActivites.Add(type);
            }
        }


        // Méthode qui charge toutes les activités avec leur type, leur image et leur note moyenne
        public async Task chargerActivites()
        {
            List<Activite> tempListe = new List<Activite>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"
SELECT
    Activite.nom,
    Activite.url_image,
    Activite.cout_org,
    Activite.prix_vente,
    Activite.nom_type,
    AVG(Inscription.note_du_client) AS note_moyenne
FROM Activite
LEFT JOIN Seance
    ON Activite.nom = Seance.nom_activite
LEFT JOIN Inscription
    ON Seance.id = Inscription.seance_id
GROUP BY
    Activite.nom,
    Activite.url_image,
    Activite.cout_org,
    Activite.prix_vente,
    Activite.nom_type
ORDER BY Activite.nom";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                Activite activite = new Activite();

                activite.Nom = r.GetString("nom");
                activite.CoutOrganisation = r.GetDecimal("cout_org");
                activite.PrixVente = r.GetDecimal("prix_vente");
                activite.NomType = r.GetString("nom_type");

                if (r["note_moyenne"] == DBNull.Value)
                    activite.NoteMoyenne = 0;
                else
                    activite.NoteMoyenne = r.GetDecimal("note_moyenne");

                if (r["url_image"] != DBNull.Value)
                {
                    activite.ImageUrl = r.GetString("url_image");

                    if (Uri.TryCreate(activite.ImageUrl, UriKind.Absolute, out Uri uri))
                    {
                        activite.Image = new BitmapImage(uri);
                    }
                }

                tempListe.Add(activite);
            }

            ListeActivites.Clear();

            foreach (Activite activite in tempListe)
            {
                ListeActivites.Add(activite);
            }
        }

        // Méthode qui ajoute une activité
        public async Task ajouterActivite(string nom, decimal coutOrganisation, decimal prixVente, string nomType)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"
        INSERT INTO Activite (nom, cout_org, prix_vente, nom_type)
        VALUES (@nom, @coutOrganisation, @prixVente, @nomType)";

            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@coutOrganisation", coutOrganisation);
            commande.Parameters.AddWithValue("@prixVente", prixVente);
            commande.Parameters.AddWithValue("@nomType", nomType);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerActivites();
        }


        // Méthode qui modifie une activité
        public async Task modifierActivite(
            string ancienNom,
            string nom,
            decimal coutOrganisation,
            decimal prixVente,
            string nomType,
            string urlImage)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);

            await con.OpenAsync();

            using MySqlTransaction transaction = await con.BeginTransactionAsync();

            try
            {
                // Modifier les informations de l'activité
                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;
                commande.Transaction = transaction;

                commande.CommandText = @"
            UPDATE Activite
            SET nom = @nom,
                cout_org = @coutOrganisation,
                prix_vente = @prixVente,
                nom_type = @nomType,
                url_image = @urlImage
            WHERE nom = @ancienNom";

                commande.Parameters.AddWithValue("@ancienNom", ancienNom);
                commande.Parameters.AddWithValue("@nom", nom);
                commande.Parameters.AddWithValue("@coutOrganisation", coutOrganisation);
                commande.Parameters.AddWithValue("@prixVente", prixVente);
                commande.Parameters.AddWithValue("@nomType", nomType);
                commande.Parameters.AddWithValue(
                    "@urlImage",
                    string.IsNullOrWhiteSpace(urlImage) ? DBNull.Value : urlImage);

                await commande.ExecuteNonQueryAsync();

                // Mettre à jour le nom de l'activité dans les séances associées
                using MySqlCommand commandeSeances = new MySqlCommand();

                commandeSeances.Connection = con;
                commandeSeances.Transaction = transaction;

                commandeSeances.CommandText = @"
            UPDATE Seance
            SET nom_activite = @nom
            WHERE nom_activite = @ancienNom";

                commandeSeances.Parameters.AddWithValue("@nom", nom);
                commandeSeances.Parameters.AddWithValue("@ancienNom", ancienNom);

                await commandeSeances.ExecuteNonQueryAsync();

                await transaction.CommitAsync();

                // Actualiser les listes
                await chargerActivites();
                await chargerSeances();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Méthode qui supprime une activité
        public async Task supprimerActivite(string nom)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "DELETE FROM Activite WHERE nom = @nom";

            commande.Parameters.AddWithValue("@nom", nom);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerActivites();
        }


        // Liste qui contient toutes les categories
        public ObservableCollection<Categorie> ListeCategories { get; set; } = new ObservableCollection<Categorie>();

        // Methode qui charge toutes les categories
        public async Task chargerCategories()
        {
            List<Categorie> tempListe = new List<Categorie>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "SELECT * FROM Categorie ORDER BY nom";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                Categorie categorie = new Categorie
                {
                    IdCategorie = r.GetInt32("id_categorie"),
                    Nom = r.GetString("nom")
                };

                tempListe.Add(categorie);
            }

            ListeCategories.Clear();

            foreach (Categorie categorie in tempListe)
                ListeCategories.Add(categorie);
        }

        // Methode qui ajoute une categorie
        public async Task ajouterCategorie(string nom)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "INSERT INTO Categorie (nom) VALUES (@nom)";
            commande.Parameters.AddWithValue("@nom", nom);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerCategories();
        }

        // Methode qui modifie une categorie
        public async Task modifierCategorie(int idCategorie, string nom)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "UPDATE Categorie SET nom = @nom WHERE id_categorie = @id";
            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@id", idCategorie);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerCategories();
        }

        // Methode qui supprime une categorie
        public async Task supprimerCategorie(int id)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "DELETE FROM Categorie WHERE id_categorie = @id";
            commande.Parameters.AddWithValue("@id", id);

            await con.OpenAsync();

            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Categorie categorie = ListeCategories.FirstOrDefault(c => c.IdCategorie == id);

                if (categorie != null)
                    ListeCategories.Remove(categorie);
            }
        }

        // Liste qui contient toutes les seances
        public ObservableCollection<Seance> ListeSeances { get; set; } = new ObservableCollection<Seance>();

        // Méthode qui charge toutes les séances et leur nombre réel de participants
        public async Task chargerSeances()
        {
            List<Seance> tempListe = new List<Seance>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT Seance.id,
               Seance.date,
               Seance.heure,
               Seance.duree_minutes,
               Seance.nb_place_max,
               Seance.nom_activite,
               COUNT(Inscription.id) AS participants
        FROM Seance
        LEFT JOIN Inscription
            ON Seance.id = Inscription.seance_id
        GROUP BY Seance.id,
                 Seance.date,
                 Seance.heure,
                 Seance.duree_minutes,
                 Seance.nb_place_max,
                 Seance.nom_activite
        ORDER BY Seance.date, Seance.heure";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                DateTime date = r.GetDateTime("date");
                TimeSpan heure = TimeSpan.Parse(r["heure"].ToString());

                int duree = r.GetInt32("duree_minutes");
                int placesMax = r.GetInt32("nb_place_max");
                int participants = Convert.ToInt32(r["participants"]);

                Seance seance = new Seance
                {
                    IdSeance = r.GetInt32("id"),
                    NomActivite = r.GetString("nom_activite"),
                    DateHeureDebut = date.Date.Add(heure),
                    DateHeureFin = date.Date.Add(heure).AddMinutes(duree),
                    PlacesMax = placesMax,
                    PlacesDisponibles = placesMax - participants,
                    NombreParticipants = participants
                };

                tempListe.Add(seance);
            }

            ListeSeances.Clear();

            foreach (Seance seance in tempListe)
            {
                ListeSeances.Add(seance);
            }
        }

        // Méthode qui ajoute une séance
        public async Task ajouterSeance(string nomActivite, DateTime dateHeureDebut, DateTime dateHeureFin, int placesMax)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"INSERT INTO Seance
                            (date, heure, duree_minutes, nb_place_max, nb_place_occupe, nom_activite)
                            VALUES (@date, @heure, @duree, @placesMax, 0, @nomActivite)";

            commande.Parameters.AddWithValue("@date", dateHeureDebut.Date);
            commande.Parameters.AddWithValue("@heure", dateHeureDebut.TimeOfDay);
            commande.Parameters.AddWithValue("@duree", (int)(dateHeureFin - dateHeureDebut).TotalMinutes);
            commande.Parameters.AddWithValue("@placesMax", placesMax);
            commande.Parameters.AddWithValue("@nomActivite", nomActivite);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerSeances();
        }

        // Méthode qui modifie une séance
        public async Task modifierSeance(int idSeance, string nomActivite, DateTime dateHeureDebut, DateTime dateHeureFin, int placesMax)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"UPDATE Seance
                            SET date = @date,
                                heure = @heure,
                                duree_minutes = @duree,
                                nb_place_max = @placesMax,
                                nom_activite = @nomActivite
                            WHERE id = @id";

            commande.Parameters.AddWithValue("@id", idSeance);
            commande.Parameters.AddWithValue("@date", dateHeureDebut.Date);
            commande.Parameters.AddWithValue("@heure", dateHeureDebut.TimeOfDay);
            commande.Parameters.AddWithValue("@duree", (int)(dateHeureFin - dateHeureDebut).TotalMinutes);
            commande.Parameters.AddWithValue("@placesMax", placesMax);
            commande.Parameters.AddWithValue("@nomActivite", nomActivite);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerSeances();
        }

        // Méthode qui supprime une séance
        public async Task supprimerSeance(int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "DELETE FROM Seance WHERE id = @id";
            commande.Parameters.AddWithValue("@id", idSeance);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerSeances();
        }


        // Methode qui authentifie un administrateur
        public async Task<Administrateur?> authentifierAdmin(string nomUtilisateur, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "SELECT * FROM Administrateur WHERE nom_utilisateur = @nomUtilisateur AND mot_de_passe = @motDePasse";

            commande.Parameters.AddWithValue("@nomUtilisateur", nomUtilisateur);
            commande.Parameters.AddWithValue("@motDePasse", motDePasse);

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            if (await r.ReadAsync())
            {
                Administrateur administrateur = new Administrateur
                {
                    IdAdministrateur = r.GetInt32("id_administrateur"),
                    NomUtilisateur = r.GetString("nom_utilisateur"),
                    MotDePasse = r.GetString("mot_de_passe")
                };

                return administrateur;
            }

            return null;
        }


        // Méthode qui authentifie un adhérent avec son numéro et son mot de passe
        public async Task<Adherent?> authentifierAdherent(string numeroId, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT numero_id, nom, prenom, adresse, date_naissance, age
        FROM Adherent
        WHERE numero_id = @numero
        AND mdp = @motDePasse";

            commande.Parameters.AddWithValue("@numero", numeroId);
            commande.Parameters.AddWithValue("@motDePasse", motDePasse);

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            if (await r.ReadAsync())
            {
                Adherent adherent = new Adherent
                {
                    NumeroIdentification = r.GetString("numero_id"),
                    Nom = r.GetString("nom"),
                    Prenom = r.GetString("prenom"),
                    Adresse = r.GetString("adresse"),
                    DateNaissance = r.GetDateTime("date_naissance"),
                    Age = r["age"] == DBNull.Value ? 0 : Convert.ToInt32(r["age"])
                };

                return adherent;
            }

            return null;
        }



        // Méthode qui charge les participants d'une séance
        public async Task<List<Adherent>> chargerParticipants(int idSeance)
        {
            List<Adherent> participants = new List<Adherent>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT Adherent.numero_id,
               Adherent.nom,
               Adherent.prenom,
               Adherent.adresse,
               Adherent.date_naissance,
               Adherent.age,
               Inscription.note_du_client
        FROM Inscription
        INNER JOIN Adherent
            ON Inscription.numero_adherent = Adherent.numero_id
        WHERE Inscription.seance_id = @idSeance
        ORDER BY Adherent.nom, Adherent.prenom";

            commande.Parameters.AddWithValue("@idSeance", idSeance);

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                Adherent adherent = new Adherent
                {
                    NumeroIdentification = r.GetString("numero_id"),
                    Nom = r.GetString("nom"),
                    Prenom = r.GetString("prenom"),
                    Adresse = r.GetString("adresse"),
                    DateNaissance = r.GetDateTime("date_naissance"),
                    Age = r["age"] == DBNull.Value ? 0 : Convert.ToInt32(r["age"]),
                    Note = r["note_du_client"] == DBNull.Value
                        ? null
                        : Convert.ToInt32(r["note_du_client"])
                };

                participants.Add(adherent);
            }

            return participants;
        }

        // Méthode qui charge le nombre de participants et la note moyenne par activité
        public async Task<ObservableCollection<StatistiqueActivite>> chargerStatistiquesActivites()
        {
            ObservableCollection<StatistiqueActivite> liste =
                new ObservableCollection<StatistiqueActivite>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT
            Activite.nom,
            COUNT(Inscription.id) AS nombre_participants,
            AVG(Inscription.note_du_client) AS note_moyenne
        FROM Activite
        LEFT JOIN Seance
            ON Activite.nom = Seance.nom_activite
        LEFT JOIN Inscription
            ON Seance.id = Inscription.seance_id
        GROUP BY Activite.nom
        ORDER BY Activite.nom";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                StatistiqueActivite statistique = new StatistiqueActivite
                {
                    NomActivite = r.GetString("nom"),
                    NombreParticipants = Convert.ToInt32(r["nombre_participants"]),
                    NoteMoyenne = r["note_moyenne"] == DBNull.Value
                        ? 0
                        : Convert.ToDecimal(r["note_moyenne"])
                };

                liste.Add(statistique);
            }

            return liste;
        }

        // Méthode qui retourne l'activité ayant le plus de séances
        public async Task<string> activiteAvecPlusDeSeances()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT CONCAT(Activite.nom, ' (', COUNT(Seance.id), ' séances)')
        FROM Activite
        LEFT JOIN Seance
            ON Activite.nom = Seance.nom_activite
        GROUP BY Activite.nom
        ORDER BY COUNT(Seance.id) DESC, Activite.nom
        LIMIT 1";

            await con.OpenAsync();

            object resultat = await commande.ExecuteScalarAsync();

            if (resultat != null && resultat != DBNull.Value)
                return resultat.ToString();

            return "Aucune activité";
        }

        // Méthode qui charge le prix moyen par activité pour chaque participant
        public async Task<ObservableCollection<PrixMoyenActiviteParticipant>> chargerPrixMoyenActivites()
        {
            ObservableCollection<PrixMoyenActiviteParticipant> liste =
                new ObservableCollection<PrixMoyenActiviteParticipant>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT *
        FROM vue_prix_moyen_activite_participant
        ORDER BY nom_activite, nom_adherent";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                PrixMoyenActiviteParticipant prix =
                    new PrixMoyenActiviteParticipant
                    {
                        NomActivite = r.GetString("nom_activite"),
                        NumeroAdherent = r.GetString("numero_adherent"),
                        Prenom = r.GetString("prenom"),
                        NomAdherent = r.GetString("nom_adherent"),
                        PrixMoyen = Convert.ToDecimal(r["prix_moyen"])
                    };

                liste.Add(prix);
            }

            return liste;
        }


        // Méthode qui retourne la moyenne générale des appréciations
        public async Task<decimal> chargerMoyenneGenerale()
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT moyenne_generale
        FROM vue_moyenne_generale_notes";

            await con.OpenAsync();

            object resultat = await commande.ExecuteScalarAsync();

            if (resultat != null && resultat != DBNull.Value)
                return Convert.ToDecimal(resultat);

            return 0;
        }


        // Méthode qui charge la moyenne des participants par mois
        public async Task<ObservableCollection<MoyenneParticipantsMois>> chargerMoyenneParticipantsParMois()
        {
            ObservableCollection<MoyenneParticipantsMois> liste =
                new ObservableCollection<MoyenneParticipantsMois>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = @"
        SELECT annee, mois, moyenne_participants
        FROM vue_moyenne_participants_par_mois
        ORDER BY annee, mois";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                MoyenneParticipantsMois statistique =
                    new MoyenneParticipantsMois
                    {
                        Annee = Convert.ToInt32(r["annee"]),
                        Mois = Convert.ToInt32(r["mois"]),
                        MoyenneParticipants =
                            Convert.ToDecimal(r["moyenne_participants"])
                    };

                liste.Add(statistique);
            }

            return liste;
        }


        // Méthode qui récupère les administrateurs pour l'exportation CSV
        public async Task<List<string[]>> chargerAdministrateursExport()
        {
            List<string[]> administrateurs = new List<string[]>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"
        SELECT id_administrateur, nom_utilisateur
        FROM Administrateur
        ORDER BY nom_utilisateur";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                administrateurs.Add(new string[]
                {
            r["id_administrateur"].ToString(),
            r["nom_utilisateur"].ToString()
                });
            }

            return administrateurs;
        }


        // Méthode qui inscrit un adhérent à une séance
        public async Task inscrireAdherent(int idSeance, string numeroAdherent)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);

            await con.OpenAsync();

            using MySqlTransaction transaction = await con.BeginTransactionAsync();

            try
            {
                // Vérifier si l'adhérent est déjà inscrit à une séance de cette activité
                using MySqlCommand verification = new MySqlCommand();

                verification.Connection = con;
                verification.Transaction = transaction;

                verification.CommandText = @"
            SELECT COUNT(*)
            FROM Inscription i
            INNER JOIN Seance s
                ON i.seance_id = s.id
            INNER JOIN Seance seanceChoisie
                ON seanceChoisie.id = @idSeance
            WHERE i.numero_adherent = @numero
            AND s.nom_activite = seanceChoisie.nom_activite";

                verification.Parameters.AddWithValue("@idSeance", idSeance);
                verification.Parameters.AddWithValue("@numero", numeroAdherent);

                int dejaInscrit = Convert.ToInt32(
                    await verification.ExecuteScalarAsync());

                if (dejaInscrit > 0)
                {
                    throw new Exception(
                        "Vous êtes déjà inscrit à une séance de cette activité.");
                }

                // Ajouter l'inscription
                using MySqlCommand commande = new MySqlCommand();

                commande.Connection = con;
                commande.Transaction = transaction;

                commande.CommandText = @"
            INSERT INTO Inscription (seance_id, numero_adherent)
            VALUES (@idSeance, @numero)";

                commande.Parameters.AddWithValue("@idSeance", idSeance);
                commande.Parameters.AddWithValue("@numero", numeroAdherent);

                await commande.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }


        // Méthode qui retire un adhérent d'une séance
        public async Task supprimerInscription(int idSeance, string numeroAdherent)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"
        DELETE FROM Inscription
        WHERE seance_id = @idSeance
        AND numero_adherent = @numero";

            commande.Parameters.AddWithValue("@idSeance", idSeance);
            commande.Parameters.AddWithValue("@numero", numeroAdherent);

            await con.OpenAsync();

            await commande.ExecuteNonQueryAsync();
        }


        // Méthode qui permet à un adhérent de noter une activité à laquelle il participe
        public async Task noterActivite(string numeroAdherent, string nomActivite, int note)
        {
            if (note < 1 || note > 5)
                throw new Exception("La note doit être comprise entre 1 et 5.");

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            // Vérifier que l'adhérent est inscrit à une séance de cette activité
            commande.CommandText = @"
        SELECT COUNT(*)
        FROM Inscription i
        INNER JOIN Seance s
            ON i.seance_id = s.id
        WHERE i.numero_adherent = @numero
        AND s.nom_activite = @nomActivite";

            commande.Parameters.AddWithValue("@numero", numeroAdherent);
            commande.Parameters.AddWithValue("@nomActivite", nomActivite);

            await con.OpenAsync();

            int inscriptionExiste = Convert.ToInt32(
                await commande.ExecuteScalarAsync());

            if (inscriptionExiste == 0)
                throw new Exception(
                    "Vous devez être inscrit à cette activité pour pouvoir la noter.");

            // Enregistrer la note de l'adhérent
            commande.Parameters.Clear();

            commande.CommandText = @"
        UPDATE Inscription i
        INNER JOIN Seance s
            ON i.seance_id = s.id
        SET i.note_du_client = @note
        WHERE i.numero_adherent = @numero
        AND s.nom_activite = @nomActivite";

            commande.Parameters.AddWithValue("@note", note);
            commande.Parameters.AddWithValue("@numero", numeroAdherent);
            commande.Parameters.AddWithValue("@nomActivite", nomActivite);

            await commande.ExecuteNonQueryAsync();
        }


        // Méthode qui ajoute un nouvel administrateur dans la base de données
        public async Task<bool> ajouterAdministrateur(string nomUtilisateur, string motDePasse)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            await con.OpenAsync();

            using MySqlCommand verification = new MySqlCommand(
                "SELECT COUNT(*) FROM Administrateur WHERE nom_utilisateur = @nom",
                con);

            verification.Parameters.AddWithValue("@nom", nomUtilisateur);

            int existe = Convert.ToInt32(await verification.ExecuteScalarAsync());

            if (existe > 0)
                return false;

            using MySqlCommand commande = new MySqlCommand(
                @"INSERT INTO Administrateur (nom_utilisateur, mot_de_passe)
          VALUES (@nom, @motDePasse)",
                con);

            commande.Parameters.AddWithValue("@nom", nomUtilisateur);
            commande.Parameters.AddWithValue("@motDePasse", motDePasse);

            await commande.ExecuteNonQueryAsync();

            return true;
        }

    }
}
