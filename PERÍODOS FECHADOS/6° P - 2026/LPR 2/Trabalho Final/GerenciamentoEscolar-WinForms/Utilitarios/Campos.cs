using System.Globalization;

namespace GerenciamentoEscolar;

public static class Campos
{
    private static readonly string[] Preposicoes = ["da", "de", "do", "das", "dos", "e"];
    private static readonly TextInfo TextInfoPtBr = new CultureInfo("pt-BR").TextInfo;

    public static void ConfigurarNomeProprio(TextBox campo)
    {
        campo.TextChanged += FiltrarNomeProprio;
        campo.Leave += FormatarNomeProprio;
    }

    public static void ConfigurarEmail(TextBox campo)
    {
        campo.Leave += FormatarEmail;
    }

    public static void ConfigurarSomenteDigitos(TextBox campo)
    {
        campo.TextChanged += FiltrarSomenteDigitos;
    }

    public static bool EmailValido(string email)
    {
        email = email.Trim();
        return email.Length >= 5 && email.Contains('@') && email.Contains('.');
    }

    public static bool ExibirErro(IWin32Window dono, Control campo, string mensagem, string titulo = "Erro de validação")
    {
        MessageBox.Show(dono, mensagem, titulo, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        campo.Focus();
        return false;
    }

    private static bool EhCaractereValidoNome(char c)
    {
        return char.IsLetter(c) || c == ' ' || c == '-' || c == '\'';
    }

    private static void FiltrarNomeProprio(object? sender, EventArgs e)
    {
        if (sender is TextBox campo)
            ManterSomente(campo, EhCaractereValidoNome);
    }

    private static void FiltrarSomenteDigitos(object? sender, EventArgs e)
    {
        if (sender is TextBox campo)
            ManterSomente(campo, char.IsAsciiDigit);
    }

    private static void ManterSomente(TextBox campo, Func<char, bool> caracterePermitido)
    {
        int posicaoCursor = campo.SelectionStart;
        string textoFiltrado = new(campo.Text.Where(caracterePermitido).ToArray());

        if (campo.Text != textoFiltrado)
        {
            int diferenca = campo.Text.Length - textoFiltrado.Length;
            campo.Text = textoFiltrado;
            campo.SelectionStart = Math.Max(0, posicaoCursor - diferenca);
        }
    }

    private static void FormatarNomeProprio(object? sender, EventArgs e)
    {
        if (sender is not TextBox campo || string.IsNullOrWhiteSpace(campo.Text))
            return;

        string[] palavras = campo.Text.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (palavras.Length == 0)
            return;

        palavras[0] = TextInfoPtBr.ToTitleCase(palavras[0]);

        for (int i = 1; i < palavras.Length; i++)
        {
            if (!Preposicoes.Contains(palavras[i]))
                palavras[i] = TextInfoPtBr.ToTitleCase(palavras[i]);
        }

        campo.Text = string.Join(" ", palavras);
    }

    private static void FormatarEmail(object? sender, EventArgs e)
    {
        if (sender is TextBox campo)
            campo.Text = campo.Text.Trim().ToLower();
    }
}