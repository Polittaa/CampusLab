public class Equipamento
{
    public string Patrimonio { get; }
    public string Nome { get; }
    public string Descricao { get; }
    public string Categoria { get; }

    public SituacaoEquipamento Situacao { get; private set; }

    public Equipamento(string patrimonio, string nome,
        string descricao, string categoria)
    {
        Patrimonio = patrimonio;
        Nome = nome;
        Descricao = descricao;
        Categoria = categoria;
        Situacao = SituacaoEquipamento.Disponivel;
    }

    public bool EstaDisponivel()
    {
        return Situacao == SituacaoEquipamento.Disponivel;
    }

    internal void Reservar()
    {
        if (!EstaDisponivel())
            throw new InvalidOperationException("Equipamento indisponível.");

        Situacao = SituacaoEquipamento.Reservado;
    }

    internal void Emprestar()
    {
        if (Situacao != SituacaoEquipamento.Reservado)
            throw new InvalidOperationException("Equipamento não reservado.");

        Situacao = SituacaoEquipamento.Emprestado;
    }

    internal void Liberar()
    {
        if (Situacao != SituacaoEquipamento.Reservado &&
            Situacao != SituacaoEquipamento.Emprestado)
            throw new InvalidOperationException("Não é possível liberar o equipamento.");

        Situacao = SituacaoEquipamento.Disponivel;
    }

    internal void IniciarManutencao()
    {
        if (!EstaDisponivel())
            throw new InvalidOperationException("Equipamento indisponível.");

        Situacao = SituacaoEquipamento.EmManutencao;
    }

    internal void EncerrarManutencao()
    {
        if (Situacao != SituacaoEquipamento.EmManutencao)
            throw new InvalidOperationException("Equipamento não está em manutenção.");

        Situacao = SituacaoEquipamento.Disponivel;
    }
}