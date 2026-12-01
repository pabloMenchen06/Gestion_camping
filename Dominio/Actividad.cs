namespace Gestion_camping.Dominio {
    public class Actividad {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public string Publico { get; set; }        // "Todos", "Adultos", "Niños"
        public string Monitor { get; set; }        // Ej: "E-01 Laura Martínez"
        public string Horario { get; set; }        // Ej: "10:00 - 13:30"
        public string Ubicacion { get; set; }      // Ej: "Recepción", "Sala Multiusos"
        public int CupoMin { get; set; }
        public int CupoMax { get; set; }
        public double PrecioHora { get; set; }
        public double PrecioMes { get; set; }
        public string Descripcion { get; set; }
        public string Materiales { get; set; }
    }
}
