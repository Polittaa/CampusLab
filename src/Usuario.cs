public abstract class Usuario
{
    public string NomeCompleto { get; }
    public string Matricula { get; }
    public string Email { get; }
    public bool Ativo { get; }

    public string Funcao => ExibirFuncao();

    protected Usuario(string nome, string matricula, string email, bool ativo)
    {
        NomeCompleto = nome;
        Matricula = matricula;
        Email = email;
        Ativo = ativo;
    }

    public abstract string ExibirFuncao();
}