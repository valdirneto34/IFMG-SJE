using System.Data;
using MySql.Data.MySqlClient;

namespace GerenciamentoEscolar;

public partial class CadastroDisciplinasControl : UserControl
{
    private const int ErroEntradaDuplicada = 1062;
    private const int ErroRegistroVinculado = 1451;
    private Disciplina? disciplinaEmEdicao;

    public CadastroDisciplinasControl()
    {
        MontarTela();
        ConectarEventos();
        PrepararNovo();
        Load += CadastroDisciplinasControlLoad;
    }

    private async void CadastroDisciplinasControlLoad(object? sender, EventArgs e)
    {
        if (ParentForm is not null)
            ParentForm.AcceptButton = btnSalvar;

        try
        {
            await CarregarDisciplinasAsync();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível carregar as disciplinas: {ex.Message}",
                "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConectarEventos()
    {
        btnNovo.Click += BtnNovoClick;
        btnSalvar.Click += BtnSalvarClick;
        btnExcluir.Click += BtnExcluirClick;
        grade.CellClick += SelecionarDisciplina;

        Campos.ConfigurarSomenteDigitos(txtCargaHoraria);
    }

    private void BtnNovoClick(object? sender, EventArgs e)
    {
        PrepararNovo();
    }

    private void PrepararNovo()
    {
        disciplinaEmEdicao = null;
        txtCodigo.Clear();
        txtNome.Clear();
        txtCargaHoraria.Clear();
        grade.ClearSelection();
        btnSalvar.Text = "Salvar";
        btnExcluir.Enabled = false;
        txtCodigo.Focus();
    }

    private bool ValidarCampos()
    {
        if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            return Campos.ExibirErro(this, txtCodigo, "Informe o código da disciplina.");

        if (txtNome.Text.Trim().Length < 3)
            return Campos.ExibirErro(this, txtNome, "O nome da disciplina deve ter no mínimo 3 caracteres.");

        if (!int.TryParse(txtCargaHoraria.Text, out int cargaHoraria) || cargaHoraria <= 0)
            return Campos.ExibirErro(this, txtCargaHoraria, "Informe a carga horária da disciplina, em horas. Ela deve ser maior que zero.");

        return true;
    }

    private Disciplina LerDisciplinaDosCampos()
    {
        return new Disciplina
        {
            IdDisciplina = disciplinaEmEdicao?.IdDisciplina ?? 0,
            Codigo = txtCodigo.Text.Trim().ToUpper(),
            Nome = txtNome.Text.Trim(),
            CargaHoraria = int.Parse(txtCargaHoraria.Text)
        };
    }

    private async void BtnSalvarClick(object? sender, EventArgs e)
    {
        if (!ValidarCampos())
            return;

        Disciplina disciplina = LerDisciplinaDosCampos();
        bool novoCadastro = disciplinaEmEdicao is null;

        try
        {
            if (novoCadastro)
                await InserirDisciplinaAsync(disciplina);
            else
                await AtualizarDisciplinaAsync(disciplina);

            await CarregarDisciplinasAsync();

            if (IsDisposed)
                return;

            PrepararNovo();

            MessageBox.Show(this,
                novoCadastro ? "Disciplina cadastrada com sucesso." : "Dados da disciplina atualizados com sucesso.",
                novoCadastro ? "Cadastro concluído" : "Atualização concluída",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (MySqlException ex) when (ex.Number == ErroEntradaDuplicada)
        {
            Campos.ExibirErro(this, txtCodigo,
                $"O código {disciplina.Codigo} já pertence a outra disciplina. Informe um código diferente.",
                "Código já cadastrado");
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível salvar: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SelecionarDisciplina(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (grade.Rows[e.RowIndex].DataBoundItem is not DataRowView linha)
            return;

        disciplinaEmEdicao = new Disciplina
        {
            IdDisciplina = Convert.ToInt32(linha["IdDisciplina"]),
            Codigo = linha["Codigo"].ToString() ?? "",
            Nome = linha["Nome"].ToString() ?? "",
            CargaHoraria = Convert.ToInt32(linha["CargaHoraria"])
        };

        txtCodigo.Text = disciplinaEmEdicao.Codigo;
        txtNome.Text = disciplinaEmEdicao.Nome;
        txtCargaHoraria.Text = disciplinaEmEdicao.CargaHoraria.ToString();

        btnSalvar.Text = "Atualizar";
        btnExcluir.Enabled = true;
    }

    private async void BtnExcluirClick(object? sender, EventArgs e)
    {
        Disciplina? disciplina = disciplinaEmEdicao;
        if (disciplina is null)
            return;

        var resposta = MessageBox.Show(this,
            $"Deseja realmente excluir a disciplina \"{disciplina.Nome}\" (código {disciplina.Codigo})?",
            "Confirmar exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (resposta != DialogResult.Yes)
            return;

        try
        {
            await ExcluirDisciplinaAsync(disciplina.IdDisciplina);
            await CarregarDisciplinasAsync();

            if (IsDisposed)
                return;

            PrepararNovo();

            MessageBox.Show(this, "Disciplina excluída com sucesso.",
                "Exclusão concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (MySqlException ex) when (ex.Number == ErroRegistroVinculado)
        {
            MessageBox.Show(this,
                $"A disciplina \"{disciplina.Nome}\" tem alunos matriculados ou professores vinculados. " +
                "Remova as matrículas e os vínculos dela na tela de Matrículas antes de excluí-la.",
                "Exclusão não permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível excluir: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CarregarDisciplinasAsync()
    {
        const string sql = "SELECT IdDisciplina, Codigo, Nome, CargaHoraria FROM Disciplina ORDER BY Codigo";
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

    private static async Task InserirDisciplinaAsync(Disciplina disciplina)
    {
        const string sql = "INSERT INTO Disciplina (Codigo, Nome, CargaHoraria) " +
                           "VALUES (@codigo, @nome, @cargaHoraria)";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        AdicionarParametrosDisciplina(comando, disciplina);
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task AtualizarDisciplinaAsync(Disciplina disciplina)
    {
        const string sql = "UPDATE Disciplina SET Codigo = @codigo, Nome = @nome, " +
                           "CargaHoraria = @cargaHoraria WHERE IdDisciplina = @idDisciplina";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        AdicionarParametrosDisciplina(comando, disciplina);
        comando.Parameters.Add("@idDisciplina", MySqlDbType.Int32).Value = disciplina.IdDisciplina;
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task ExcluirDisciplinaAsync(int idDisciplina)
    {
        const string sql = "DELETE FROM Disciplina WHERE IdDisciplina = @idDisciplina";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idDisciplina", MySqlDbType.Int32).Value = idDisciplina;
        await comando.ExecuteNonQueryAsync();
    }

    private static void AdicionarParametrosDisciplina(MySqlCommand comando, Disciplina disciplina)
    {
        comando.Parameters.Add("@codigo", MySqlDbType.VarChar).Value = disciplina.Codigo;
        comando.Parameters.Add("@nome", MySqlDbType.VarChar).Value = disciplina.Nome;
        comando.Parameters.Add("@cargaHoraria", MySqlDbType.Int32).Value = disciplina.CargaHoraria;
    }
}