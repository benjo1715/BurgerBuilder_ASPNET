using System.Collections.Generic;
using System.Globalization;

namespace BurgerBuilder
{
    public static class Catalogo
    {
        public static readonly Dictionary<string, Ingrediente> Panes =
            new Dictionary<string, Ingrediente>()
            {
                { "clasico", new Ingrediente("clasico", "Clásico", 1.00m) },
                { "integral", new Ingrediente("integral", "Integral", 1.25m) },
                { "brioche", new Ingrediente("brioche", "Brioche", 1.50m) }
            };

        public static readonly Dictionary<string, Ingrediente> Proteinas =
            new Dictionary<string, Ingrediente>()
            {
                { "carne", new Ingrediente("carne", "Carne", 2.50m) },
                { "pollo", new Ingrediente("pollo", "Pollo", 2.25m) },
                { "vegetal", new Ingrediente("vegetal", "Vegetal", 2.00m) }
            };

        public static readonly Dictionary<string, Ingrediente> Extras =
            new Dictionary<string, Ingrediente>()
            {
                { "queso", new Ingrediente("queso", "Queso", 0.50m) },
                { "tocino", new Ingrediente("tocino", "Tocino", 0.75m) },
                { "lechuga", new Ingrediente("lechuga", "Lechuga", 0.25m) },
                { "tomate", new Ingrediente("tomate", "Tomate", 0.25m) }
            };

        public static string dinero(decimal precio)
        {
            return "$" + precio.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }
}
