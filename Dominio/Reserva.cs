using System;

namespace Gestion_camping.Dominio {
    public class Reserva {
        public string Id { get; set; }
        public string ClienteNombre { get; set; }
        public string ClienteDni { get; set; }
        public string ClienteTelefono { get; set; }
        public string Alojamiento { get; set; }      // Ej: "Parcela A12", "Bungalow 3"
        public DateTime FechaEntrada { get; set; }
        public DateTime FechaSalida { get; set; }
        public int Adultos { get; set; }
        public int Ninos { get; set; }
        public string Estado { get; set; }           // "Confirmada", "En curso (Check-in)", "Finalizada", "Cancelada"
        public double ImporteTotal { get; set; }
        public string Observaciones { get; set; }

        // Propiedad auxiliar para mostrar las fechas formateadas en la tabla
        public string RangoFechas {
            get { return FechaEntrada.ToString("dd/MM/yyyy") + " - " + FechaSalida.ToString("dd/MM/yyyy"); }
        }
    }
}
