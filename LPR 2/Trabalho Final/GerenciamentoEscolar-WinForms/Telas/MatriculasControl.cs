using MySql.Data.MySqlClient;

namespace GerenciamentoEscolar;

public partial class MatriculasControl : UserControl
{
    public MatriculasControl()
    {
        MontarTela();
        btnIncluirAluno.Click += BtnIncluirAlunoClick;
        btnIncluirProfessor.Click += BtnIncluirProfessorClick;
        Load += MatriculasControlLoad;
    }

    private async void MatriculasControlLoad(object? sender, EventArgs e)
    {
        try
        {
            await CarregarDisciplinasAsync();
            await CarregarAlunosDisponiveisAsync();
            await CarregarProfessoresDisponiveisAsync();

            if (IsDisposed)
                return;

            cmbDisciplinas.SelectedIndexChanged += async (s, args) => await CarregarVinculosComTratamentoAsync();

            await CarregarVinculosComTratamentoAsync();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível carregar os dados: {ex.Message}",
                "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task CarregarDisciplinasAsync()
    {
        List<Disciplina> disciplinas = await ConsultaDisciplinas.ListarAsync();

        if (IsDisposed)
            return;

        cmbDisciplinas.Items.Clear();
        foreach (Disciplina disciplina in disciplinas)
            cmbDisciplinas.Items.Add(disciplina);

        if (cmbDisciplinas.Items.Count > 0)
            cmbDisciplinas.SelectedIndex = 0;
    }

    private async Task CarregarAlunosDisponiveisAsync()
    {
        const string sql = "SELECT IdAluno, Matricula, Nome FROM Aluno ORDER BY Nome";
        var alunos = new List<Aluno>();

        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            alunos.Add(new Aluno
            {
                IdAluno = leitor.GetInt32(0),
                Matricula = leitor.GetString(1),
                Nome = leitor.GetString(2)
            });
        }

        if (IsDisposed)
            return;

        cmbAluno.Items.Clear();
        cmbAluno.Items.Add("Selecionar aluno...");
        foreach (Aluno aluno in alunos)
            cmbAluno.Items.Add(aluno);
        cmbAluno.SelectedIndex = 0;
    }

    private async Task CarregarProfessoresDisponiveisAsync()
    {
        const string sql = "SELECT IdProfessor, IdentificacaoFuncional, Nome FROM Professor ORDER BY Nome";
        var professores = new List<Professor>();

        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            professores.Add(new Professor
            {
                IdProfessor = leitor.GetInt32(0),
                IdentificacaoFuncional = leitor.GetString(1),
                Nome = leitor.GetString(2)
            });
        }

        if (IsDisposed)
            return;

        cmbProfessor.Items.Clear();
        cmbProfessor.Items.Add("Selecionar professor...");
        foreach (Professor professor in professores)
            cmbProfessor.Items.Add(professor);

        cmbProfessor.SelectedIndex = 0;
    }
    private static async Task<List<Aluno>> ListarAlunosDaDisciplinaAsync(int idDisciplina)
    {
        const string sql =
            "SELECT a.IdAluno, a.Matricula, a.Nome " +
            "FROM MatriculaAluno m " +
            "JOIN Aluno a ON a.IdAluno = m.IdAluno " +
            "WHERE m.IdDisciplina = @idDisciplina " +
            "ORDER BY a.Nome";

        var alunos = new List<Aluno>();

        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idDisciplina", MySqlDbType.Int32).Value = idDisciplina;
        using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            alunos.Add(new Aluno
            {
                IdAluno = leitor.GetInt32(0),
                Matricula = leitor.GetString(1),
                Nome = leitor.GetString(2)
            });
        }

