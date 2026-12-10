namespace GerenciamentoEscolar;

public partial class PrincipalForm : Form
{
    private const string TituloSistema = "Gerenciamento Escolar";
    private readonly InicioControl telaInicio;
    private Tela? telaAtual;

    public PrincipalForm()
    {
        MontarTela();
        telaInicio = new InicioControl(Navegar);
        ConectarMenu();
        Load += (sender, e) => Navegar(Tela.Inicio);
    }

    private void ConectarMenu()
    {
        menuInicio.Click += (sender, e) => Navegar(Tela.Inicio);
        menuAlunos.Click += (sender, e) => Navegar(Tela.Alunos);
        menuProfessores.Click += (sender, e) => Navegar(Tela.Professores);
        menuDisciplinas.Click += (sender, e) => Navegar(Tela.Disciplinas);
        menuMatriculas.Click += (sender, e) => Navegar(Tela.Matriculas);
        menuRelatorios.Click += (sender, e) => Navegar(Tela.Relatorios);
    }

    private UserControl? CriarTela(Tela tela)
    {
        return tela switch
        {
            Tela.Inicio => telaInicio,
            Tela.Alunos => new CadastroAlunosControl(),
            Tela.Professores => new CadastroProfessoresControl(),
            Tela.Disciplinas => new CadastroDisciplinasControl(),
            Tela.Matriculas => new MatriculasControl(),
            Tela.Relatorios => new RelatoriosControl(),
            _ => null,
        };
    }

    private async void Navegar(Tela destino)
    {
        if (destino == telaAtual)
            return;

        UserControl? novaTela = CriarTela(destino);

        if (novaTela is null)
        {
            MessageBox.Show(this, "Esta tela ainda está em desenvolvimento.", "Em desenvolvimento",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        TrocarConteudo(novaTela);
        telaAtual = destino;
        Text = $"{TituloSistema} - {novaTela.Text}";
        DestacarMenuAtivo(ItemDoMenu(destino));

        if (destino == Tela.Inicio)
            await telaInicio.CarregarSomaAsync();
    }

    private void TrocarConteudo(UserControl novaTela)
    {
        Control? telaAnterior = painelConteudo.Controls.Count > 0 ? painelConteudo.Controls[0] : null;

        AcceptButton = null;
        novaTela.Dock = DockStyle.Fill;

        painelConteudo.SuspendLayout();
        painelConteudo.Controls.Add(novaTela);

        if (telaAnterior is not null)
        {
            painelConteudo.Controls.Remove(telaAnterior);

            if (telaAnterior != telaInicio)
                telaAnterior.Dispose();
        }

        painelConteudo.ResumeLayout();
    }

    private ToolStripMenuItem ItemDoMenu(Tela tela)
    {
        return tela switch
        {
            Tela.Alunos => menuAlunos,
            Tela.Professores => menuProfessores,
            Tela.Disciplinas => menuDisciplinas,
            Tela.Matriculas => menuMatriculas,
            Tela.Relatorios => menuRelatorios,
            _ => menuInicio,
        };
    }

    private void DestacarMenuAtivo(ToolStripMenuItem itemAtivo)
    {
        foreach (ToolStripItem item in menuPrincipal.Items)
        {
            item.BackColor = Color.Transparent;
            item.ForeColor = Estilo.CinzaTexto;
            item.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        itemAtivo.BackColor = Estilo.AzulClaro;
        itemAtivo.ForeColor = Estilo.AzulEscuro;
        itemAtivo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    }
}