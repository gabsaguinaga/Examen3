using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TienditaWeb.Models
{
    public class Cerveza
    {
        [Key]
        public int id { get; set; }
        [Required(ErrorMessage = "Ingresa el nombre de la cerveza")]
        [Display(Name = "Nombre Cerveza")]
        public string nombre { get; set; }
        [Required(ErrorMessage = "Ingresa el % de la cerveza")]
        [Display(Name = "% de alcohol")]
        public double alcohol { get; set; }
        [Display(Name = "Estilo")]
        public int idEstilo { get; set; }
        [ForeignKey("idEstilo")]
        public Estilo? Estilo { get; set; }

        [Required(ErrorMessage = "Ingresa el precio de la cerveza")]
        [Display(Name = "Precio")]
        public double precio { get; set; }

        [Display(Name ="Imagen")]
        public string? UrlImagen { get; set; }
    }
}
