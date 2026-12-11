namespace BurgerBuilder
{
    // Constructor concreto: implementa los pasos del Builder.
    public class HamburguesaBuilder : Builder
    {
        private Hamburguesa producto;

        public HamburguesaBuilder()
        {
            reiniciar();
        }

        public override void reiniciar()
        {
            producto = new Hamburguesa();
        }

        public override void elegirPan(string tipo)
        {
            producto.pan = Catalogo.Panes[tipo];
        }

        public override void elegirProteina(string tipo)
        {
            producto.proteina = Catalogo.Proteinas[tipo];
        }

        public override void agregarExtra(string tipo)
        {
            producto.extras.Add(Catalogo.Extras[tipo]);
        }

        public Hamburguesa obtenerProducto()
        {
            Hamburguesa resultado = producto;
            reiniciar();
            return resultado;
        }
    }
}
