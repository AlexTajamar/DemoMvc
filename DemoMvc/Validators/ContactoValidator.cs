using FluentValidation;
using DemoMvc.Models;

namespace FluentValidation.Validators
{
    // Heredamos de AbstractValidator y le pasamos nuestro modelo
    public class ContactoValidator : AbstractValidator<Contacto>
    {
        public ContactoValidator()
        {
            RuleFor(x => x.Nombre)
                .NotEmpty().WithMessage("Por favor, ingresa tu nombre.")
                .MinimumLength(3).WithMessage("El nombre debe tener al menos 3 letras.");

            RuleFor(x => x.Correo)
                .NotEmpty().WithMessage("El correo es obligatorio.")
                .EmailAddress().WithMessage("El formato del correo no es válido.");

            RuleFor(x => x.Edad)
                .InclusiveBetween(18, 99).WithMessage("Debes tener entre 18 y 99 años para contactarnos.");

            RuleFor(x => x.Mensaje)
                .NotEmpty().WithMessage("No olvides escribir tu mensaje.")
                .MaximumLength(200).WithMessage("El mensaje no puede superar los 200 caracteres.");
        }
    }
}