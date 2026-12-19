CampusLab sistema = new CampusLab();
DateTime hoje = DateTime.Today;

Solicitante aluno = new Solicitante(
    "Ana Silva", "2026001", "ana@email.com", true);

ResponsavelLaboratorio funcionario = new ResponsavelLaboratorio(
    "Carlos Santos", "2026002", "carlos@email.com", true);

sistema.CadastrarUsuario(aluno);
sistema.CadastrarUsuario(funcionario);

Equipamento notebook = new Equipamento(
    "EQ001", "Notebook", "Notebook Dell", "Informática");

Equipamento projetor = new Equipamento(
    "EQ002", "Projetor", "Projetor multimídia", "Multimídia");

sistema.CadastrarEquipamento(funcionario, notebook);
sistema.CadastrarEquipamento(funcionario, projetor);

Console.WriteLine("===== CAMPUSLAB =====");

// Demonstração de polimorfismo
Console.WriteLine("\n--- Usuários cadastrados ---");

List<Usuario> usuarios = new List<Usuario>
{
    aluno,
    funcionario
};

foreach (Usuario usuario in usuarios)
{
    Console.WriteLine(usuario.NomeCompleto + " - " +
        usuario.ExibirFuncao());
}

// Consulta de equipamentos
Console.WriteLine("\n--- Equipamentos disponíveis ---");

foreach (Equipamento equipamento in sistema.ConsultarDisponiveis(aluno))
{
    Console.WriteLine(equipamento.Nome + " - " + equipamento.Situacao);
}

// UC01 - Solicitar empréstimo
Console.WriteLine("\n--- Solicitação de empréstimo ---");

Emprestimo emprestimo = sistema.SolicitarEmprestimo(
    aluno, notebook, hoje);

Console.WriteLine("Solicitação: " + emprestimo.Situacao);
Console.WriteLine("Equipamento: " + notebook.Situacao);

// Teste de equipamento indisponível
try
{
    sistema.SolicitarEmprestimo(aluno, notebook, hoje);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine("Solicitação bloqueada: " + ex.Message);
}

// UC02 - Analisar solicitação
Console.WriteLine("\n--- Análise da solicitação ---");

sistema.AnalisarSolicitacao(funcionario, emprestimo.Id, true);

Console.WriteLine("Solicitação: " + emprestimo.Situacao);

// Confirmação da retirada
sistema.ConfirmarRetirada(funcionario, emprestimo.Id, hoje);

Console.WriteLine("Empréstimo: " + emprestimo.Situacao);
Console.WriteLine("Equipamento: " + notebook.Situacao);
Console.WriteLine("Prazo: " +
    emprestimo.DataPrevistaDevolucao?.ToString("dd/MM/yyyy"));

// UC03 - Registrar devolução
Console.WriteLine("\n--- Devolução do equipamento ---");

sistema.RegistrarDevolucao(
    funcionario, emprestimo.Id, hoje.AddDays(3));

Console.WriteLine("Empréstimo: " + emprestimo.Situacao);
Console.WriteLine("Equipamento: " + notebook.Situacao);

// Teste de devolução inválida
try
{
    sistema.RegistrarDevolucao(
        funcionario, emprestimo.Id, hoje.AddDays(3));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine("Devolução bloqueada: " + ex.Message);
}

// Teste de rejeição
Console.WriteLine("\n--- Solicitação rejeitada ---");

Emprestimo segundaSolicitacao = sistema.SolicitarEmprestimo(
    aluno, projetor, hoje.AddDays(4));

sistema.AnalisarSolicitacao(
    funcionario, segundaSolicitacao.Id, false);

Console.WriteLine("Solicitação: " + segundaSolicitacao.Situacao);
Console.WriteLine("Equipamento: " + projetor.Situacao);

// Consulta de histórico
Console.WriteLine("\n--- Histórico do solicitante ---");

foreach (Emprestimo item in sistema.ConsultarHistorico(aluno))
{
    Console.WriteLine(item.Equipamento.Nome + " - " + item.Situacao);
}

Console.WriteLine("\n--- Testes adicionais ---");

// Usuário inativo
Solicitante usuarioInativo = new Solicitante(
    "Pedro", "2026003", "pedro@email.com", false);

sistema.CadastrarUsuario(usuarioInativo);

try
{
    sistema.SolicitarEmprestimo(usuarioInativo, notebook, hoje.AddDays(5));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

// Limite de empréstimos
Equipamento tablet = new Equipamento(
    "EQ003", "Tablet", "Tablet Samsung", "Informática");

sistema.CadastrarEquipamento(funcionario, tablet);

DateTime dataTeste = hoje.AddDays(5);

Emprestimo primeiro = sistema.SolicitarEmprestimo(
    aluno, notebook, dataTeste);

Emprestimo segundo = sistema.SolicitarEmprestimo(
    aluno, projetor, dataTeste);

try
{
    sistema.SolicitarEmprestimo(aluno, tablet, dataTeste);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

// Empréstimo em atraso
sistema.AnalisarSolicitacao(funcionario, primeiro.Id, true);
sistema.ConfirmarRetirada(funcionario, primeiro.Id, dataTeste);

sistema.CancelarSolicitacao(aluno, segundo.Id);

try
{
    sistema.SolicitarEmprestimo(
        aluno, tablet, dataTeste.AddDays(8));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("\n===== FIM DA DEMONSTRAÇÃO =====");