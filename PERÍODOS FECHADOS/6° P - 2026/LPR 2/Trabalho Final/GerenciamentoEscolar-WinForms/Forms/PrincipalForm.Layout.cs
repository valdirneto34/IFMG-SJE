namespace GerenciamentoEscolar;

public partial class PrincipalForm : Form
{
    private void MontarTela()
    {
        Text = TituloSistema;
        ClientSize = new Size(760, 460);
        MinimumSize = new Size(680, 420);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;

        menuPrincipal.Items.AddRange(new ToolStripItem[]
        {
            menuInicio,
            menuAlunos,
            menuProfessores,
            menuDisciplinas,
            menuMatriculas,
            menuRelatorios
        });
        MainMenuStrip = menuPrincipal;

        Controls.Add(painelConteudo);
        Controls.Add(menuPrincipal);
    }

    private readonly MenuStrip menuPrincipal = new()
    {
        BackColor = Color.White,
        Font = new Font("Segoe UI", 10F, FontStyle.Regular)
    };
    private readonly ToolStripMenuItem menuInicio = CriarItemMenu("Início");
    private readonly ToolStripMenuItem menuAlunos = CriarItemMenu("Alunos");
    private readonly ToolStripMenuItem menuProfessores = CriarItemMenu("Professores");
    private readonly ToolStripMenuItem menuDisciplinas = CriarItemMenu("Disciplinas");
    private readonly ToolStripMenuItem menuMatriculas = CriarItemMenu("Matrículas");
    private readonly ToolStripMenuItem menuRelatorios = CriarItemMenu("Relatórios");
    private readonly Panel painelConteudo = new()
    {
        Dock = DockStyle.Fill
    };

    private static ToolStripMenuItem CriarItemMenu(string texto)
    {
        return new ToolStripMenuItem
        {
            Text = texto,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(10, 4, 10, 4)
        };
    }
}