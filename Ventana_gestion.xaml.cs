using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Gestion_camping.Dominio;

namespace Gestion_camping {
    public partial class Ventana_gestion : Window {
        private string usuarioActual = "Empleado1";

        private ObservableCollection<Empleado> listaEmpleados = new ObservableCollection<Empleado>();
        private bool esNuevoEmpleado = false;

        private ObservableCollection<Reserva> listaReservas = new ObservableCollection<Reserva>();
        private bool esNuevaReserva = false;

        private ObservableCollection<Actividad> listaActividades = new ObservableCollection<Actividad>();
        private bool esNuevaActividad = false;

        public Ventana_gestion() {
            InitializeComponent();
            CargarReservasIniciales();
            CargarEmpleadosIniciales();
            CargarActividadesIniciales();
        }

        public Ventana_gestion(string nombreUsuario, int indicePestana) : this() {
            usuarioActual = nombreUsuario;
            txtUsuarioConectado.Text = nombreUsuario;
            txtFechaAcceso.Text = "Último acceso: " + DateTime.Now.ToString("dd/MM/yyyy - HH:mm") + "h";
            tcPestanas.SelectedIndex = indicePestana;
        }

        private void VolverAInicio_Click(object sender, RoutedEventArgs e) {
            Ventana_inicio inicio = new Ventana_inicio(usuarioActual);
            inicio.Show();
            this.Close();
        }

        private void LogoInicio_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) {
            VolverAInicio_Click(sender, e);
        }

