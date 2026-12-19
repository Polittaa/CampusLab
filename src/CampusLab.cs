public class CampusLab
{
    private List<Usuario> usuarios;
    private List<Equipamento> equipamentos;
    private List<Emprestimo> emprestimos;

    public CampusLab()
    {
        usuarios = new List<Usuario>();
        equipamentos = new List<Equipamento>();
        emprestimos = new List<Emprestimo>();
    }

    public void CadastrarUsuario(Usuario usuario)
    {
        if (usuarios.Any(u => u.Matricula == usuario.Matricula))
            throw new InvalidOperationException("Matrícula já cadastrada.");

        usuarios.Add(usuario);
    }

    public void CadastrarEquipamento(
        ResponsavelLaboratorio r, Equipamento e)
    {
        ValidarCadastro(r);

        if (equipamentos.Any(item => item.Patrimonio == e.Patrimonio))
            throw new InvalidOperationException("Patrimônio já cadastrado.");

        equipamentos.Add(e);
    }

    public List<Equipamento> ConsultarEquipamentos(Usuario u)
    {
        ValidarCadastro(u);
        return equipamentos.ToList();
    }

    public List<Equipamento> ConsultarDisponiveis(Solicitante s)
    {
        ValidarCadastro(s);

        return equipamentos
            .Where(e => e.EstaDisponivel())
            .ToList();
    }

    public Emprestimo SolicitarEmprestimo(
        Solicitante s, Equipamento e, DateTime data)
    {
        ValidarCadastro(s);
        ValidarSolicitacao(s, data);

        e = BuscarEquipamento(e.Patrimonio);

        if (!e.EstaDisponivel())
            throw new InvalidOperationException("Equipamento indisponível.");

        Emprestimo emp = new Emprestimo(
            emprestimos.Count + 1, s, e, data);

        e.Reservar();
        emprestimos.Add(emp);

        return emp;
    }

    public List<Emprestimo> ConsultarSolicitacoes(Solicitante s)
    {
        ValidarCadastro(s);

        return emprestimos
            .Where(e => e.Solicitante == s)
            .ToList();
    }

    public List<Emprestimo> ConsultarHistorico(Solicitante s)
    {
        ValidarCadastro(s);

        return emprestimos
            .Where(e => e.Solicitante == s &&
                e.Situacao == SituacaoEmprestimo.Finalizado)
            .ToList();
    }

    public void CancelarSolicitacao(Solicitante s, int id)
    {
        ValidarCadastro(s);

        Emprestimo emp = BuscarEmprestimo(id);

        if (emp.Solicitante != s)
            throw new InvalidOperationException("Solicitação de outro usuário.");

        emp.Cancelar();
    }

    public List<Emprestimo> ConsultarSolicitacoes(
        ResponsavelLaboratorio r)
    {
        ValidarCadastro(r);

        return emprestimos
            .Where(e => e.Situacao ==
                SituacaoEmprestimo.AguardandoAnalise)
            .ToList();
    }

    public void AnalisarSolicitacao(
        ResponsavelLaboratorio r, int id, bool autorizar)
    {
        ValidarCadastro(r);

        Emprestimo emp = BuscarEmprestimo(id);

        if (autorizar)
            emp.Autorizar();
        else
            emp.Rejeitar();
    }

    public void ConfirmarRetirada(
        ResponsavelLaboratorio r, int id, DateTime data)
    {
        ValidarCadastro(r);
        BuscarEmprestimo(id).ConfirmarRetirada(data);
    }

    public void RegistrarDevolucao(
        ResponsavelLaboratorio r, int id, DateTime data)
    {
        ValidarCadastro(r);
        BuscarEmprestimo(id).RegistrarDevolucao(data);
    }

    public void IniciarManutencao(
        ResponsavelLaboratorio r, string patrimonio)
    {
        ValidarCadastro(r);
        BuscarEquipamento(patrimonio).IniciarManutencao();
    }

    public void EncerrarManutencao(
        ResponsavelLaboratorio r, string patrimonio)
    {
        ValidarCadastro(r);
        BuscarEquipamento(patrimonio).EncerrarManutencao();
    }

    public List<Emprestimo> ConsultarMovimentacoes(
        ResponsavelLaboratorio r)
    {
        ValidarCadastro(r);
        return emprestimos.ToList();
    }

    private void ValidarCadastro(Usuario u)
    {
        if (!usuarios.Contains(u))
            throw new InvalidOperationException("Usuário não cadastrado.");

        if (!u.Ativo)
            throw new InvalidOperationException("Usuário inativo.");
    }

    private void ValidarSolicitacao(Solicitante s, DateTime data)
    {
        int quantidade = emprestimos.Count(e =>
            e.Solicitante == s &&
            (e.Situacao == SituacaoEmprestimo.AguardandoAnalise ||
             e.Situacao == SituacaoEmprestimo.Autorizado ||
             e.Situacao == SituacaoEmprestimo.Ativo));

        if (quantidade >= 2)
            throw new InvalidOperationException("Limite de empréstimos atingido.");

        if (emprestimos.Any(e =>
            e.Solicitante == s && e.EstaAtrasado(data)))
        {
            throw new InvalidOperationException("Usuário possui empréstimo em atraso.");
        }
    }

    private Emprestimo BuscarEmprestimo(int id)
    {
        return emprestimos.FirstOrDefault(e => e.Id == id)
            ?? throw new InvalidOperationException("Empréstimo não encontrado.");
    }

    private Equipamento BuscarEquipamento(string patrimonio)
    {
        return equipamentos.FirstOrDefault(e =>
            e.Patrimonio == patrimonio)
            ?? throw new InvalidOperationException("Equipamento não encontrado.");
    }
}