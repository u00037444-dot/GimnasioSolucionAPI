using System.ComponentModel.DataAnnotations;

namespace GimnasioSolucionAPI.Models
{
    public class Pago
    {
        [Key] 
        public int PagoId { get; set; } 

        [Required]

        public DateTime FechaPago { get; set; } 

        public decimal Monto { get; set; }

        public string ClienteNombre { get; set; } = string.Empty;  
    }
}
