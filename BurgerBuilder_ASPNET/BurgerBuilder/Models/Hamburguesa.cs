using System.Collections.Generic;

namespace BurgerBuilder
{
    // Producto final creado por el Builder.
    public class Hamburguesa
    {
        public Ingrediente pan { get; set; }
        public Ingrediente proteina { get; set; }
        public List<Ingrediente> extras { get; } = new List<Ingrediente>();

        public decimal calcularTotal()
        {
            decimal total = pan.Precio + proteina.Precio;

            foreach (Ingrediente extra in extras)
            {
                total += extra.Precio;
            }

            return total;
        }
    }
}
