namespace GerenciamentoEscolar;

public partial class InicioControl : UserControl
{
    private void MontarTela()
    {
        Text = "Início";
        AutoScaleMode = AutoScaleMode.Font;

        var painelCards = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 90,
            Padding = new Padding(0, 5, 0, 5)
        };
        painelCards.Controls.Add(CriarCard("ALUNOS", lblQtdAlunos));
        painelCards.Controls.Add(CriarCard("PROFESSORES", lblQtdProf));
        painelCards.Controls.Add(CriarCard("DISCIPLINAS", lblQtdDisciplina));

        var gradeBotoes = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 110,
            ColumnCount = 3,
            RowCount = 2
        };
        gradeBotoes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        gradeBotoes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        gradeBotoes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));

        gradeBotoes.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
        gradeBotoes.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

        gradeBotoes.Controls.Add(btnNovoAluno, 0, 0);
        gradeBotoes.Controls.Add(btnNovoProfessor, 1, 0);
        gradeBotoes.Controls.Add(btnNovaDisciplina, 2, 0);

        gradeBotoes.Controls.Add(btnGerenciarMatriculas, 0, 1);
        gradeBotoes.Controls.Add(btnEmitirRelatorio, 1, 1);

        grupoAcessoRapido.Controls.Add(gradeBotoes);

        var layoutTela = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 8, 14, 8),
            ColumnCount = 1,
            RowCount = 3
        };
        layoutTela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        layoutTela.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTela.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTela.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        layoutTela.Controls.Add(Estilo.CriarTitulo("Visão Geral"), 0, 0);
        layoutTela.Controls.Add(painelCards, 0, 1);
        layoutTela.Controls.Add(grupoAcessoRapido, 0, 2);

        Controls.Add(layoutTela);
    }

    private readonly GroupBox grupoAcessoRapido = new()
    {
        Text = "Acesso rápido",
        Font = new Font("Segoe UI", 14F, FontStyle.Bold),
        ForeColor = Estilo.AzulEscuro,
        Dock = DockStyle.Fill,
        Padding = new Padding(12)
    };

    private readonly Label lblQtdAlunos = CriarLabelQuantidade();
    private readonly Label lblQtdProf = CriarLabelQuantidade();
    private readonly Label lblQtdDisciplina = CriarLabelQuantidade();

    private readonly Button btnNovoAluno = CriarBotaoRapido("Novo aluno");
    private readonly Button btnNovoProfessor = CriarBotaoRapido("Novo professor");
    private readonly Button btnNovaDisciplina = CriarBotaoRapido("Nova disciplina");
    private readonly Button btnGerenciarMatriculas = CriarBotaoRapido("Gerenciar matrículas");
    private readonly Button btnEmitirRelatorio = CriarBotaoRapido("Emitir relatório");

    private static Panel CriarCard(string titulo, Label lblQuantidade)
    {
        var card = new Panel
        {
            BackColor = Estilo.AzulClaro,
            BorderStyle = BorderStyle.None,
            Size = new Size(160, 75),
            Padding = new Padding(10),
            Margin = new Padding(0, 0, 15, 0)
        };

        card.Controls.Add(new Label
        {
            Text = titulo,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            ForeColor = Color.Gray,
            Location = new Point(12, 10),
            AutoSize = true
        });
        card.Controls.Add(lblQuantidade);

        return card;
    }

    private static Label CriarLabelQuantidade()
    {
        return new Label
        {
            Text = "0",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = Estilo.AzulEscuro,
            Location = new Point(10, 28),
            AutoSize = true
        };
    }

    private static Button CriarBotaoRapido(string texto)
    {
        var botao = new Button
        {
            Text = texto,
            Dock = DockStyle.Fill,
            Height = 38,
            Margin = new Padding(6),
            Padding = new Padding(10, 0, 0, 0),
            BackColor = Estilo.AzulClaro,
            ForeColor = Estilo.AzulEscuro,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        botao.FlatAppearance.BorderColor = Estilo.AzulBorda;
        botao.FlatAppearance.BorderSize = 1;
        botao.FlatAppearance.MouseOverBackColor = Estilo.AzulClaroDestaque;

        return botao;
    }
}