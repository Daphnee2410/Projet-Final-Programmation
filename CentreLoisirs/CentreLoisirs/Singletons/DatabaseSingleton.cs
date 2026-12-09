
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

        // Retourne l'instance du singleton
        public static DatabaseSingleton getInstance()
        {
            if (instance == null)
                instance = new DatabaseSingleton();

            return instance;
        }

        // Retourne la liste des adherents
        public ObservableCollection<Adherent> ListeAdherents => listeAdherents;

        // Charge la liste avec tous les adherents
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
                string numeroIdentification = r.GetString("numero_identification");
                string nom = r.GetString("nom");
                string prenom = r.GetString("prenom");
                string adresse = r.GetString("adresse");
                DateTime dateNaissance = r.GetDateTime("date_naissance");
                int age = r.GetInt32("age");

                Adherent adherent = new Adherent
                {
                    NumeroIdentification = numeroIdentification,
                    Nom = nom,
                    Prenom = prenom,
                    Adresse = adresse,
                    DateNaissance = dateNaissance,
                    Age = age
                };

                tempListe.Add(adherent);
            }

            listeAdherents.Clear();

            foreach (Adherent adherent in tempListe)
                listeAdherents.Add(adherent);
        }

        // Retourne le nombre d'adherents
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

        // Ajoute un adherent
        public async Task ajouterAdherent(string nom, string prenom, string adresse, DateTime dateNaissance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "INSERT INTO adherent (numero_identification, nom, prenom, adresse, date_naissance) VALUES ('', @nom, @prenom, @adresse, @dateNaissance)";

            commande.Parameters.AddWithValue("@nom", nom);
            commande.Parameters.AddWithValue("@prenom", prenom);
            commande.Parameters.AddWithValue("@adresse", adresse);
            commande.Parameters.AddWithValue("@dateNaissance", dateNaissance);

            await con.OpenAsync();

            int i = await commande.ExecuteNonQueryAsync();

            if (i > 0)
                await chargerAdherents();
        }

        // Modifie un adherent
        public async Task modifierAdherent(string numeroIdentification, string nom, string prenom, string adresse, DateTime dateNaissance)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "UPDATE adherent SET nom=@nom, prenom=@prenom, adresse=@adresse, date_naissance=@dateNaissance WHERE numero_identification=@numero";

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

        // Supprime un adherent
        public async Task supprimerAdherent(string numeroIdentification)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = "DELETE FROM adherent WHERE numero_identification = @numero";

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

        // Recherche un adherent en fonction de son nom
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
                    NumeroIdentification = r.GetString("numero_identification"),
                    Nom = r.GetString("nom"),
                    Prenom = r.GetString("prenom"),
                    Adresse = r.GetString("adresse"),
                    DateNaissance = r.GetDateTime("date_naissance"),
                    Age = r.GetInt32("age")
                };

                tempListe.Add(adherent);
            }

            listeAdherents.Clear();

            foreach (Adherent adherent in tempListe)
                listeAdherents.Add(adherent);
        }

        // Charge les activites auxquelles un adherent a participe
        public async Task chargerActivitesAdherent(string numeroIdentification, List<string> listeActivites)
        {
            listeActivites.Clear();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;

            commande.CommandText = "SELECT DISTINCT Activite.nom " +
                                   "FROM Inscription " +
                                   "INNER JOIN Seance ON Inscription.id_seance = Seance.id_seance " +
                                   "INNER JOIN Activite ON Seance.id_activite = Activite.id_activite " +
                                   "WHERE Inscription.numero_identification = @numero";

            commande.Parameters.AddWithValue("@numero", numeroIdentification);

            await con.OpenAsync();

            using var r = await commande.ExecuteReaderAsync();

            while (await r.ReadAsync())
            {
                string nomActivite = r.GetString("nom");
                listeActivites.Add(nomActivite);
            }
        }
        // Chaarger toutes les activites
        public ObservableCollection<Activite> ListeActivites { get; set; } = new ObservableCollection<Activite>();


        public async Task chargerActivites()
        {
            List<Activite> tempListe = new List<Activite>();

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();

            commande.Connection = con;
            commande.CommandText = @"
                                    SELECT 
                                        Activite.*,
                                        Categorie.nom AS nom_categorie,
                                        AVG(Inscription.note) AS note_moyenne
                                    FROM Activite
                                    INNER JOIN Categorie
                                        ON Activite.id_categorie = Categorie.id_categorie
                                    LEFT JOIN Seance
                                        ON Activite.id_activite = Seance.id_activite
                                    LEFT JOIN Inscription
                                        ON Seance.id_seance = Inscription.id_seance
                                    GROUP BY 
                                        Activite.id_activite,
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
                {
                    activite.ImageUrl = "";
                }
                else
                {
                    activite.ImageUrl = r.GetString("image_url");
                }

                activite.CoutOrganisation = r.GetDecimal("cout_organisation");
                activite.PrixVente = r.GetDecimal("prix_vente");
                activite.IdCategorie = r.GetInt32("id_categorie");
                activite.NomCategorie = r.GetString("nom_categorie");

                if (r["note_moyenne"] == DBNull.Value)
                {
                    activite.NoteMoyenne = 0;
                }
                else
                {
                    activite.NoteMoyenne = r.GetDecimal("note_moyenne");
                }

                tempListe.Add(activite);
            }

            ListeActivites.Clear();

            foreach (Activite activite in tempListe)
            {
                ListeActivites.Add(activite);
            }
        }


        // Ajouter une activite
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

        // Modifier une activite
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

        // Supprimer une activite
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


        // Charger toutes les categories
        public ObservableCollection<Categorie> ListeCategories { get; set; } = new ObservableCollection<Categorie>();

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
                Categorie categorie = new Categorie();

                categorie.IdCategorie = r.GetInt32("id_categorie");
                categorie.Nom = r.GetString("nom");

                tempListe.Add(categorie);
            }

            ListeCategories.Clear();

            foreach (Categorie categorie in tempListe)
            {
                ListeCategories.Add(categorie);
            }
        }
        // Ajouter une categorie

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

        // Modifier une categorie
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

        // Supprimer une categorie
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
                Administrateur administrateur = new Administrateur();

                administrateur.IdAdministrateur = r.GetInt32("id_adminidtrateur");
                administrateur.NomUtilisateur = r.GetString("nom_utilisateur");
                administrateur.MotDePasse = r.GetString("mot_de_passe");

                return administrateur;
            }

            return null;
        }

    }
}
