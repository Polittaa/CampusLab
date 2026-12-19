public class Solicitante : Usuario
{
    public Solicitante(string nome, string matricula, string email, bool ativo)
        : base(nome, matricula, email, ativo)
    {
    }

    public override string ExibirFuncao()
    {
        return "Solicitante";
    }
}