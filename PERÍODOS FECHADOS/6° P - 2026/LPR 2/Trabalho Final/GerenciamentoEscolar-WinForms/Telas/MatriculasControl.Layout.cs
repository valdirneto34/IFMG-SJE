namespace GerenciamentoEscolar;

public partial class MatriculasControl : UserControl
{
    private void MontarTela()
    {
        Text = "Matrículas e vínculos";
        AutoScaleMode = AutoScaleMode.Font;

        var layoutTelaMatriculas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 8, 14, 8),
            ColumnCount = 2,
            RowCount = 3
        };
        layoutTelaMatriculas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutTelaMatriculas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        layoutTelaMatriculas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaMatriculas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaMatriculas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        layoutTelaMatriculas.Controls.Add(Estilo.CriarTitulo("Disciplina selecionada"), 0, 0);
        layoutTelaMatriculas.Controls.Add(cmbDisciplinas, 0, 1);
        layoutTelaMatriculas.SetColumnSpan(cmbDisciplinas, 2);

        MontarGrupoVinculo(grupoAlunosCadastrados, cmbAluno, btnIncluirAluno, painelAlunos);
        MontarGrupoVinculo(grupoProfessoresVinculados, cmbProfessor, btnIncluirProfessor, painelProfessores);

        layoutTelaMatriculas.Controls.Add(grupoAlunosCadastrados, 0, 2);
        layoutTelaMatriculas.Controls.Add(grupoProfessoresVinculados, 1, 2);

        Controls.Add(layoutTelaMatriculas);
    }

    private readonly GroupBox grupoAlunosCadastrados = new()
    {
        Text = "Alunos matriculados",
        Font = new Font("Segoe UI", 14F, FontStyle.Bold),
        ForeColor = Estilo.AzulEscuro,
        Dock = DockStyle.Fill,
        Padding = new Padding(12)
    };

    private readonly GroupBox grupoProfessoresVinculados = new()
    {
        Text = "Professores vinculados",
        Font = new Font("Segoe UI", 14F, FontStyle.Bold),
        ForeColor = Estilo.AzulEscuro,
        Dock = DockStyle.Fill,
        Padding = new Padding(12)
    };

    private static void MontarGrupoVinculo(GroupBox grupo, ComboBox combo, Button botaoIncluir, FlowLayoutPanel painelLista)
    {
        var layoutInterno = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular),
            ForeColor = Color.Black,
            ColumnCount = 2,
            RowCount = 3
        };
        layoutInterno.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutInterno.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        layoutInterno.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutInterno.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutInterno.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var lblAdicionar = new Label
        {
            Text = "Adicionar:",
            AutoSize = true,
            ForeColor = Estilo.CinzaTexto,
            Margin = new Padding(3, 4, 3, 2)
        };

        combo.Margin = new Padding(3, 4, 8, 10);
        botaoIncluir.Margin = new Padding(0, 3, 3, 10);

        layoutInterno.Controls.Add(lblAdicionar, 0, 0);
        layoutInterno.SetColumnSpan(lblAdicionar, 2);

        layoutInterno.Controls.Add(combo, 0, 1);
        layoutInterno.Controls.Add(botaoIncluir, 1, 1);

        layoutInterno.Controls.Add(painelLista, 0, 2);
        layoutInterno.SetColumnSpan(painelLista, 2);

        painelLista.SizeChanged += (sender, e) =>
        {
            foreach (Control item in painelLista.Controls)
                item.Width = Math.Max(100, painelLista.ClientSize.Width - 8);
        };

        grupo.Controls.Add(layoutInterno);
    }

    private static FlowLayoutPanel CriarPainelLista()
    {
        return new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(2)
        };
    }

    private readonly ComboBox cmbDisciplinas = Estilo.CriarCaixaSelecao(1);
    private readonly ComboBox cmbAluno = Estilo.CriarCaixaSelecao(2);
    private readonly ComboBox cmbProfessor = Estilo.CriarCaixaSelecao(4);
    private readonly Button btnIncluirAluno = Estilo.CriarBotaoPrincipal("Incluir", 3);
    private readonly Button btnIncluirProfessor = Estilo.CriarBotaoPrincipal("Incluir", 5);

    private readonly FlowLayoutPanel painelAlunos = CriarPainelLista();
    private readonly FlowLayoutPanel painelProfessores = CriarPainelLista();
}