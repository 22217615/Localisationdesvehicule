using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace localisationdesvehicule
{
    public partial class MainForm : Form
    {
        // Timer pour simuler le mouvement
        private Timer simulationTimer;

        // Marqueur du véhicule
        private GMapMarker vehiculeMarker;

        // Couche contenant le véhicule
        private GMapOverlay vehiculeOverlay;
        // initialiser le movement random
        private double directionLat = 0.0002;
        private double directionLng = 0.00015;
        private List<GMapMarker> vehicules = new List<GMapMarker>();
        private List<double> directionsLat = new List<double>();
        private List<double> directionsLng = new List<double>();
        private Random rand = new Random();
        private string connectionString =
    @"Server=(localdb)\ProjectModels;Database=VehicleDB;Trusted_Connection=True;";


        public MainForm()
        {
            InitializeComponent();

            // Initialisation du timer
            simulationTimer = new Timer();

            // Intervalle = 1 seconde
            simulationTimer.Interval = 500;

            // connexion du Tick
            simulationTimer.Tick += SimulationTimer_Tick;
            // Connection string
        }

      
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Initialisation GMap
            GMaps.Instance.Mode = AccessMode.ServerAndCache;

            // Provider Google Maps
            gmap.MapProvider = GoogleMapProvider.Instance;

            // Position initiale (Paris)
            PointLatLng positionInitiale = new PointLatLng(48.8566, 2.3522);

            gmap.Position = positionInitiale;

            // Configuration zoom
            gmap.MinZoom = 2;
            gmap.MaxZoom = 18;
            gmap.Zoom = 12;
            gmap.ShowCenter = false;

            // Création de la couche
            vehiculeOverlay = new GMapOverlay("vehicules");

            // RED vehicle
            vehiculeMarker = new GMarkerGoogle(
                new PointLatLng(48.8576, 2.3532),
                GMarkerGoogleType.red_dot
            );

            vehiculeOverlay.Markers.Add(vehiculeMarker);
            vehicules.Add(vehiculeMarker);

            directionsLat.Add(0.0002);
            directionsLng.Add(0.0001);


            // BLUE vehicle
            GMapMarker vehiculeBleu = new GMarkerGoogle(
                new PointLatLng(48.8556, 2.3512),
                GMarkerGoogleType.blue_dot
            );

            vehiculeOverlay.Markers.Add(vehiculeBleu);
            vehicules.Add(vehiculeBleu);

            directionsLat.Add(-0.00015);
            directionsLng.Add(0.00012);


            // GREEN vehicle
            GMapMarker vehiculeVert = new GMarkerGoogle(
                new PointLatLng(48.8586, 2.3492),
                GMarkerGoogleType.green_dot
            );

            vehiculeOverlay.Markers.Add(vehiculeVert);
            vehicules.Add(vehiculeVert);

            directionsLat.Add(0.0001);
            directionsLng.Add(-0.00018);


            // Ajouter la couche à la carte  ← THIS LINE IS MISSING
            gmap.Overlays.Add(vehiculeOverlay);
        }



        // Méthode appelée à chaque tick du timer
        private void SimulationTimer_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < vehicules.Count; i++)
            {
                // safety check
                if (i >= directionsLat.Count || i >= directionsLng.Count)
                    continue;

                var vehicule = vehicules[i];

                double lat = vehicule.Position.Lat;
                double lng = vehicule.Position.Lng;

                // random direction change
                directionsLat[i] += (rand.NextDouble() - 0.5) * 0.00005;
                directionsLng[i] += (rand.NextDouble() - 0.5) * 0.00005;

                // limit MAX speed
                double maxSpeed = 0.0003;
                directionsLat[i] = Math.Max(Math.Min(directionsLat[i], maxSpeed), -maxSpeed);
                directionsLng[i] = Math.Max(Math.Min(directionsLng[i], maxSpeed), -maxSpeed);

                // ensure MIN speed (prevents oscillation)
                double minSpeed = 0.00005;

                if (Math.Abs(directionsLat[i]) < minSpeed)
                    directionsLat[i] = (directionsLat[i] >= 0 ? minSpeed : -minSpeed);

                if (Math.Abs(directionsLng[i]) < minSpeed)
                    directionsLng[i] = (directionsLng[i] >= 0 ? minSpeed : -minSpeed);

                // move vehicle

                lat += directionsLat[i];
                lng += directionsLng[i];

                vehicule.Position = new PointLatLng(lat, lng);
                SaveVehiclePosition("Vehicule_" + i, lat, lng);
            }

            if (vehicules.Count > 0)
            {
                gmap.Position = vehicules[0].Position;
            }
            labelStatut.Text = $"Statut : {vehicules.Count} véhicules en mouvement";
        }




        private void buttonDemarrer_Click(object sender, EventArgs e)
        {
         
            simulationTimer.Start();

            // mettre à jour le statut
            labelStatut.Text = "Statut : Simulation en cours";

        }

        private void buttonArreter_Click(object sender, EventArgs e)
        {
            simulationTimer.Stop();

            // mettre à jour le statut
            labelStatut.Text = "Statut : Simulation arrêtée";
        }

        private void SaveVehiclePosition(string vehiculeName, double latitude, double longitude)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO VehiculePositions
                        (VehiculeName, Latitude, Longitude, Timestamp)
                        VALUES (@name, @lat, @lng, @time)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", vehiculeName);
                    cmd.Parameters.AddWithValue("@lat", latitude);
                    cmd.Parameters.AddWithValue("@lng", longitude);
                    cmd.Parameters.AddWithValue("@time", DateTime.Now);

                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}
