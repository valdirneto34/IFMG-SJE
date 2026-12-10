namespace GerenciamentoEscolar;

public partial class RelatoriosControl : UserControl
{
    private void MontarTela()
    {
        Text = "Relatórios";
        AutoScaleMode = AutoScaleMode.Font;

        var lblSelecione = Estilo.CriarTitulo("Selecione o relatório");
        var lblFiltro = new Label { Text = "Filtro de disciplina:", AutoSize = true };

        var opcoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            Margin = new Padding(3, 3, 3, 8)
        };
        opcoes.Controls.AddRange(new Control[]
        {
            rdbAlunosPorDisciplina, rdbProfessoresPorDisciplina, rdbResumoDisciplinas
        });

        var botoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            TabIndex = 4
        };
        botoes.Controls.AddRange(new Control[]
        {
            btnGerar, btnImprimir, btnExportar
        });

        var layoutTelaRelatorios = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 8, 14, 8),
            ColumnCount = 2,
            RowCount = 6
        };
        layoutTelaRelatorios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layoutTelaRelatorios.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        layoutTelaRelatorios.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaRelatorios.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaRelatorios.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaRelatorios.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaRelatorios.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaRelatorios.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        layoutTelaRelatorios.Controls.Add(lblSelecione, 0, 0);
        layoutTelaRelatorios.SetColumnSpan(lblSelecione, 2);

        layoutTelaRelatorios.Controls.Add(opcoes, 0, 1);
        layoutTelaRelatorios.SetColumnSpan(opcoes, 2);

        layoutTelaRelatorios.Controls.Add(lblFiltro, 0, 2);

        layoutTelaRelatorios.Controls.Add(cmbDisciplina, 0, 3);
        layoutTelaRelatorios.Controls.Add(botoes, 1, 3);

        layoutTelaRelatorios.Controls.Add(lblPreVisualizacao, 0, 4);
        layoutTelaRelatorios.SetColumnSpan(lblPreVisualizacao, 2);

        layoutTelaRelatorios.Controls.Add(grade, 0, 5);
        layoutTelaRelatorios.SetColumnSpan(grade, 2);

        Controls.Add(layoutTelaRelatorios);
    }

    private readonly RadioButton rdbAlunosPorDisciplina = CriarOpcaoRelatorio("Alunos por disciplina", 0);
    private readonly RadioButton rdbProfessoresPorDisciplina = CriarOpcaoRelatorio("Professores por disciplina", 1);
    private readonly RadioButton rdbResumoDisciplinas = CriarOpcaoRelatorio("Disciplinas: código e carga horária", 2);
    private readonly ComboBox cmbDisciplina = Estilo.CriarCaixaSelecao(3);
    private readonly Button btnGerar = Estilo.CriarBotaoPrincipal("Gerar", 0);
    private readonly Button btnImprimir = Estilo.CriarBotaoSecundario("Imprimir", 1);
    private readonly Button btnExportar = Estilo.CriarBotaoSecundario("Exportar", 2);
    private readonly Label lblPreVisualizacao = Estilo.CriarTitulo("Pré-visualização");
    private readonly DataGridView grade = Estilo.CriarGrade(5);

    private static RadioButton CriarOpcaoRelatorio(string texto, int tabIndex)
    {
        var opcao = new RadioButton
        {
            Text = texto,
            Appearance = Appearance.Button,
            AutoSize = true,
            TabIndex = tabIndex,
            BackColor = Color.White,
            ForeColor = Estilo.AzulEscuro,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleCenter,
            Padding = new Padding(8, 4, 8, 4),
            Margin = new Padding(0, 0, 8, 0),
            Cursor = Cursors.Hand
        };

        opcao.FlatAppearance.BorderColor = Estilo.AzulBorda;
        opcao.FlatAppearance.CheckedBackColor = Estilo.AzulClaro;
        opcao.FlatAppearance.MouseOverBackColor = Estilo.AzulClaroDestaque;

        return opcao;
    }
}