using System;

public class MetaDeListaDeTarefas : Meta
{
    private int _concluidas;
    private int _total;
    private int _bonus;

    public MetaDeListaDeTarefas(string nome, string descricao, string pontos, int total, int bonus)
        : base(nome, descricao, pontos)
    {
        _concluidas = 0;
        _total = total;
        _bonus = bonus;
    }

    public MetaDeListaDeTarefas(string nome, string descricao, string pontos, int bonus, int total, int concluidas)
        : base(nome, descricao, pontos)
    {
        _bonus = bonus;
        _total = total;
        _concluidas = concluidas;
    }

    public override void RegistrarEvento()
    {
        _concluidas++;
    }

    public override bool EstaConcluida()
    {
        return _concluidas >= _total;
    }

    public override int CalcularPontosGanhos()
    {
        int pontosBase = int.Parse(_pontos);

        if (_concluidas == _total)
        {
            return pontosBase + _bonus;
        }

        return pontosBase;
    }

    public override string ObterDetalhesEmTexto()
    {
        string caixaStatus = EstaConcluida() ? "[X]" : "[ ]";
        return $"{caixaStatus} {_nome} ({_descricao}) -- Concluída: {_concluidas}/{_total}";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaDeListaDeTarefas:{_nome}|{_descricao}|{_pontos}|{_bonus}|{_total}|{_concluidas}";
    }
}