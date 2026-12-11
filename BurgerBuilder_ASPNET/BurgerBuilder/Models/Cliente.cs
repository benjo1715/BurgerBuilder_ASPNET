namespace BurgerBuilder
{
    // El cliente solicita la construcción y recupera el resultado.
    public class Cliente
    {
        private HamburguesaBuilder builder;
        private Director director;

        public Cliente()
        {
            builder = new HamburguesaBuilder();
            director = new Director(builder);
        }

        public Hamburguesa crearPedido(ConfiguracionPedido config)
        {
            director.construir(config);
            return builder.obtenerProducto();
        }
    }
}
