public class Emprestimo
{
    public int Id { get; }
    public Solicitante Solicitante { get; }
    public Equipamento Equipamento { get; }

    public DateTime DataSolicitacao { get; }
    public DateTime? DataRetirada { get; private set; }
    public DateTime? DataPrevistaDevolucao { get; private set; }
    public DateTime? DataDevolucao { get; private set; }

    public SituacaoEmprestimo Situacao { get; private set; }

    internal Emprestimo(int id, Solicitante solicitante,
        Equipamento equipamento, DateTime data)
    {
        Id = id;
        Solicitante = solicitante;
        Equipamento = equipamento;
        DataSolicitacao = data;
        Situacao = SituacaoEmprestimo.AguardandoAnalise;
    }

    internal void Autorizar()
    {
        if (Situacao != SituacaoEmprestimo.AguardandoAnalise)
            throw new InvalidOperationException("Solicitação não está aguardando análise.");

        Situacao = SituacaoEmprestimo.Autorizado;
    }

    internal void Rejeitar()
    {
        if (Situacao != SituacaoEmprestimo.AguardandoAnalise)
            throw new InvalidOperationException("Não é possível rejeitar a solicitação.");

        Equipamento.Liberar();
        Situacao = SituacaoEmprestimo.Rejeitado;
    }

    internal void Cancelar()
    {
        if (Situacao != SituacaoEmprestimo.AguardandoAnalise)
            throw new InvalidOperationException("Não é possível cancelar a solicitação.");

        Equipamento.Liberar();
        Situacao = SituacaoEmprestimo.Cancelado;
    }

    internal void ConfirmarRetirada(DateTime data)
    {
        if (Situacao != SituacaoEmprestimo.Autorizado)
            throw new InvalidOperationException("Empréstimo não autorizado.");

        if (data < DataSolicitacao)
            throw new InvalidOperationException("Data de retirada inválida.");

        Equipamento.Emprestar();

        DataRetirada = data;
        DataPrevistaDevolucao = data.Date.AddDays(7);
        Situacao = SituacaoEmprestimo.Ativo;
    }

    internal void RegistrarDevolucao(DateTime data)
    {
        if (Situacao != SituacaoEmprestimo.Ativo)
            throw new InvalidOperationException("Empréstimo não está ativo.");

        if (DataRetirada.HasValue && data < DataRetirada.Value)
            throw new InvalidOperationException("Data de devolução inválida.");

        Equipamento.Liberar();

        DataDevolucao = data;
        Situacao = SituacaoEmprestimo.Finalizado;
    }

    public bool EstaAtrasado(DateTime data)
    {
        return Situacao == SituacaoEmprestimo.Ativo
            && DataPrevistaDevolucao.HasValue
            && data.Date > DataPrevistaDevolucao.Value.Date;
    }
}