        return alunos;
    }

    private static async Task<List<Professor>> ListarProfessoresDaDisciplinaAsync(int idDisciplina)
    {
        const string sql =
            "SELECT p.IdProfessor, p.IdentificacaoFuncional, p.Nome " +
            "FROM VinculoProfessor v " +
            "JOIN Professor p ON p.IdProfessor = v.IdProfessor " +
            "WHERE v.IdDisciplina = @idDisciplina " +
            "ORDER BY p.Nome";

        var professores = new List<Professor>();

        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idDisciplina", MySqlDbType.Int32).Value = idDisciplina;
        using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            professores.Add(new Professor
            {
                IdProfessor = leitor.GetInt32(0),
                IdentificacaoFuncional = leitor.GetString(1),
                Nome = leitor.GetString(2)
            });
        }

        return professores;
    }

    private async Task CarregarVinculosComTratamentoAsync()
    {
        if (cmbDisciplinas.SelectedItem is not Disciplina disciplina)
            return;

        try
        {
            List<Aluno> alunosMatriculados = await ListarAlunosDaDisciplinaAsync(disciplina.IdDisciplina);
            List<Professor> professoresVinculados = await ListarProfessoresDaDisciplinaAsync(disciplina.IdDisciplina);

            if (IsDisposed)
                return;

            PreencherListaAlunos(alunosMatriculados, disciplina);
            PreencherListaProfessores(professoresVinculados, disciplina);
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível carregar os vínculos: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PreencherListaAlunos(List<Aluno> alunos, Disciplina disciplina)
    {
        painelAlunos.SuspendLayout();
        painelAlunos.Controls.Clear();

        foreach (Aluno aluno in alunos)
        {
            Panel linha = CriarLinhaVinculo(
                $"{aluno.Matricula} - {aluno.Nome}",
                painelAlunos.ClientSize.Width - 8,
                async () =>
                {
                    DialogResult resposta = MessageBox.Show(this, $"Deseja realmente remover o aluno \"{aluno.Nome}\" (matrícula {aluno.Matricula}) desta disciplina {disciplina}?",
                        "Confirmar exclusão",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button2);

                    if (resposta != DialogResult.Yes)
                        return;

                    try
                    {
                        await RemoverMatriculaAsync(aluno.IdAluno, disciplina.IdDisciplina);
                        await CarregarVinculosComTratamentoAsync();
                        if (IsDisposed) return;
                        MessageBox.Show(this, $"Aluno \"{aluno.Nome}\" removido com sucesso da disciplina {disciplina}",
                        "Excluído com Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show(this, $"Não foi possível remover a matrícula: {ex.Message}",
                            "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                });

            painelAlunos.Controls.Add(linha);
        }

        painelAlunos.ResumeLayout();
    }

    private void PreencherListaProfessores(List<Professor> professores, Disciplina disciplina)
    {
        painelProfessores.SuspendLayout();
        painelProfessores.Controls.Clear();

        foreach (Professor professor in professores)
        {
            Panel linha = CriarLinhaVinculo(
                $"{professor.IdentificacaoFuncional} - {professor.Nome}",
                painelProfessores.ClientSize.Width - 8,
                async () =>
                {
                    DialogResult resposta = MessageBox.Show(this, $"Deseja realmente remover o vínculo do professor \"{professor.Nome}\" (identificação {professor.IdentificacaoFuncional}) desta disciplina {disciplina}?",
                    "Confirmar exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                    if (resposta != DialogResult.Yes)
                        return;

                    try
                    {
                        await RemoverVinculoProfessorAsync(professor.IdProfessor, disciplina.IdDisciplina);
                        await CarregarVinculosComTratamentoAsync();
                        if (IsDisposed) return;
                        MessageBox.Show(this, $"Professor \"{professor.Nome}\" excluído com sucesso da disciplina {disciplina}.", "Excluído com sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show(this, $"Não foi possível remover o vínculo: {ex.Message}",
                            "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                });

            painelProfessores.Controls.Add(linha);
        }

        painelProfessores.ResumeLayout();
    }

    private async void BtnIncluirAlunoClick(object? sender, EventArgs e)
    {
        if (cmbDisciplinas.SelectedItem is not Disciplina disciplina)
        {
            Campos.ExibirErro(this, cmbDisciplinas, "Selecione uma disciplina primeiro.");
            return;
        }

        if (cmbAluno.SelectedItem is not Aluno aluno)
        {
            Campos.ExibirErro(this, cmbAluno, "Selecione um aluno para matricular.");
            return;
        }

        try
        {
            await InserirMatriculaAsync(aluno.IdAluno, disciplina.IdDisciplina);
            await CarregarVinculosComTratamentoAsync();

            if (IsDisposed)
                return;

            cmbAluno.SelectedIndex = 0;
            MessageBox.Show(this, $"Aluno \"{aluno.Nome}\" matriculado nesta disciplina ({disciplina}) com sucesso.",
                "Matrícula concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.DuplicateKeyEntry)
        {
            Campos.ExibirErro(this, cmbAluno,
                $"O aluno \"{aluno.Nome}\" já está matriculado nesta disciplina ({disciplina}).",
                "Matrícula duplicada");
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível matricular o aluno: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnIncluirProfessorClick(object? sender, EventArgs e)
    {
        if (cmbDisciplinas.SelectedItem is not Disciplina disciplina)
        {
            Campos.ExibirErro(this, cmbDisciplinas, "Selecione uma disciplina primeiro.");
            return;
        }

        if (cmbProfessor.SelectedItem is not Professor professor)
        {
            Campos.ExibirErro(this, cmbProfessor, "Selecione um professor para vincular.");
            return;
        }

        try
        {
            await InserirVinculoProfessorAsync(professor.IdProfessor, disciplina.IdDisciplina);
            await CarregarVinculosComTratamentoAsync();

            if (IsDisposed)
                return;

            cmbProfessor.SelectedIndex = 0;
            MessageBox.Show(this, $"Professor \"{professor.Nome}\" vinculado a esta disciplina ({disciplina}) com sucesso.",
                "Vínculo concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (MySqlException ex) when (ex.Number == (int)MySqlErrorCode.DuplicateKeyEntry)
        {
            Campos.ExibirErro(this, cmbProfessor,
                $"O professor \"{professor.Nome}\" já está vinculado nesta disciplina ({disciplina}).",
                "Vínculo duplicado");
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível vincular o professor: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static async Task InserirMatriculaAsync(int idAluno, int idDisciplina)
    {
        const string sql = "INSERT INTO MatriculaAluno (IdAluno, IdDisciplina) VALUES (@idAluno, @idDisciplina)";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idAluno", MySqlDbType.Int32).Value = idAluno;
        comando.Parameters.Add("@idDisciplina", MySqlDbType.Int32).Value = idDisciplina;
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task InserirVinculoProfessorAsync(int idProfessor, int idDisciplina)
    {
        const string sql = "INSERT INTO VinculoProfessor (IdProfessor, IdDisciplina) VALUES (@idProfessor, @idDisciplina)";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idProfessor", MySqlDbType.Int32).Value = idProfessor;
        comando.Parameters.Add("@idDisciplina", MySqlDbType.Int32).Value = idDisciplina;
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task RemoverMatriculaAsync(int idAluno, int idDisciplina)
    {
        const string sql = "DELETE FROM MatriculaAluno WHERE IdAluno = @idAluno AND IdDisciplina = @idDisciplina";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idAluno", MySqlDbType.Int32).Value = idAluno;
        comando.Parameters.Add("@idDisciplina", MySqlDbType.Int32).Value = idDisciplina;
        await comando.ExecuteNonQueryAsync();
    }

    private static async Task RemoverVinculoProfessorAsync(int idProfessor, int idDisciplina)
    {
        const string sql = "DELETE FROM VinculoProfessor WHERE IdProfessor = @idProfessor AND IdDisciplina = @idDisciplina";
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idProfessor", MySqlDbType.Int32).Value = idProfessor;
        comando.Parameters.Add("@idDisciplina", MySqlDbType.Int32).Value = idDisciplina;
        await comando.ExecuteNonQueryAsync();
    }

    private static Panel CriarLinhaVinculo(string texto, int largura, Func<Task> aoRemover)
    {
        var linha = new Panel
        {
            Width = Math.Max(100, largura),
            Height = 36,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 0, 6)
        };

        var lblTexto = new Label
        {
            Text = texto,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0),
            ForeColor = Estilo.AzulEscuro,
            BackColor = Estilo.AzulClaro,
            AutoEllipsis = true
        };

        var linkRemover = new LinkLabel
        {
            Text = "Remover",
            Dock = DockStyle.Right,
            Width = 68,
            TextAlign = ContentAlignment.MiddleCenter,
            LinkColor = Estilo.VermelhoLink,
            ActiveLinkColor = Estilo.VermelhoLinkAtivo,
            LinkBehavior = LinkBehavior.HoverUnderline,
            BackColor = Estilo.AzulClaro,
            Cursor = Cursors.Hand
        };

        linkRemover.Click += async (sender, e) => await aoRemover();
        linha.Controls.Add(lblTexto);
        linha.Controls.Add(linkRemover);

        return linha;
    }
}