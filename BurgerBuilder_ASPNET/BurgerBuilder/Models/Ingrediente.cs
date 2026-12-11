namespace BurgerBuilder
{
    public class Ingrediente
    {
        public string Clave { get; }
        public string Nombre { get; }
        public decimal Precio { get; }

        public Ingrediente(string clave, string nombre, decimal precio)
        {
            Clave = clave;
            Nombre = nombre;
            Precio = precio;
        }

        public override string ToString()
        {
            return Nombre + " (" + Catalogo.dinero(Precio) + ")";
        }
    }
}
