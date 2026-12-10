using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using System.Text;
using MySql.Data.MySqlClient;

namespace GerenciamentoEscolar;

public partial class RelatoriosControl : UserControl
{
    private enum TipoRelatorio
    {
        AlunosPorDisciplina,
        ProfessoresPorDisciplina,
        ResumoDisciplinas
    }

    private const string TextoTodasDisciplinas = "Todas as disciplinas";

    private readonly PrintDocument documentoImpressao = new();
    private int linhaImpressao;
    private int paginaImpressao;

    public RelatoriosControl()
    {
        MontarTela();
        rdbAlunosPorDisciplina.Checked = true;

        documentoImpressao.BeginPrint += IniciarImpressao;
        documentoImpressao.PrintPage += ImprimirPagina;

        Load += RelatoriosControlLoad;
    }

    private async void RelatoriosControlLoad(object? sender, EventArgs e)
    {
        if (ParentForm is not null)
            ParentForm.AcceptButton = btnGerar;

        try
        {
            await CarregarDisciplinasAsync();

            if (IsDisposed)
                return;

            ConectarEventos();
            await GerarRelatorioAsync();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível carregar os relatórios: {ex.Message}",
                "Erro de conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ConectarEventos()
    {
        rdbAlunosPorDisciplina.CheckedChanged += OpcaoRelatorioAlterada;
        rdbProfessoresPorDisciplina.CheckedChanged += OpcaoRelatorioAlterada;
        rdbResumoDisciplinas.CheckedChanged += OpcaoRelatorioAlterada;
        cmbDisciplina.SelectedIndexChanged += async (sender, e) => await GerarComTratamentoAsync();

        btnGerar.Click += async (sender, e) => await GerarComTratamentoAsync();
        btnImprimir.Click += BtnImprimirClick;
        btnExportar.Click += BtnExportarClick;
    }

    private async void OpcaoRelatorioAlterada(object? sender, EventArgs e)
    {
        if (sender is RadioButton opcao && opcao.Checked)
            await GerarComTratamentoAsync();
    }

    private async Task CarregarDisciplinasAsync()
    {
        List<Disciplina> disciplinas = await ConsultaDisciplinas.ListarAsync();

        if (IsDisposed)
            return;

        cmbDisciplina.Items.Clear();
        cmbDisciplina.Items.Add(TextoTodasDisciplinas);

        foreach (Disciplina disciplina in disciplinas)
            cmbDisciplina.Items.Add(disciplina);

        cmbDisciplina.SelectedIndex = 0;
    }

    private async Task GerarComTratamentoAsync()
    {
        try
        {
            await GerarRelatorioAsync();
        }
        catch (MySqlException ex)
        {
            MessageBox.Show(this, $"Não foi possível gerar o relatório: {ex.Message}",
                "Erro no banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task GerarRelatorioAsync()
    {
        TipoRelatorio tipo = TipoSelecionado();
        int idDisciplina = cmbDisciplina.SelectedItem is Disciplina disciplina ? disciplina.IdDisciplina : 0;

        DataTable tabela = await ConsultarAsync(ObterSql(tipo), idDisciplina);

        if (IsDisposed)
            return;

        grade.DataSource = null;
        grade.Columns.Clear();
        ConfigurarColunas(tipo);
        grade.DataSource = tabela;
        grade.ClearSelection();

        string quantidade = tabela.Rows.Count == 1 ? "1 registro" : $"{tabela.Rows.Count} registros";
        lblPreVisualizacao.Text = $"Pré-visualização · {ObterTitulo(tipo)} ({quantidade})";
    }

    private TipoRelatorio TipoSelecionado()
    {
        if (rdbProfessoresPorDisciplina.Checked)
            return TipoRelatorio.ProfessoresPorDisciplina;

        if (rdbResumoDisciplinas.Checked)
            return TipoRelatorio.ResumoDisciplinas;

        return TipoRelatorio.AlunosPorDisciplina;
    }

    private static string ObterTitulo(TipoRelatorio tipo)
    {
        return tipo switch
        {
            TipoRelatorio.ProfessoresPorDisciplina => "Professores por disciplina",
            TipoRelatorio.ResumoDisciplinas => "Disciplinas: código e carga horária",
            _ => "Alunos por disciplina",
        };
    }

    private static string ObterSql(TipoRelatorio tipo)
    {
        return tipo switch
        {
            TipoRelatorio.ProfessoresPorDisciplina =>
                "SELECT d.Codigo, p.IdentificacaoFuncional, p.Nome AS Professor, p.AreaAtuacao " +
                "FROM VinculoProfessor v " +
                "JOIN Professor p ON p.IdProfessor = v.IdProfessor " +
                "JOIN Disciplina d ON d.IdDisciplina = v.IdDisciplina " +
                "WHERE @idDisciplina = 0 OR d.IdDisciplina = @idDisciplina " +
                "ORDER BY d.Codigo, p.Nome",

            TipoRelatorio.ResumoDisciplinas =>
                "SELECT d.Codigo, d.Nome, d.CargaHoraria, " +
                "(SELECT COUNT(*) FROM MatriculaAluno m WHERE m.IdDisciplina = d.IdDisciplina) AS QtdAlunos, " +
                "(SELECT COUNT(*) FROM VinculoProfessor v WHERE v.IdDisciplina = d.IdDisciplina) AS QtdProfessores " +
                "FROM Disciplina d " +
                "WHERE @idDisciplina = 0 OR d.IdDisciplina = @idDisciplina " +
                "ORDER BY d.Codigo",

            _ =>
                "SELECT d.Codigo, a.Matricula, a.Nome AS Aluno, a.Email " +
                "FROM MatriculaAluno m " +
                "JOIN Aluno a ON a.IdAluno = m.IdAluno " +
                "JOIN Disciplina d ON d.IdDisciplina = m.IdDisciplina " +
                "WHERE @idDisciplina = 0 OR d.IdDisciplina = @idDisciplina " +
                "ORDER BY d.Codigo, a.Nome",
        };
    }

    private void ConfigurarColunas(TipoRelatorio tipo)
    {
        switch (tipo)
        {
            case TipoRelatorio.ProfessoresPorDisciplina:
                AdicionarColuna("Codigo", "Disciplina");
                AdicionarColuna("IdentificacaoFuncional", "ID funcional");
                AdicionarColuna("Professor", "Professor");
                AdicionarColuna("AreaAtuacao", "Área");
                break;

            case TipoRelatorio.ResumoDisciplinas:
                AdicionarColuna("Codigo", "Código");
                AdicionarColuna("Nome", "Disciplina");
                AdicionarColuna("CargaHoraria", "Carga horária", "0' h'");
                AdicionarColuna("QtdAlunos", "Alunos");
                AdicionarColuna("QtdProfessores", "Professores");
                break;

            default:
                AdicionarColuna("Codigo", "Disciplina");
                AdicionarColuna("Matricula", "Matrícula");
                AdicionarColuna("Aluno", "Aluno");
                AdicionarColuna("Email", "E-mail");
                break;
        }
    }

    private void AdicionarColuna(string propriedade, string cabecalho, string formato = "")
    {
        grade.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = propriedade,
            HeaderText = cabecalho,
            DefaultCellStyle = new DataGridViewCellStyle { Format = formato }
        });
    }

    private static async Task<DataTable> ConsultarAsync(string sql, int idDisciplina)
    {
        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        comando.Parameters.Add("@idDisciplina", MySqlDbType.Int32).Value = idDisciplina;
        using var leitor = await comando.ExecuteReaderAsync();
        var tabela = new DataTable();
        tabela.Load(leitor);
        return tabela;
    }

    private bool ExisteResultado()
    {
        if (grade.Rows.Count > 0)
            return true;

        MessageBox.Show(this, "O relatório atual não tem registros. Gere um relatório com resultados primeiro.",
            "Relatório vazio", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private void BtnExportarClick(object? sender, EventArgs e)
    {
        if (!ExisteResultado())
            return;

        TipoRelatorio tipo = TipoSelecionado();

        using var dialogo = new SaveFileDialog
        {
            Title = "Exportar relatório",
            Filter = "Arquivo CSV (*.csv)|*.csv",
            FileName = $"{ObterNomeArquivo(tipo)}.csv"
        };

        Form? janela = FindForm();
        DialogResult resultado = janela is null ? dialogo.ShowDialog() : dialogo.ShowDialog(janela);

        if (resultado != DialogResult.OK)
            return;

        try
        {
            File.WriteAllText(dialogo.FileName, MontarCsv(), new UTF8Encoding(true));

            MessageBox.Show(this, $"Relatório exportado para:\n{dialogo.FileName}",
                "Exportação concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, $"Não foi possível salvar o arquivo: {ex.Message}",
                "Erro ao exportar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(this, $"Sem permissão para salvar nesse local: {ex.Message}",
                "Erro ao exportar", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string ObterNomeArquivo(TipoRelatorio tipo)
    {
        return tipo switch
        {
            TipoRelatorio.ProfessoresPorDisciplina => "relatorio-professores-por-disciplina",
            TipoRelatorio.ResumoDisciplinas => "relatorio-resumo-disciplinas",
            _ => "relatorio-alunos-por-disciplina",
        };
    }

    private string MontarCsv()
    {
        var csv = new StringBuilder();
        var cabecalhos = new List<string>();

        foreach (DataGridViewColumn coluna in grade.Columns)
            cabecalhos.Add(EscaparCsv(coluna.HeaderText));

        csv.AppendLine(string.Join(";", cabecalhos));

        foreach (DataGridViewRow linha in grade.Rows)
        {
            var valores = new List<string>();

            foreach (DataGridViewCell celula in linha.Cells)
                valores.Add(EscaparCsv(Convert.ToString(celula.Value, CultureInfo.CurrentCulture) ?? ""));

            csv.AppendLine(string.Join(";", valores));
        }

        return csv.ToString();
    }

    private static string EscaparCsv(string valor)
    {
        if (valor.Contains(';') || valor.Contains('"') || valor.Contains('\n') || valor.Contains('\r'))
            return $"\"{valor.Replace("\"", "\"\"")}\"";

        return valor;
    }

    private void BtnImprimirClick(object? sender, EventArgs e)
    {
        if (!ExisteResultado())
            return;

        documentoImpressao.DocumentName = ObterTitulo(TipoSelecionado());

        using var visualizacao = new PrintPreviewDialog
        {
            Document = documentoImpressao,
            Width = 900,
            Height = 700,
            StartPosition = FormStartPosition.CenterParent
        };

        Form? janela = FindForm();
        if (janela is null)
            visualizacao.ShowDialog();
        else
            visualizacao.ShowDialog(janela);
    }

    private void IniciarImpressao(object? sender, PrintEventArgs e)
    {
        linhaImpressao = 0;
        paginaImpressao = 1;
    }

    private void ImprimirPagina(object? sender, PrintPageEventArgs e)
    {
        if (e.Graphics is not Graphics g)
            return;

        Rectangle area = e.MarginBounds;
        float y = area.Top;

        using var fonteTitulo = new Font("Segoe UI", 14F, FontStyle.Bold);
        using var fonteCabecalho = new Font("Segoe UI", 9F, FontStyle.Bold);
        using var fonteTexto = new Font("Segoe UI", 9F, FontStyle.Regular);
        using var pincelAzul = new SolidBrush(Estilo.AzulEscuro);
        using var pincelFundo = new SolidBrush(Estilo.AzulClaro);
        using var formatoCelula = new StringFormat
        {
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };
        using var formatoRodape = new StringFormat { Alignment = StringAlignment.Far };

        g.DrawString(documentoImpressao.DocumentName, fonteTitulo, pincelAzul, area.Left, y);
        y += fonteTitulo.GetHeight(g) + 2;

        g.DrawString($"Filtro: {cmbDisciplina.Text}   ·   Gerado em {DateTime.Now:dd/MM/yyyy HH:mm}",
            fonteTexto, Brushes.Gray, area.Left, y);
        y += fonteTexto.GetHeight(g) + 10;

        int quantidadeColunas = grade.Columns.Count;
        float larguraColuna = area.Width / (float)quantidadeColunas;
        float alturaLinha = fonteTexto.GetHeight(g) + 8;

        g.FillRectangle(pincelFundo, area.Left, y, area.Width, alturaLinha);
        for (int c = 0; c < quantidadeColunas; c++)
        {
            var celula = new RectangleF(area.Left + c * larguraColuna + 4, y, larguraColuna - 8, alturaLinha);
            g.DrawString(grade.Columns[c].HeaderText, fonteCabecalho, pincelAzul, celula, formatoCelula);
        }
        y += alturaLinha;

        while (linhaImpressao < grade.Rows.Count && y + alturaLinha <= area.Bottom)
        {
            DataGridViewRow linha = grade.Rows[linhaImpressao];

            for (int c = 0; c < quantidadeColunas; c++)
            {
                var celula = new RectangleF(area.Left + c * larguraColuna + 4, y, larguraColuna - 8, alturaLinha);
                string texto = linha.Cells[c].FormattedValue?.ToString() ?? "";
                g.DrawString(texto, fonteTexto, Brushes.Black, celula, formatoCelula);
            }

            g.DrawLine(Pens.Gainsboro, area.Left, y + alturaLinha, area.Right, y + alturaLinha);
            y += alturaLinha;
            linhaImpressao++;
        }

        g.DrawString($"Página {paginaImpressao}", fonteTexto, Brushes.Gray,
            new RectangleF(area.Left, area.Bottom + 10, area.Width, alturaLinha), formatoRodape);

        e.HasMorePages = linhaImpressao < grade.Rows.Count;
        paginaImpressao++;
    }
}