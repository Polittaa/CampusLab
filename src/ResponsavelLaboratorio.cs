public class ResponsavelLaboratorio : Usuario
{
    public ResponsavelLaboratorio(string nome, string matricula, string email, bool ativo)
        : base(nome, matricula, email, ativo)
    {
    }

    public override string ExibirFuncao()
    {
        return "Responsável pelo laboratório";
    }
}