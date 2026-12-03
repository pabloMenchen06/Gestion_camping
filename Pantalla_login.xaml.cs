using Gestion_camping;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Gestion_camping {
    public partial class Pantalla_login : Window {
        private string usuarioValido1 = "admin_recepcion";
        private string usuarioValido2 = "admin";
        private string passwordValida = "1234";

        public Pantalla_login() {
            InitializeComponent();
            txtUsuario.Focus();
        }

        private void txtUsuario_KeyDown(object sender, KeyEventArgs e) {
            if (e.Key == Key.Return) {
                passContrasena.Focus();
            }
        }

        private void passContrasena_KeyDown(object sender, KeyEventArgs e) {
            if (e.Key == Key.Return) {
                ValidarAcceso();
            }
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e) {
            ValidarAcceso();
        }

        private void ValidarAcceso() {
            string user = txtUsuario.Text.Trim();
            string pass = passContrasena.Password;

            bool usuarioOk = (user == usuarioValido1 || user == usuarioValido2);
            bool passOk = (pass == passwordValida);

            txtUsuario.BorderBrush = usuarioOk ? Brushes.Green : Brushes.Red;
            passContrasena.BorderBrush = passOk ? Brushes.Green : Brushes.Red;

            if (usuarioOk && passOk) {

                Ventana_inicio principal = new Ventana_inicio();
                principal.Show();
                this.Close();
            } else {

                MessageBox.Show("Inicio de sesión incorrecto", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                passContrasena.Clear();
                txtUsuario.Focus();
                txtUsuario.SelectAll();
            }
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e) {
            Application.Current.Shutdown();
        }
    }
}