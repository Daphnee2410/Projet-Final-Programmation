using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using CentreLoisirs.Models;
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

        // Methode qui ajoute un adherent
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

        // Liste qui contient toutes les activites
        public ObservableCollection<Activite> ListeActivites { get; set; } = new ObservableCollection<Activite>();

        // Methode qui charge toutes les activites avec leur categorie et leur note moyenne
        public async Task chargerActivites()
        {
            List<Activite> tempListe = new List<Activite>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"
    SELECT Activite.*,
           Categorie.nom AS nom_categorie,
           AVG(Inscription.note_du_client) AS note_moyenne
    FROM Activite
    INNER JOIN Categorie
        ON Activite.id_categorie = Categorie.id_categorie
    LEFT JOIN Seance
        ON Activite.nom = Seance.nom_activite
    LEFT JOIN Inscription
        ON Seance.id = Inscription.seance_id
    GROUP BY Activite.id_activite,
             Activite.nom,
             Activite.image_url,
             Activite.cout_organisation,
             Activite.prix_vente,
             Activite.id_categorie,
             Categorie.nom
    ORDER BY Activite.nom";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                Activite activite = new Activite();

                activite.IdActivite = r.GetInt32("id_activite");
                activite.Nom = r.GetString("nom");

                if (r["image_url"] == DBNull.Value)
                    activite.ImageUrl = "";
                else
                    activite.ImageUrl = r.GetString("image_url");

                activite.CoutOrganisation = r.GetDecimal("cout_organisation");
                activite.PrixVente = r.GetDecimal("prix_vente");
                activite.IdCategorie = r.GetInt32("id_categorie");
                activite.NomCategorie = r.GetString("nom_categorie");

                if (r["note_moyenne"] == DBNull.Value)
                    activite.NoteMoyenne = 0;
                else
                    activite.NoteMoyenne = r.GetDecimal("note_moyenne");

                tempListe.Add(activite);
            }

            ListeActivites.Clear();

            foreach (Activite activite in tempListe)
                ListeActivites.Add(activite);
        }

        // Methode qui ajoute une activite
        public async Task ajouterActivite(string nom, string imageUrl, decimal coutOrganisation, decimal prixVente, int idCategorie)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "INSERT INTO Activite (nom, image_url, cout_organisation, prix_vente, id_categorie) VALUES (@nom, @imageUrl, @coutOrganisation, @prixVente, @idCategorie)";

            commande.Parameters.AddWithValue("@nom", nom);

            if (string.IsNullOrWhiteSpace(imageUrl))
                commande.Parameters.AddWithValue("@imageUrl", DBNull.Value);
            else
                commande.Parameters.AddWithValue("@imageUrl", imageUrl);

            commande.Parameters.AddWithValue("@coutOrganisation", coutOrganisation);
            commande.Parameters.AddWithValue("@prixVente", prixVente);
            commande.Parameters.AddWithValue("@idCategorie", idCategorie);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerActivites();
        }

        // Methode qui modifie une activite
        public async Task modifierActivite(int idActivite, string nom, string imageUrl, decimal coutOrganisation, decimal prixVente, int idCategorie)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "UPDATE Activite SET nom = @nom, image_url = @imageUrl, cout_organisation = @coutOrganisation, prix_vente = @prixVente, id_categorie = @idCategorie WHERE id_activite = @id";

            commande.Parameters.AddWithValue("@id", idActivite);
            commande.Parameters.AddWithValue("@nom", nom);

            if (string.IsNullOrWhiteSpace(imageUrl))
                commande.Parameters.AddWithValue("@imageUrl", DBNull.Value);
            else
                commande.Parameters.AddWithValue("@imageUrl", imageUrl);

            commande.Parameters.AddWithValue("@coutOrganisation", coutOrganisation);
            commande.Parameters.AddWithValue("@prixVente", prixVente);
            commande.Parameters.AddWithValue("@idCategorie", idCategorie);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerActivites();
        }

        // Methode qui supprime une activite
        public async Task supprimerActivite(int id)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "DELETE FROM Activite WHERE id_activite = @id";
            commande.Parameters.AddWithValue("@id", id);

            await con.OpenAsync();

            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
            {
                Activite activite = ListeActivites.FirstOrDefault(a => a.IdActivite == id);

                if (activite != null)
                    ListeActivites.Remove(activite);
            }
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



        // Méthode qui charge toutes les séances
        public async Task chargerSeances()
        {
            List<Seance> tempListe = new List<Seance>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = "SELECT * FROM Seance ORDER BY date, heure";

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                DateTime date = r.GetDateTime("date");
                TimeSpan heure = TimeSpan.Parse(r["heure"].ToString());
                int duree = r.GetInt32("duree_minutes");
                int placesMax = r.GetInt32("nb_place_max");
                int participants = r.GetInt32("nb_place_occupe");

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


        // Methode qui ajoute une seance
        public async Task ajouterSeance(int idActivite, DateTime dateHeureDebut, DateTime dateHeureFin, int placesMax)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "INSERT INTO Seance (id_activite, date_heure_debut, date_heure_fin, places_max, places_disponibles) VALUES (@idActivite, @debut, @fin, @placesMax, @placesMax)";

            commande.Parameters.AddWithValue("@idActivite", idActivite);
            commande.Parameters.AddWithValue("@debut", dateHeureDebut);
            commande.Parameters.AddWithValue("@fin", dateHeureFin);
            commande.Parameters.AddWithValue("@placesMax", placesMax);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerSeances();
        }

        // Methode qui modifie une seance
        public async Task modifierSeance(int idSeance, int idActivite, DateTime dateHeureDebut, DateTime dateHeureFin, int placesMax)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"UPDATE Seance
                                     SET id_activite = @idActivite,
                                         date_heure_debut = @debut,
                                         date_heure_fin = @fin,
                                         places_disponibles = @placesMax - (places_max - places_disponibles),
                                         places_max = @placesMax
                                     WHERE id_seance = @id";

            commande.Parameters.AddWithValue("@id", idSeance);
            commande.Parameters.AddWithValue("@idActivite", idActivite);
            commande.Parameters.AddWithValue("@debut", dateHeureDebut);
            commande.Parameters.AddWithValue("@fin", dateHeureFin);
            commande.Parameters.AddWithValue("@placesMax", placesMax);

            await con.OpenAsync();
            await commande.ExecuteNonQueryAsync();

            await chargerSeances();
        }

        // Methode qui supprime une seance
        public async Task supprimerSeance(int idSeance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "DELETE FROM Seance WHERE id_seance = @id";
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
    }
}
