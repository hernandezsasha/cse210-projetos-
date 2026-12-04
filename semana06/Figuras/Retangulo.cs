public class Retangulo : Figura
{
    private double _base;
    private double _altura;

    public Retangulo(string cor, double baseRetangulo, double altura) : base(cor)
    {
        _base = baseRetangulo;
        _altura = altura;
    }

    public override double ObterArea()
    {
        return _base * _altura;
    }
}