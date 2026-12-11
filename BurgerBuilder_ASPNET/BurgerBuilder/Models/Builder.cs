namespace BurgerBuilder
{
    // Clase abstracta: define los pasos de construcción.
    public abstract class Builder
    {
        public abstract void reiniciar();
        public abstract void elegirPan(string tipo);
        public abstract void elegirProteina(string tipo);
        public abstract void agregarExtra(string tipo);
    }
}
