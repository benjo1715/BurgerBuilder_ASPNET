using System.Collections.Generic;

namespace BurgerBuilder
{
    public class ConfiguracionPedido
    {
        public string pan { get; set; }
        public string proteina { get; set; }
        public List<string> extras { get; set; } = new List<string>();
    }
}
