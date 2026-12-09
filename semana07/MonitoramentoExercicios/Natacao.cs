using System;

public class Natacao : Atividade
{
    private int _numeroVoltas;

    public Natacao(string data, int duracao, int numeroVoltas)
        : base(data, duracao)
    {
        _numeroVoltas = numeroVoltas;
    }

    protected override string ObterTipoAtividade()
    {
        return "Natação";
    }

    public override double ObterDistancia()
    {
        return (_numeroVoltas * 50.0) / 1000.0;
    }

    public override double ObterVelocidade()
    {
        return (ObterDistancia() / ObterDuracao()) * 60.0;
    }

    public override double ObterRitmo()
    {
        return ObterDuracao() / ObterDistancia();
    }
}