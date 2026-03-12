using System.ComponentModel.DataAnnotations;

namespace DemoMvc.Models
{
    public class ContactoComparacion
    {
        [Required(ErrorMessage = "Por favor, ingresa tu nombre.")]
        [MinLength(3, ErrorMessage = "El nombre debe tener al menos 3 letras.")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
        public string Correo { get; set; }

        [Range(18, 99, ErrorMessage = "Debes tener entre 18 y 99 años para contactarnos.")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "No olvides escribir tu mensaje.")]
        [StringLength(200, ErrorMessage = "El mensaje no puede superar los 200 caracteres.")]
        public string Mensaje { get; set; }
    }
}