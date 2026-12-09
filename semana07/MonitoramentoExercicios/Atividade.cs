using System;
using System.Globalization;

public abstract class Atividade
{
    private string _data;
    private int _duracao;

    public Atividade(string data, int duracao)
    {
        _data = data;
        _duracao = duracao;
    }

    protected int ObterDuracao()
    {
        return _duracao;
    }

    protected virtual string ObterTipoAtividade()
    {
        return GetType().Name;
    }

    public abstract double ObterDistancia();

    public abstract double ObterVelocidade();

    public abstract double ObterRitmo();

    public string ObterResumo()
    {
        string distancia = ObterDistancia().ToString("F2", CultureInfo.InvariantCulture);
        string velocidade = ObterVelocidade().ToString("F2", CultureInfo.InvariantCulture);
        string ritmo = ObterRitmo().ToString("F2", CultureInfo.InvariantCulture);

        return $"{_data} {ObterTipoAtividade()} ({_duracao} min): Distância {distancia} km, Velocidade: {velocidade} km/h, Ritmo: {ritmo} min por km";
    }
}