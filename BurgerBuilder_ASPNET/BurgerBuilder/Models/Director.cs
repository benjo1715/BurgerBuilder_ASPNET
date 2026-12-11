namespace BurgerBuilder
{
    // El director organiza el orden de construcción.
    public class Director
    {
        private Builder builder;

        public Director(Builder builder)
        {
            this.builder = builder;
        }

        public void construir(ConfiguracionPedido config)
        {
            builder.reiniciar();
            builder.elegirPan(config.pan);
            builder.elegirProteina(config.proteina);

            foreach (string extra in config.extras)
            {
                builder.agregarExtra(extra);
            }
        }
    }
}
