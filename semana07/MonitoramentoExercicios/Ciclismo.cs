using System;

public class Ciclismo : Atividade
{
    private double _velocidade;

    public Ciclismo(string data, int duracao, double velocidade)
        : base(data, duracao)
    {
        _velocidade = velocidade;
    }

    public override double ObterDistancia()
    {
        return (_velocidade * ObterDuracao()) / 60.0;
    }

    public override double ObterVelocidade()
    {
        return _velocidade;
    }

    public override double ObterRitmo()
    {
        return 60.0 / _velocidade;
    }
}