        private void btnAyuda_Click(object sender, RoutedEventArgs e) {
            MessageBox.Show(
                "Camping Las Lagunas - Panel de Gestión\n\n" +
                "• Pulsa '🏠 Inicio' o el logo superior izquierdo para volver al resumen diario.\n" +
                "• Selecciona un registro en la lista izquierda para consultar o modificar sus datos.\n" +
                "• Los campos marcados con (*) son obligatorios.",
                "Ayuda del Sistema", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e) {
            if (MessageBox.Show("¿Seguro que deseas cerrar sesión?", "Salir", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes) {
                Pantalla_login login = new Pantalla_login();
                login.Show();
                this.Close();
            }
        }

        // ================= GESTIÓN DE RESERVAS Y ESTANCIAS (PESTAÑA 2) =================
        private void CargarReservasIniciales() {
            string rutaFichero = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos", "Reservas.txt");

            if (File.Exists(rutaFichero)) {
                foreach (string linea in File.ReadAllLines(rutaFichero)) {
                    if (string.IsNullOrWhiteSpace(linea)) continue;
                    string[] p = linea.Split(';');
                    if (p.Length >= 12) {
                        DateTime.TryParse(p[5], out DateTime entrada);
                        DateTime.TryParse(p[6], out DateTime salida);
                        int.TryParse(p[7], out int adultos);
                        int.TryParse(p[8], out int ninos);
                        double.TryParse(p[10], NumberStyles.Any, CultureInfo.InvariantCulture, out double importe);

                        listaReservas.Add(new Reserva {
                            Id = p[0],
                            ClienteNombre = p[1],
                            ClienteDni = p[2],
                            ClienteTelefono = p[3],
                            Alojamiento = p[4],
                            FechaEntrada = entrada == DateTime.MinValue ? DateTime.Today : entrada,
                            FechaSalida = salida == DateTime.MinValue ? DateTime.Today.AddDays(2) : salida,
                            Adultos = adultos,
                            Ninos = ninos,
                            Estado = p[9],
                            ImporteTotal = importe,
                            Observaciones = p[11].Replace("|", "\n")
                        });
                    }
                }
            }

            dgReservas.ItemsSource = listaReservas;
            if (listaReservas.Count > 0) dgReservas.SelectedIndex = 0;
        }

        private void dgReservas_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            Reserva res = dgReservas.SelectedItem as Reserva;
            if (res != null) {
                esNuevaReserva = false;
                gbFichaReserva.Header = "Detalle de Reserva Seleccionada: " + res.Id;
                btnEliminarReserva.Content = "🗑️ Eliminar " + res.Id;
                btnEliminarReserva.IsEnabled = true;

                txtResClienteNombre.Text = res.ClienteNombre;
                txtResClienteDni.Text = res.ClienteDni;
                txtResClienteTelefono.Text = res.ClienteTelefono;
                cbResAlojamiento.Text = res.Alojamiento;
                dpResEntrada.SelectedDate = res.FechaEntrada;
                dpResSalida.SelectedDate = res.FechaSalida;
                txtResAdultos.Text = res.Adultos.ToString();
                txtResNinos.Text = res.Ninos.ToString();
                txtResImporte.Text = res.ImporteTotal.ToString("0.00", CultureInfo.InvariantCulture);
                txtResObservaciones.Text = res.Observaciones;

                foreach (ComboBoxItem item in cbResEstado.Items) {
                    if (item.Content.ToString() == res.Estado) {
                        cbResEstado.SelectedItem = item;
                        break;
                    }
                }

                ActualizarBotonCheckInOut(res.Estado);
            }
        }

        private void ActualizarBotonCheckInOut(string estado) {
            if (estado == "Confirmada") {
                btnCheckInOut.Content = "✅ Registrar Check-in";
                btnCheckInOut.IsEnabled = true;
            } else if (estado == "En curso (Check-in)") {
                btnCheckInOut.Content = "🏁 Registrar Check-out";
                btnCheckInOut.IsEnabled = true;
            } else {
                btnCheckInOut.Content = "Estancia Cerrada";
                btnCheckInOut.IsEnabled = false;
            }
        }

        private void FiltroReservas_Changed(object sender, EventArgs e) {
            if (dgReservas == null) return;

            string texto = txtBuscarReserva.Text.Trim().ToLower();
            string estadoSeleccionado = (cbFiltroEstadoReserva.SelectedItem as ComboBoxItem)?.Content.ToString();

            var filtradas = listaReservas.Where(r =>
                (string.IsNullOrEmpty(texto) ||
                 r.ClienteNombre.ToLower().Contains(texto) ||
                 r.Alojamiento.ToLower().Contains(texto) ||
                 r.Id.ToLower().Contains(texto)) &&
                (estadoSeleccionado == "Estado: Todos" || r.Estado == estadoSeleccionado)
            ).ToList();

            dgReservas.ItemsSource = filtradas;
        }

        private void btnNuevaReserva_Click(object sender, RoutedEventArgs e) {
            esNuevaReserva = true;
            dgReservas.SelectedItem = null;
            gbFichaReserva.Header = "Nueva Reserva";
            btnEliminarReserva.IsEnabled = false;
            btnCheckInOut.IsEnabled = false;

            txtResClienteNombre.Clear();
            txtResClienteDni.Clear();
            txtResClienteTelefono.Clear();
            cbResAlojamiento.SelectedIndex = 0;
            dpResEntrada.SelectedDate = DateTime.Today;
            dpResSalida.SelectedDate = DateTime.Today.AddDays(2);
            txtResAdultos.Text = "2";
            txtResNinos.Text = "0";
            cbResEstado.SelectedIndex = 0;
            txtResImporte.Text = "0.00";
            txtResObservaciones.Clear();
            txtResClienteNombre.Focus();
        }

        private void btnGuardarReserva_Click(object sender, RoutedEventArgs e) {
            if (string.IsNullOrWhiteSpace(txtResClienteNombre.Text) ||
                string.IsNullOrWhiteSpace(txtResClienteDni.Text) ||
                string.IsNullOrWhiteSpace(txtResClienteTelefono.Text) ||
                string.IsNullOrWhiteSpace(cbResAlojamiento.Text) ||
                dpResEntrada.SelectedDate == null ||
                dpResSalida.SelectedDate == null) {
                MessageBox.Show("Por favor, rellena todos los campos obligatorios (*).", "Campos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpResSalida.SelectedDate < dpResEntrada.SelectedDate) {
                MessageBox.Show("La fecha de salida no puede ser anterior a la de entrada.", "Fechas incorrectas", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int.TryParse(txtResAdultos.Text, out int adultos);
            int.TryParse(txtResNinos.Text, out int ninos);
            double.TryParse(txtResImporte.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double importe);
            string estado = (cbResEstado.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Confirmada";

            if (esNuevaReserva) {
                string nuevoId = "R-" + (listaReservas.Count + 1).ToString("D2");
                Reserva nueva = new Reserva {
                    Id = nuevoId,
                    ClienteNombre = txtResClienteNombre.Text.Trim(),
                    ClienteDni = txtResClienteDni.Text.Trim(),
                    ClienteTelefono = txtResClienteTelefono.Text.Trim(),
                    Alojamiento = cbResAlojamiento.Text.Trim(),
                    FechaEntrada = dpResEntrada.SelectedDate.Value,
                    FechaSalida = dpResSalida.SelectedDate.Value,
                    Adultos = adultos,
                    Ninos = ninos,
                    Estado = estado,
                    ImporteTotal = importe,
                    Observaciones = txtResObservaciones.Text
                };
                listaReservas.Add(nueva);
                dgReservas.ItemsSource = null;
                dgReservas.ItemsSource = listaReservas;
                dgReservas.SelectedItem = nueva;
                MessageBox.Show("Reserva " + nuevoId + " registrada correctamente.", "Guardado", MessageBoxButton.OK, MessageBoxImage.Information);
            } else {
                Reserva actual = dgReservas.SelectedItem as Reserva;
                if (actual != null) {
                    actual.ClienteNombre = txtResClienteNombre.Text.Trim();
                    actual.ClienteDni = txtResClienteDni.Text.Trim();
                    actual.ClienteTelefono = txtResClienteTelefono.Text.Trim();
                    actual.Alojamiento = cbResAlojamiento.Text.Trim();
                    actual.FechaEntrada = dpResEntrada.SelectedDate.Value;
                    actual.FechaSalida = dpResSalida.SelectedDate.Value;
                    actual.Adultos = adultos;
                    actual.Ninos = ninos;
                    actual.Estado = estado;
                    actual.ImporteTotal = importe;
                    actual.Observaciones = txtResObservaciones.Text;

                    dgReservas.Items.Refresh();
                    ActualizarBotonCheckInOut(actual.Estado);
                    MessageBox.Show("Cambios guardados en la reserva " + actual.Id + ".", "Guardado", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void btnCheckInOut_Click(object sender, RoutedEventArgs e) {
            Reserva actual = dgReservas.SelectedItem as Reserva;
            if (actual == null) return;

            if (actual.Estado == "Confirmada") {
                actual.Estado = "En curso (Check-in)";
                cbResEstado.SelectedIndex = 1;
                dgReservas.Items.Refresh();
                ActualizarBotonCheckInOut(actual.Estado);
                MessageBox.Show("Check-in registrado para " + actual.ClienteNombre + " (" + actual.Alojamiento + ").", "Check-in realizado", MessageBoxButton.OK, MessageBoxImage.Information);
            } else if (actual.Estado == "En curso (Check-in)") {
                actual.Estado = "Finalizada";
                cbResEstado.SelectedIndex = 2;
                dgReservas.Items.Refresh();
                ActualizarBotonCheckInOut(actual.Estado);
                MessageBox.Show("Check-out registrado. Estancia finalizada.", "Check-out realizado", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDescartarReserva_Click(object sender, RoutedEventArgs e) {
            if (dgReservas.SelectedItem != null) {
                dgReservas_SelectionChanged(null, null);
            } else if (listaReservas.Count > 0) {
                dgReservas.SelectedIndex = 0;
            }
        }

        private void btnEliminarReserva_Click(object sender, RoutedEventArgs e) {
            Reserva actual = dgReservas.SelectedItem as Reserva;
            if (actual == null) return;

            MessageBoxResult res = MessageBox.Show(
                "¿Está seguro de que desea eliminar la reserva (" + actual.Id + " - " + actual.ClienteNombre + ")?\nEsta acción no se puede deshacer.",
                "Confirmación de borrado",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (res == MessageBoxResult.Yes) {
                listaReservas.Remove(actual);
                dgReservas.ItemsSource = null;
                dgReservas.ItemsSource = listaReservas;
                if (listaReservas.Count > 0) dgReservas.SelectedIndex = 0;
            }
        }

        // ================= GESTIÓN DE EMPLEADOS (PESTAÑA 3) =================
        private void CargarEmpleadosIniciales() {
            string rutaFichero = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos", "Empleados.txt");

            if (File.Exists(rutaFichero)) {
                foreach (string linea in File.ReadAllLines(rutaFichero)) {
                    if (string.IsNullOrWhiteSpace(linea)) continue;
                    string[] p = linea.Split(';');
                    if (p.Length >= 9) {
                        listaEmpleados.Add(new Empleado {
                            Id = p[0], Nombre = p[1], Apellidos = p[2],
                            Telefono = p[3], Correo = p[4], Estado = p[5],
                            Idiomas = p[6].Replace("|", "\n"),
                            Formacion = p[7].Replace("|", "\n"),
                            Restricciones = p[8].Replace("|", "\n")
                        });
                    }
                }
            }

            dgEmpleados.ItemsSource = listaEmpleados;
            if (listaEmpleados.Count > 0) dgEmpleados.SelectedIndex = 0;
        }

        private void dgEmpleados_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            Empleado emp = dgEmpleados.SelectedItem as Empleado;
            if (emp != null) {
                esNuevoEmpleado = false;
                gbFichaEmpleado.Header = "Ficha de Empleado Seleccionado: " + emp.Id;
                btnEliminarEmpleado.Content = "🗑️ Eliminar " + emp.Id;
                btnEliminarEmpleado.IsEnabled = true;

                txtEmpNombre.Text = emp.Nombre;
                txtEmpApellidos.Text = emp.Apellidos;
                txtEmpTelefono.Text = emp.Telefono;
                txtEmpCorreo.Text = emp.Correo;
                cbEmpEstado.SelectedIndex = (emp.Estado == "Baja") ? 1 : 0;
                txtEmpIdiomas.Text = emp.Idiomas;
                txtEmpFormacion.Text = emp.Formacion;
                txtEmpRestricciones.Text = emp.Restricciones;
            }
        }

        private void FiltroEmpleados_Changed(object sender, EventArgs e) {
            if (dgEmpleados == null) return;

            string texto = txtBuscarEmpleado.Text.Trim().ToLower();
            string estadoSeleccionado = (cbFiltroEstadoEmpleado.SelectedItem as ComboBoxItem)?.Content.ToString();

            var filtrados = listaEmpleados.Where(emp =>
                (string.IsNullOrEmpty(texto) || emp.NombreCompleto.ToLower().Contains(texto) || emp.Id.ToLower().Contains(texto)) &&
                (estadoSeleccionado == "Estado: Todos" || emp.Estado == estadoSeleccionado)
            ).ToList();

            dgEmpleados.ItemsSource = filtrados;
        }

        private void btnNuevoEmpleado_Click(object sender, RoutedEventArgs e) {
            esNuevoEmpleado = true;
            dgEmpleados.SelectedItem = null;
            gbFichaEmpleado.Header = "Nuevo Empleado";
            btnEliminarEmpleado.IsEnabled = false;

            txtEmpNombre.Clear();
            txtEmpApellidos.Clear();
            txtEmpTelefono.Clear();
            txtEmpCorreo.Clear();
            cbEmpEstado.SelectedIndex = 0;
            txtEmpIdiomas.Clear();
            txtEmpFormacion.Clear();
            txtEmpRestricciones.Clear();
            txtEmpNombre.Focus();
        }

        private void btnGuardarEmpleado_Click(object sender, RoutedEventArgs e) {
            if (string.IsNullOrWhiteSpace(txtEmpNombre.Text) ||
                string.IsNullOrWhiteSpace(txtEmpApellidos.Text) ||
                string.IsNullOrWhiteSpace(txtEmpTelefono.Text)) {
                MessageBox.Show("Por favor, rellena todos los campos obligatorios (*).", "Campos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string estado = (cbEmpEstado.SelectedItem as ComboBoxItem).Content.ToString();

            if (esNuevoEmpleado) {
                string nuevoId = "E-" + (listaEmpleados.Count + 1).ToString("D2");
                Empleado nuevo = new Empleado {
                    Id = nuevoId,
                    Nombre = txtEmpNombre.Text.Trim(),
                    Apellidos = txtEmpApellidos.Text.Trim(),
                    Telefono = txtEmpTelefono.Text.Trim(),
                    Correo = txtEmpCorreo.Text.Trim(),
                    Estado = estado,
                    Idiomas = txtEmpIdiomas.Text,
                    Formacion = txtEmpFormacion.Text,
                    Restricciones = txtEmpRestricciones.Text
                };
                listaEmpleados.Add(nuevo);
                dgEmpleados.ItemsSource = null;
                dgEmpleados.ItemsSource = listaEmpleados;
                dgEmpleados.SelectedItem = nuevo;
                MessageBox.Show("Empleado " + nuevoId + " creado correctamente.", "Guardado", MessageBoxButton.OK, MessageBoxImage.Information);
            } else {
                Empleado actual = dgEmpleados.SelectedItem as Empleado;
                if (actual != null) {
                    actual.Nombre = txtEmpNombre.Text.Trim();
                    actual.Apellidos = txtEmpApellidos.Text.Trim();
                    actual.Telefono = txtEmpTelefono.Text.Trim();
                    actual.Correo = txtEmpCorreo.Text.Trim();
                    actual.Estado = estado;
                    actual.Idiomas = txtEmpIdiomas.Text;
                    actual.Formacion = txtEmpFormacion.Text;
                    actual.Restricciones = txtEmpRestricciones.Text;

                    dgEmpleados.Items.Refresh();
                    MessageBox.Show("Cambios guardados en " + actual.Id + ".", "Guardado", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void btnDescartarEmpleado_Click(object sender, RoutedEventArgs e) {
            if (dgEmpleados.SelectedItem != null) {
                dgEmpleados_SelectionChanged(null, null);
            } else if (listaEmpleados.Count > 0) {
                dgEmpleados.SelectedIndex = 0;
            }
        }

        private void btnEliminarEmpleado_Click(object sender, RoutedEventArgs e) {
            Empleado actual = dgEmpleados.SelectedItem as Empleado;
            if (actual == null) return;

            MessageBoxResult res = MessageBox.Show(
                "¿Está seguro de que desea eliminar este registro (" + actual.Id + " - " + actual.NombreCompleto + ")?\nEsta acción no se puede deshacer.",
                "Confirmación de borrado",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (res == MessageBoxResult.Yes) {
                listaEmpleados.Remove(actual);
                dgEmpleados.ItemsSource = null;
                dgEmpleados.ItemsSource = listaEmpleados;
                if (listaEmpleados.Count > 0) dgEmpleados.SelectedIndex = 0;
            }
        }

        // ================= GESTIÓN DE ACTIVIDADES DE VERANO (PESTAÑA 4) =================
        private void CargarActividadesIniciales() {
            string rutaFichero = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos", "Actividades.txt");

            if (File.Exists(rutaFichero)) {
                foreach (string linea in File.ReadAllLines(rutaFichero)) {
                    if (string.IsNullOrWhiteSpace(linea)) continue;
                    string[] p = linea.Split(';');
                    if (p.Length >= 12) {
                        int.TryParse(p[6], out int cupoMin);
                        int.TryParse(p[7], out int cupoMax);
                        double.TryParse(p[8], NumberStyles.Any, CultureInfo.InvariantCulture, out double pHora);
                        double.TryParse(p[9], NumberStyles.Any, CultureInfo.InvariantCulture, out double pMes);

                        listaActividades.Add(new Actividad {
                            Id = p[0],
                            Nombre = p[1],
                            Publico = p[2],
                            Monitor = p[3],
                            Horario = p[4],
                            Ubicacion = p[5],
                            CupoMin = cupoMin,
                            CupoMax = cupoMax,
                            PrecioHora = pHora,
                            PrecioMes = pMes,
                            Descripcion = p[10].Replace("|", "\n"),
                            Materiales = p[11].Replace("|", "\n")
                        });
                    }
                }
            }

            dgActividades.ItemsSource = listaActividades;
            if (listaActividades.Count > 0) dgActividades.SelectedIndex = 0;
        }

        private void dgActividades_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            Actividad act = dgActividades.SelectedItem as Actividad;
            if (act != null) {
                esNuevaActividad = false;
                gbFichaActividad.Header = "Ficha de actividad seleccionada: " + act.Id;
                btnEliminarActividad.Content = "🗑️ Eliminar " + act.Id;
                btnEliminarActividad.IsEnabled = true;

                txtActNombre.Text = act.Nombre;
                cbActMonitor.Text = act.Monitor;
                txtActHorario.Text = act.Horario;
                txtActUbicacion.Text = act.Ubicacion;
                txtActCupoMin.Text = act.CupoMin.ToString();
                txtActCupoMax.Text = act.CupoMax.ToString();
                txtActPrecioHora.Text = act.PrecioHora.ToString("0.00", CultureInfo.InvariantCulture);
                txtActPrecioMes.Text = act.PrecioMes.ToString("0.00", CultureInfo.InvariantCulture);
                txtActDescripcion.Text = act.Descripcion;
                txtActMateriales.Text = act.Materiales;

                foreach (ComboBoxItem item in cbActPublico.Items) {
                    if (item.Content.ToString() == act.Publico) {
                        cbActPublico.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void FiltroActividades_Changed(object sender, EventArgs e) {
            if (dgActividades == null) return;

            string texto = txtBuscarActividad.Text.Trim().ToLower();
            string publicoSeleccionado = (cbFiltroPublicoActividad.SelectedItem as ComboBoxItem)?.Content.ToString();

            var filtradas = listaActividades.Where(a =>
                (string.IsNullOrEmpty(texto) ||
                 a.Nombre.ToLower().Contains(texto) ||
                 a.Ubicacion.ToLower().Contains(texto) ||
                 a.Id.ToLower().Contains(texto)) &&
                (publicoSeleccionado == "Público: Todos" || a.Publico == publicoSeleccionado)
            ).ToList();

            dgActividades.ItemsSource = filtradas;
        }

        private void btnNuevaActividad_Click(object sender, RoutedEventArgs e) {
            esNuevaActividad = true;
            dgActividades.SelectedItem = null;
            gbFichaActividad.Header = "Nueva Actividad";
            btnEliminarActividad.IsEnabled = false;

            txtActNombre.Clear();
            cbActPublico.SelectedIndex = 0;
            cbActMonitor.SelectedIndex = 0;
            txtActHorario.Clear();
            txtActUbicacion.Clear();
            txtActCupoMin.Text = "5";
            txtActCupoMax.Text = "20";
            txtActPrecioHora.Text = "0.00";
            txtActPrecioMes.Text = "0.00";
            txtActDescripcion.Clear();
            txtActMateriales.Clear();
            txtActNombre.Focus();
        }

        private void btnGuardarActividad_Click(object sender, RoutedEventArgs e) {
            if (string.IsNullOrWhiteSpace(txtActNombre.Text) ||
                string.IsNullOrWhiteSpace(txtActHorario.Text)) {
                MessageBox.Show("Por favor, rellena todos los campos obligatorios (*).", "Campos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int.TryParse(txtActCupoMin.Text, out int cupoMin);
            int.TryParse(txtActCupoMax.Text, out int cupoMax);
            double.TryParse(txtActPrecioHora.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double pHora);
            double.TryParse(txtActPrecioMes.Text.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture, out double pMes);
            string publico = (cbActPublico.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Todos";

            if (esNuevaActividad) {
                string nuevoId = "A-" + (listaActividades.Count + 1).ToString("D2");
                Actividad nueva = new Actividad {
                    Id = nuevoId,
                    Nombre = txtActNombre.Text.Trim(),
                    Publico = publico,
                    Monitor = cbActMonitor.Text.Trim(),
                    Horario = txtActHorario.Text.Trim(),
                    Ubicacion = txtActUbicacion.Text.Trim(),
                    CupoMin = cupoMin,
                    CupoMax = cupoMax,
                    PrecioHora = pHora,
                    PrecioMes = pMes,
                    Descripcion = txtActDescripcion.Text,
                    Materiales = txtActMateriales.Text
                };
                listaActividades.Add(nueva);
                dgActividades.ItemsSource = null;
                dgActividades.ItemsSource = listaActividades;
                dgActividades.SelectedItem = nueva;
                MessageBox.Show("Actividad " + nuevoId + " creada correctamente.", "Guardado", MessageBoxButton.OK, MessageBoxImage.Information);
            } else {
                Actividad actual = dgActividades.SelectedItem as Actividad;
                if (actual != null) {
                    actual.Nombre = txtActNombre.Text.Trim();
                    actual.Publico = publico;
                    actual.Monitor = cbActMonitor.Text.Trim();
                    actual.Horario = txtActHorario.Text.Trim();
                    actual.Ubicacion = txtActUbicacion.Text.Trim();
                    actual.CupoMin = cupoMin;
                    actual.CupoMax = cupoMax;
                    actual.PrecioHora = pHora;
                    actual.PrecioMes = pMes;
                    actual.Descripcion = txtActDescripcion.Text;
                    actual.Materiales = txtActMateriales.Text;

                    dgActividades.Items.Refresh();
                    MessageBox.Show("Cambios guardados en " + actual.Id + ".", "Guardado", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void btnDescartarActividad_Click(object sender, RoutedEventArgs e) {
            if (dgActividades.SelectedItem != null) {
                dgActividades_SelectionChanged(null, null);
            } else if (listaActividades.Count > 0) {
                dgActividades.SelectedIndex = 0;
            }
        }

        private void btnEliminarActividad_Click(object sender, RoutedEventArgs e) {
            Actividad actual = dgActividades.SelectedItem as Actividad;
            if (actual == null) return;

            MessageBoxResult res = MessageBox.Show(
                "¿Está seguro de que desea eliminar la actividad (" + actual.Id + " - " + actual.Nombre + ")?\nEsta acción no se puede deshacer.",
                "Confirmación de borrado",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (res == MessageBoxResult.Yes) {
                listaActividades.Remove(actual);
                dgActividades.ItemsSource = null;
                dgActividades.ItemsSource = listaActividades;
                if (listaActividades.Count > 0) dgActividades.SelectedIndex = 0;
            }
        }
    }
}