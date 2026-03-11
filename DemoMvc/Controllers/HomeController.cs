using DemoMvc.Models;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;

namespace DemoMvc.Controllers
{
    public class HomeController : Controller
    {
        private readonly IValidator<Contacto> _validator;


        public HomeController(IValidator<Contacto> validator)
        {
            _validator = validator;
        }


        public IActionResult Contacto()
        {
            
            return View();
        }

        [HttpPost] 
        public IActionResult Contacto(Contacto modelo)
        {
  
            ValidationResult resultado = _validator.Validate(modelo);

            if (!resultado.IsValid)
            {
 
                foreach (var error in resultado.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }

                return View(modelo); 
            }

           
            ViewBag.Exito = "¡Mensaje enviado correctamente!";

            return View(); 
        }

        public IActionResult Index()
        {
            return RedirectToAction("Contacto");
        }
    }
}