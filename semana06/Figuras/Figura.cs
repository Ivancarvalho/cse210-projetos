using System;

public class Figura
{
    private string _cor;

    public Figura(string cor)
    {
        _cor = cor;
    }

    public string ObterCor()
    {
        return _cor;
    }

    public void DefinirCor(string cor)
    {
        _cor = cor;
    }

    // Cada figura calcula a própria área; a base não tem lados para calcular.
    public virtual double ObterArea()
    {
        return 0;
    }
}
