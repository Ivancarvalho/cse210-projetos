using System;

public class MetaNegativa : Meta
{
    private int _ocorrencias;

    public MetaNegativa(string nome, string descricao, string pontos)
        : base(nome, descricao, pontos)
    {
        _ocorrencias = 0;
    }

    public MetaNegativa(string nome, string descricao, string pontos, int ocorrencias)
        : base(nome, descricao, pontos)
    {
        _ocorrencias = ocorrencias;
    }

    public override void RegistrarEvento()
    {
        _ocorrencias++;
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override int CalcularPontosGanhos()
    {
        return -Math.Abs(int.Parse(_pontos));
    }

    public override string ObterDetalhesEmTexto()
    {
        return $"[!] {_nome} ({_descricao}) -- Deslizes registrados: {_ocorrencias} (-{_pontos} pts)";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaNegativa:{_nome}|{_descricao}|{_pontos}|{_ocorrencias}";
    }
}