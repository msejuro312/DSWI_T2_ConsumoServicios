namespace DSW1_T2_SejuroAlfaro_ConsumoServicios.Models
{
    public class Empleado
    {
        public int CodigoEmpleado { get; set; }
        public string NombresEmpleado { get; set; } = string.Empty;
        public int CodigoDepartamento { get; set; }
        public string NombreDepartamento { get; set; } = string.Empty;
        public string Cargo { get; set; } = string.Empty;
        public decimal Salario { get; set; }
        public DateTime FechaIngreso { get; set; }
    }
}