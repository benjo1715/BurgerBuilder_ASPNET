using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace BurgerBuilder.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View(new ConfiguracionPedido
            {
                pan = "clasico",
                proteina = "carne"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(ConfiguracionPedido config)
        {
            config.extras = config.extras ?? new List<string>();

            // Validar que los ingredientes existan en el catálogo.
            if (string.IsNullOrEmpty(config.pan) || !Catalogo.Panes.ContainsKey(config.pan) ||
                string.IsNullOrEmpty(config.proteina) || !Catalogo.Proteinas.ContainsKey(config.proteina) ||
                config.extras.Any(extra => string.IsNullOrEmpty(extra) || !Catalogo.Extras.ContainsKey(extra)))
            {
                ModelState.AddModelError("", "Selecciona ingredientes válidos.");
                return View(config);
            }

            config.extras = config.extras.Distinct().ToList();

            // El controlador usa el Cliente para construir el producto.
            Cliente cliente = new Cliente();
            Hamburguesa producto = cliente.crearPedido(config);

            ViewBag.Producto = producto;

            return View(config);
        }
    }
}
