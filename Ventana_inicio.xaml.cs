using System;
using System.Collections.Generic;
using System.Windows;

namespace Gestion_camping {
    public partial class Ventana_inicio : Window {
        private string usuarioActual = "Empleado1";

        public Ventana_inicio() {
            InitializeComponent();
            CargarResumenHoy();
        }

        public Ventana_inicio(string nombreUsuario) : this() {
            usuarioActual = nombreUsuario;
            txtUsuarioConectado.Text = nombreUsuario;
            txtFechaAcceso.Text = "Último acceso: " + DateTime.Now.ToString("dd/MM/yyyy - HH:mm") + "h";
        }

        private void AbrirGestionEnPestana(int indicePestana) {
            Ventana_gestion gestion = new Ventana_gestion(usuarioActual, indicePestana);
            gestion.Show();
            this.Close();
        }

        private void MenuInicio_Alojamientos_Click(object sender, RoutedEventArgs e) { AbrirGestionEnPestana(0); }
        private void MenuInicio_Reservas_Click(object sender, RoutedEventArgs e) { AbrirGestionEnPestana(1); }
        private void MenuInicio_Empleados_Click(object sender, RoutedEventArgs e) { AbrirGestionEnPestana(2); }
        private void MenuInicio_Actividades_Click(object sender, RoutedEventArgs e) { AbrirGestionEnPestana(3); }

        private void CargarResumenHoy() {
            dgResumenLlegadas.ItemsSource = new List<object>
            {
                new { Cliente = "Urko Pérez", Alojamiento = "Bungalow 3", Hora = "16:00" },
                new { Cliente = "María Gómez", Alojamiento = "Parcela A12", Hora = "18:30" },
                new { Cliente = "Luis Sánchez", Alojamiento = "Bungalow 1", Hora = "19:00" }
            };

            dgResumenActividades.ItemsSource = new List<object>
            {
                new { Hora = "10:00", Actividad = "Ruta Senderismo", Publico = "Adultos", Monitor = "Marcos P.", Plazas = "15/20", Lugar = "Recepción" },
                new { Hora = "12:00", Actividad = "Taller Naturaleza", Publico = "Niños", Monitor = "Ana M.", Plazas = "10/10 (Lleno)", Lugar = "Sala Multiusos" },
                new { Hora = "18:00", Actividad = "Torneo Fútbol Sala", Publico = "Todos", Monitor = "Pablo M.", Plazas = "12/20", Lugar = "Pista Deportiva" }
            };
        }

        private void btnAyuda_Click(object sender, RoutedEventArgs e) {
            MessageBox.Show(
                "Camping Las Lagunas - Panel de Resumen\n\n" +
                "• Selecciona cualquier sección del menú lateral izquierdo para acceder a su gestión completa.",
                "Ayuda del Sistema", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e) {
            if (MessageBox.Show("¿Seguro que deseas cerrar sesión?", "Salir", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes) {
                Pantalla_login login = new Pantalla_login();
                login.Show();
                this.Close();
            }
        }
    }
}