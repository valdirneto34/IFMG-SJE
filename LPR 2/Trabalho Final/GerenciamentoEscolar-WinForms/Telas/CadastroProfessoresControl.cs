using System.Data;
using MySql.Data.MySqlClient;

namespace GerenciamentoEscolar;

public partial class CadastroProfessoresControl : UserControl
{
    private const int ErroEntradaDuplicada = 1062;
    private const int ErroRegistroVinculado = 1451;
    private Professor? professorEmEdicao;

    public CadastroProfessoresControl()
    {
        MontarTela();
        ConectarEventos();
        PrepararNovo();
        Load += CadastroProfessoresControlLoad;
    }

    private async void CadastroProfessoresControlLoad(object? sender, EventArgs e)
    {
        if (ParentForm is not null)
            ParentForm.AcceptButton = btnSalvar;

        try
        {
            await CarregarProfessorAsync();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível carregar os professores: {ex.Message}",
                "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConectarEventos()
    {
        btnNovo.Click += BtnNovoClick;
        btnSalvar.Click += BtnSalvarClick;
        btnExcluir.Click += BtnExcluirClick;
        grade.CellClick += SelecionarProfessor;

        Campos.ConfigurarNomeProprio(txtNome);
        Campos.ConfigurarEmail(txtEmail);
    }

    private void BtnNovoClick(object? sender, EventArgs e)
    {
        PrepararNovo();
    }

    private void PrepararNovo()
    {
        professorEmEdicao = null;
        txtNome.Clear();
        txtIdentificacaoFuncional.Clear();
        txtEmail.Clear();
        txtAreaAtuacao.Clear();
        grade.ClearSelection();
        btnSalvar.Text = "Salvar";
        btnExcluir.Enabled = false;
        txtNome.Focus();
    }

    private bool ValidarCampos()
    {
        if (txtNome.Text.Trim().Length < 3)
            return Campos.ExibirErro(this, txtNome, "O nome do professor deve ter no mínimo 3 caracteres.");

        if (string.IsNullOrWhiteSpace(txtIdentificacaoFuncional.Text))
            return Campos.ExibirErro(this, txtIdentificacaoFuncional, "Informe a identificação funcional do professor.");

        if (!Campos.EmailValido(txtEmail.Text))
            return Campos.ExibirErro(this, txtEmail, "Informe um endereço de e-mail válido.");

        if (string.IsNullOrWhiteSpace(txtAreaAtuacao.Text))
            return Campos.ExibirErro(this, txtAreaAtuacao, "Informe a área de atuação do professor.");

        return true;
    }

    private Professor LerProfessorDosCampos()
    {
        return new Professor
        {
            IdProfessor = professorEmEdicao?.IdProfessor ?? 0,
            IdentificacaoFuncional = txtIdentificacaoFuncional.Text.Trim(),
            Nome = txtNome.Text.Trim(),
            Email = txtEmail.Text.Trim().ToLower(),
            AreaAtuacao = txtAreaAtuacao.Text.Trim()
        };
    }

    private async void BtnSalvarClick(object? sender, EventArgs e)
    {
        if (!ValidarCampos())
            return;

        Professor professor = LerProfessorDosCampos();
        bool novoCadastro = professorEmEdicao is null;

        try
        {
            if (novoCadastro)
                await InserirProfessorAsync(professor);
            else
                await AtualizarProfessorAsync(professor);

            await CarregarProfessorAsync();

            if (IsDisposed)
                return;

            PrepararNovo();

            MessageBox.Show(this,
                novoCadastro ? "Professor cadastrado com sucesso." : "Dados do professor atualizados com sucesso.",
                novoCadastro ? "Cadastro concluído" : "Atualização concluída",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (MySqlException ex) when (ex.Number == ErroEntradaDuplicada)
        {
            Campos.ExibirErro(this, txtIdentificacaoFuncional,
                $"A matrícula {professor.IdentificacaoFuncional} já pertence a outro professor. Informe uma matrícula diferente.",
                "Matrícula já cadastrada");
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível salvar: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SelecionarProfessor(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        if (grade.Rows[e.RowIndex].DataBoundItem is not DataRowView linha)
            return;

        professorEmEdicao = new Professor
        {
            IdProfessor = Convert.ToInt32(linha["IdProfessor"]),
            IdentificacaoFuncional = linha["IdentificacaoFuncional"].ToString() ?? "",
            Nome = linha["Nome"].ToString() ?? "",
            Email = linha["Email"].ToString() ?? "",
            AreaAtuacao = linha["AreaAtuacao"].ToString() ?? ""
        };

        txtNome.Text = professorEmEdicao.Nome;
        txtIdentificacaoFuncional.Text = professorEmEdicao.IdentificacaoFuncional;
        txtEmail.Text = professorEmEdicao.Email;
        txtAreaAtuacao.Text = professorEmEdicao.AreaAtuacao;

        btnSalvar.Text = "Atualizar";
        btnExcluir.Enabled = true;
    }

    private async void BtnExcluirClick(object? sender, EventArgs e)
    {
        Professor? professor = professorEmEdicao;
        if (professor is null)
            return;

        var resposta = MessageBox.Show(this,
            $"Deseja realmente excluir o professor \"{professor.Nome}\" (identificação funcional {professor.IdentificacaoFuncional})?",
            "Confirmar exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (resposta != DialogResult.Yes)
            return;

        try
        {
            await ExcluirProfessorAsync(professor.IdProfessor);
            await CarregarProfessorAsync();

            if (IsDisposed)
                return;

            PrepararNovo();

            MessageBox.Show(this, "Professor excluído com sucesso.",
                "Exclusão concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (MySqlException ex) when (ex.Number == ErroRegistroVinculado)
        {
            MessageBox.Show(this,
                $"O professor \"{professor.Nome}\" está vinculado a uma ou mais disciplinas. " +
                "Remova os vínculos dele na tela de Matrículas e vínculos antes de excluí-lo.",
                "Exclusão não permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível excluir: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CarregarProfessorAsync()
    {
        const string sql = "SELECT IdProfessor, IdentificacaoFuncional, Nome, Email, AreaAtuacao FROM Professor ORDER BY IdentificacaoFuncional";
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

    private static async Task InserirProfessorAsync(Professor professor)
    {
        const string sql = "INSERT INTO Professor (IdentificacaoFuncional, Nome, AreaAtuacao, Email) " +
                           "VALUES (@identificacaoFuncional, @nome, @areaAtuacao, @email)";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        AdicionarParametrosProfessor(comando, professor);
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task AtualizarProfessorAsync(Professor professor)
    {
        const string sql = "UPDATE Professor SET IdentificacaoFuncional = @identificacaoFuncional, Nome = @nome, " +
                           "AreaAtuacao = @areaAtuacao, Email = @email WHERE IdProfessor = @idProfessor";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        AdicionarParametrosProfessor(comando, professor);
        comando.Parameters.Add("@idProfessor", MySqlDbType.Int32).Value = professor.IdProfessor;
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task ExcluirProfessorAsync(int idProfessor)
    {
        const string sql = "DELETE FROM Professor WHERE IdProfessor = @idProfessor";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idProfessor", MySqlDbType.Int32).Value = idProfessor;
        await comando.ExecuteNonQueryAsync();
    }

    private static void AdicionarParametrosProfessor(MySqlCommand comando, Professor professor)
    {
        comando.Parameters.Add("@identificacaoFuncional", MySqlDbType.VarChar).Value = professor.IdentificacaoFuncional;
        comando.Parameters.Add("@nome", MySqlDbType.VarChar).Value = professor.Nome;
        comando.Parameters.Add("@areaAtuacao", MySqlDbType.VarChar).Value = professor.AreaAtuacao;
        comando.Parameters.Add("@email", MySqlDbType.VarChar).Value = professor.Email;
    }
}