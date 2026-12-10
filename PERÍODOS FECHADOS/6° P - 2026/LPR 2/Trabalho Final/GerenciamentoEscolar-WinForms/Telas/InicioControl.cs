using MySql.Data.MySqlClient;

namespace GerenciamentoEscolar;

public partial class InicioControl : UserControl
{
    public InicioControl(Action<Tela> navegar)
    {
        MontarTela();

        btnNovoAluno.Click += (sender, e) => navegar(Tela.Alunos);
        btnNovoProfessor.Click += (sender, e) => navegar(Tela.Professores);
        btnNovaDisciplina.Click += (sender, e) => navegar(Tela.Disciplinas);
        btnGerenciarMatriculas.Click += (sender, e) => navegar(Tela.Matriculas);
        btnEmitirRelatorio.Click += (sender, e) => navegar(Tela.Relatorios);
    }

    private static async Task<int> ContarSomaRegistrosAsync(string nomeTabela)
    {
        string sql = $"SELECT COUNT(*) FROM {nomeTabela}";

        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();

        using var comando = new MySqlCommand(sql, conexao);
        object? resultado = await comando.ExecuteScalarAsync();

        return Convert.ToInt32(resultado);
    }

    public async Task CarregarSomaAsync()
    {
        try
        {
            int totalAlunos = await ContarSomaRegistrosAsync("Aluno");
            int totalProfessores = await ContarSomaRegistrosAsync("Professor");
            int totalDisciplinas = await ContarSomaRegistrosAsync("Disciplina");

            lblQtdAlunos.Text = totalAlunos.ToString();
            lblQtdProf.Text = totalProfessores.ToString();
            lblQtdDisciplina.Text = totalDisciplinas.ToString();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this,
                $"Não foi possível carregar os totais: {ex.Message}",
                "Erro de conexão",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}