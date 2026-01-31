namespace GestionEscuela.Models
{
    public class Estudiante
    {
        public int Estudiante_id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public DateTime Fecha_nacimiento { get; set; }
        public string Grado { get; set; }
    }
}