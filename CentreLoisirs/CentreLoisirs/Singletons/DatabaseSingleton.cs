using CentreLoisirs.Models;
using Microsoft.WindowsAppSDK.Runtime.Packages;
using MySql.Data;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace CentreLoisirs.Singletons
{
    internal class DatabaseSingleton
    {

        string connectionString;
        ObservableCollection<Adherent> listeAdherents;

        static DatabaseSingleton instance = null;
        private DatabaseSingleton()
        {
            connectionString = "Server=cours.cegep3r.info;" +
                               "Port=3306;" +
                               "Database=a2026_420335-345ri_eq11;" +
                               "Uid=2463261;" +
                               "Pwd=2463261;";


            listeAdherents = new ObservableCollection<Adherent>();
        }

        //retourne l’instance du singleton
        public static DatabaseSingleton getInstance()
        {
            if (instance == null)
                instance = new DatabaseSingleton();

            return instance;
        }

        //Propriété qui retourne la liste des clients
        public ObservableCollection<Adherent> ListeAdherents => listeAdherents;

        public async Task chargerClients() //charge la liste avec tous les clients
        {
            List<Client> tempListe = new List<Client>(); //Liste temporaire pour recueillir les données

            using MySqlConnection con = new MySqlConnection(connectionString);
            using MySqlCommand commande = new MySqlCommand();
            commande.Connection = con;
            commande.CommandText = "Select * from client";
            await con.OpenAsync();
            using var r = await commande.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                int id = r.GetInt32("id");
                string nom = r.GetString("nom");
                string prenom = r.GetString("prenom");
                string email = r.GetString("email");
                int age = r.GetInt32("age");
                Client client = new Client { Id = id, Nom = nom, Prenom = prenom, Email = email, Age = age };

                tempListe.Add(client);
            }

            listeClients.Clear(); //permet de vider la liste avant de la recharger

            foreach (Client client in tempListe)
            {
                listeClients.Add(client);
            }
        }
    }
}
