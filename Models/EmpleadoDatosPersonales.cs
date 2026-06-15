namespace Cavex.Principal.Models
{
    public class EmpleadoDatosPersonales
    {
        public int Id { get; set; }
        public string strNombre { get; set; } = string.Empty;
        public string strApellidoPat { get; set; } = string.Empty;
        public string strApellidoMat { get; set; } = string.Empty;
        public DateOnly dtFechaNac {  get; set; }
        public string strCurp { get; set; } = string.Empty;
        public string strRfc { get; set; } = string.Empty;
        public int Edad {  get; set; }
    }
}
