using System.Data;
using MySql.Data.MySqlClient;

namespace GerenciamentoEscolar;

public partial class CadastroAlunosControl : UserControl
{
    private const int ErroEntradaDuplicada = 1062;
    private const int ErroRegistroVinculado = 1451;
    private Aluno? alunoEmEdicao;

    public CadastroAlunosControl()
    {
        MontarTela();
        ConectarEventos();
        PrepararNovo();
        Load += CadastroAlunosControlLoad;
    }

    private async void CadastroAlunosControlLoad(object? sender, EventArgs e)
    {
        if (ParentForm is not null)
            ParentForm.AcceptButton = btnSalvar;

        try
        {
            await CarregarAlunosAsync();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível carregar os alunos: {ex.Message}",
                "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConectarEventos()
    {
        btnNovo.Click += BtnNovoClick;
        btnSalvar.Click += BtnSalvarClick;
        btnExcluir.Click += BtnExcluirClick;
        grade.CellClick += SelecionarAluno;

        Campos.ConfigurarNomeProprio(txtNome);
        Campos.ConfigurarEmail(txtEmail);
    }

    private void BtnNovoClick(object? sender, EventArgs e)
    {
        PrepararNovo();
    }

    private void PrepararNovo()
    {
        alunoEmEdicao = null;
        txtNome.Clear();
        txtMatricula.Clear();
        txtEmail.Clear();
        dtpNascimento.Value = DateTime.Today;
        grade.ClearSelection();
        btnSalvar.Text = "Salvar";
        btnExcluir.Enabled = false;
        txtNome.Focus();
    }

    private bool ValidarCampos()
    {
        if (txtNome.Text.Trim().Length < 3)
            return Campos.ExibirErro(this, txtNome, "O nome do aluno deve ter no mínimo 3 caracteres.");

        if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            return Campos.ExibirErro(this, txtMatricula, "Informe a matrícula do aluno.");

        if (dtpNascimento.Value.Date >= DateTime.Today)
            return Campos.ExibirErro(this, dtpNascimento, "Informe a data de nascimento do aluno. Ela deve ser anterior à data de hoje.");

        if (!Campos.EmailValido(txtEmail.Text))
            return Campos.ExibirErro(this, txtEmail, "Informe um endereço de e-mail válido.");

        return true;
    }

    private Aluno LerAlunoDosCampos()
    {
        return new Aluno
        {
            IdAluno = alunoEmEdicao?.IdAluno ?? 0,
            Matricula = txtMatricula.Text.Trim(),
            Nome = txtNome.Text.Trim(),
            DataNascimento = dtpNascimento.Value.Date,
            Email = txtEmail.Text.Trim().ToLower()
        };
    }

    private async void BtnSalvarClick(object? sender, EventArgs e)
    {
        if (!ValidarCampos())
            return;

        Aluno aluno = LerAlunoDosCampos();
        bool novoCadastro = alunoEmEdicao is null;

        try
        {
            if (novoCadastro)
                await InserirAlunoAsync(aluno);
            else
                await AtualizarAlunoAsync(aluno);

            await CarregarAlunosAsync();

            if (IsDisposed)
                return;

            PrepararNovo();

            MessageBox.Show(this,
                novoCadastro ? "Aluno cadastrado com sucesso." : "Dados do aluno atualizados com sucesso.",
                novoCadastro ? "Cadastro concluído" : "Atualização concluída",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (MySqlException ex) when (ex.Number == ErroEntradaDuplicada)
        {
            Campos.ExibirErro(this, txtMatricula,
                $"A matrícula {aluno.Matricula} já pertence a outro aluno. Informe uma matrícula diferente.",
                "Matrícula já cadastrada");
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível salvar: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SelecionarAluno(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (grade.Rows[e.RowIndex].DataBoundItem is not DataRowView linha)
            return;

        alunoEmEdicao = new Aluno
        {
            IdAluno = Convert.ToInt32(linha["IdAluno"]),
            Matricula = linha["Matricula"].ToString() ?? "",
            Nome = linha["Nome"].ToString() ?? "",
            DataNascimento = linha["DataNascimento"] is DateTime data ? data : DateTime.Today,
            Email = linha["Email"].ToString() ?? ""
        };

        txtNome.Text = alunoEmEdicao.Nome;
        txtMatricula.Text = alunoEmEdicao.Matricula;
        dtpNascimento.Value = alunoEmEdicao.DataNascimento.Date;
        txtEmail.Text = alunoEmEdicao.Email;

        btnSalvar.Text = "Atualizar";
        btnExcluir.Enabled = true;
    }

    private async void BtnExcluirClick(object? sender, EventArgs e)
    {
        Aluno? aluno = alunoEmEdicao;
        if (aluno is null)
            return;

        var resposta = MessageBox.Show(this,
            $"Deseja realmente excluir o aluno \"{aluno.Nome}\" (matrícula {aluno.Matricula})?",
            "Confirmar exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (resposta != DialogResult.Yes)
            return;

        try
        {
            await ExcluirAlunoAsync(aluno.IdAluno);
            await CarregarAlunosAsync();

            if (IsDisposed)
                return;

            PrepararNovo();

            MessageBox.Show(this, "Aluno excluído com sucesso.",
                "Exclusão concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (MySqlException ex) when (ex.Number == ErroRegistroVinculado)
        {
            MessageBox.Show(this,
                $"O aluno \"{aluno.Nome}\" está matriculado em uma ou mais disciplinas. " +
                "Remova as matrículas dele na tela de Matrículas e vínculos antes de excluí-lo.",
                "Exclusão não permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível excluir: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CarregarAlunosAsync()
    {
        const string sql = "SELECT IdAluno, Matricula, Nome, DataNascimento, Email FROM Aluno ORDER BY Matricula";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        using var leitor = await comando.ExecuteReaderAsync();
        var tabela = new DataTable();
        tabela.Load(leitor);

        if (IsDisposed)
            return;

        grade.DataSource = tabela;
        grade.ClearSelection();
    }

    private static async Task InserirAlunoAsync(Aluno aluno)
    {
        const string sql = "INSERT INTO Aluno (Matricula, Nome, DataNascimento, Email) " +
                           "VALUES (@matricula, @nome, @dataNascimento, @email)";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        AdicionarParametrosAluno(comando, aluno);
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task AtualizarAlunoAsync(Aluno aluno)
    {
        const string sql = "UPDATE Aluno SET Matricula = @matricula, Nome = @nome, " +
                           "DataNascimento = @dataNascimento, Email = @email WHERE IdAluno = @idAluno";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        AdicionarParametrosAluno(comando, aluno);
        comando.Parameters.Add("@idAluno", MySqlDbType.Int32).Value = aluno.IdAluno;
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task ExcluirAlunoAsync(int idAluno)
    {
        const string sql = "DELETE FROM Aluno WHERE IdAluno = @idAluno";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idAluno", MySqlDbType.Int32).Value = idAluno;
        await comando.ExecuteNonQueryAsync();
    }

    private static void AdicionarParametrosAluno(MySqlCommand comando, Aluno aluno)
    {
        comando.Parameters.Add("@matricula", MySqlDbType.VarChar).Value = aluno.Matricula;
        comando.Parameters.Add("@nome", MySqlDbType.VarChar).Value = aluno.Nome;
        comando.Parameters.Add("@dataNascimento", MySqlDbType.Date).Value = aluno.DataNascimento;
        comando.Parameters.Add("@email", MySqlDbType.VarChar).Value = aluno.Email;
    }
}