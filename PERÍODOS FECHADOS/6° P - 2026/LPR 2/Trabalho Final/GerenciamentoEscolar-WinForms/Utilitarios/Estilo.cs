namespace GerenciamentoEscolar;

public static class Estilo
{
    public static readonly Color AzulEscuro = Color.FromArgb(24, 68, 118);
    public static readonly Color AzulClaro = Color.FromArgb(218, 228, 237);
    public static readonly Color AzulClaroDestaque = Color.FromArgb(198, 214, 228);
    public static readonly Color AzulBorda = Color.FromArgb(180, 198, 214);
    public static readonly Color CinzaTexto = Color.FromArgb(80, 80, 80);
    public static readonly Color VermelhoLink = Color.Firebrick;
    public static readonly Color VermelhoLinkAtivo = Color.DarkRed;
    private static readonly Color VerdeClaro = Color.FromArgb(227, 242, 232);
    private static readonly Color VerdeClaroDestaque = Color.FromArgb(207, 230, 215);
    private static readonly Color RosaClaro = Color.FromArgb(249, 228, 228);
    private static readonly Color RosaClaroDestaque = Color.FromArgb(240, 208, 208);
    public static readonly Padding MargemCampo = new(3, 3, 20, 6);

    public static Label CriarTitulo(string texto)
    {
        return new Label
        {
            Text = texto,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = AzulEscuro
        };
    }

    public static TextBox CriarCampoTexto(int maxLength, int tabIndex, string placeholder)
    {
        return new TextBox
        {
            Dock = DockStyle.Fill,
            MaxLength = maxLength,
            TabIndex = tabIndex,
            PlaceholderText = placeholder,
            Margin = MargemCampo
        };
    }

    public static ComboBox CriarCaixaSelecao(int tabIndex)
    {
        return new ComboBox
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            TabIndex = tabIndex,
            Margin = MargemCampo
        };
    }

    public static Button CriarBotaoPrincipal(string texto, int tabIndex)
    {
        return CriarBotaoAcao(texto, VerdeClaro, VerdeClaroDestaque, tabIndex);
    }

    public static Button CriarBotaoSecundario(string texto, int tabIndex)
    {
        return CriarBotaoAcao(texto, AzulClaro, AzulClaroDestaque, tabIndex);
    }

    public static Button CriarBotaoNovo(int tabIndex)
    {
        return CriarBotaoSecundario("Novo", tabIndex);
    }

    public static Button CriarBotaoSalvar(int tabIndex)
    {
        return CriarBotaoPrincipal("Salvar", tabIndex);
    }

    public static Button CriarBotaoExcluir(int tabIndex)
    {
        return CriarBotaoAcao("Excluir", RosaClaro, RosaClaroDestaque, tabIndex);
    }

    public static DataGridView CriarGrade(int tabIndex)
    {
        var grade = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            TabIndex = tabIndex,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White,
            Margin = new Padding(0, 4, 0, 0),
            EnableHeadersVisualStyles = false
        };

        grade.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grade.ColumnHeadersDefaultCellStyle.BackColor = AzulClaro;
        grade.ColumnHeadersDefaultCellStyle.ForeColor = AzulEscuro;
        grade.ColumnHeadersDefaultCellStyle.SelectionBackColor = AzulClaro;
        grade.ColumnHeadersDefaultCellStyle.SelectionForeColor = AzulEscuro;

        return grade;
    }

    private static Button CriarBotaoAcao(string texto, Color fundo, Color fundoHover, int tabIndex)
    {
        var botao = new Button
        {
            Text = texto,
            Size = new Size(85, 28),
            TabIndex = tabIndex,
            BackColor = fundo,
            ForeColor = AzulEscuro,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };

        botao.FlatAppearance.BorderColor = AzulBorda;
        botao.FlatAppearance.BorderSize = 1;
        botao.FlatAppearance.MouseOverBackColor = fundoHover;

        return botao;
    }
}