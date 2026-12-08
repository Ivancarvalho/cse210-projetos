using System;

public abstract class Meta
{
    protected string _nome;
    protected string _descricao;
    protected string _pontos;

    public Meta(string nome, string descricao, string pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public string ObterNome()
    {
        return _nome;
    }

    public virtual int CalcularPontosGanhos()
    {
        return int.Parse(_pontos);
    }

    public abstract void RegistrarEvento();

    public abstract bool EstaConcluida();

    public virtual string ObterDetalhesEmTexto()
    {
        string caixaStatus = EstaConcluida() ? "[X]" : "[ ]";
        return $"{caixaStatus} {_nome} ({_descricao})";
    }

    public abstract string ObterRepresentacaoEmTexto();
}