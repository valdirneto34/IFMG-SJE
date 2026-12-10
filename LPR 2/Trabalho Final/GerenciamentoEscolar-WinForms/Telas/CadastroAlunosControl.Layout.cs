namespace GerenciamentoEscolar;

public partial class CadastroAlunosControl : UserControl
{
    private void MontarTela()
    {
        Text = "Cadastro de alunos";
        AutoScaleMode = AutoScaleMode.Font;


        var lblDadosRegistro = Estilo.CriarTitulo("Dados do registro");
        var lblNome = new Label { Text = "Nome:", AutoSize = true };
        var lblMatricula = new Label { Text = "Matrícula:", AutoSize = true };
        var lblNascimento = new Label { Text = "Data de nascimento:", AutoSize = true };
        var lblEmail = new Label { Text = "E-mail:", AutoSize = true };
        var lblRegistrosCadastrados = Estilo.CriarTitulo("Registros cadastrados");

        var layoutTelaAlunos = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 8, 14, 8),
            ColumnCount = 2,
            RowCount = 8
        };
        layoutTelaAlunos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layoutTelaAlunos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        layoutTelaAlunos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaAlunos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaAlunos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaAlunos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaAlunos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaAlunos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaAlunos.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaAlunos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        layoutTelaAlunos.Controls.Add(lblDadosRegistro, 0, 0);

        layoutTelaAlunos.Controls.Add(lblNome, 0, 1);
        layoutTelaAlunos.Controls.Add(lblMatricula, 1, 1);

        layoutTelaAlunos.Controls.Add(txtNome, 0, 2);
        layoutTelaAlunos.Controls.Add(txtMatricula, 1, 2);

        layoutTelaAlunos.Controls.Add(lblNascimento, 0, 3);
        layoutTelaAlunos.Controls.Add(lblEmail, 1, 3);

        layoutTelaAlunos.Controls.Add(dtpNascimento, 0, 4);
        layoutTelaAlunos.Controls.Add(txtEmail, 1, 4);

        var botoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            TabIndex = 4
        };
        botoes.Controls.AddRange(new Control[]{
            btnNovo, btnSalvar, btnExcluir
        });
        layoutTelaAlunos.Controls.Add(botoes, 0, 5);
        layoutTelaAlunos.SetColumnSpan(botoes, 2);

        layoutTelaAlunos.Controls.Add(lblRegistrosCadastrados, 0, 6);

        grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Matricula", HeaderText = "Matrícula" });
        grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Aluno" });
        grade.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "DataNascimento",
            HeaderText = "Nascimento",
            DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy" }
        });
        grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "E-mail" });
        layoutTelaAlunos.Controls.Add(grade, 0, 7);
        layoutTelaAlunos.SetColumnSpan(grade, 2);

        Controls.Add(layoutTelaAlunos);
    }
    private readonly TextBox txtNome = Estilo.CriarCampoTexto(maxLength: 120, tabIndex: 0, placeholder: "Digite o nome completo");
    private readonly TextBox txtMatricula = Estilo.CriarCampoTexto(maxLength: 20, tabIndex: 1, placeholder: "Digite a matrícula");
    private readonly DateTimePicker dtpNascimento = new()
    {
        Dock = DockStyle.Fill,
        Format = DateTimePickerFormat.Short,
        TabIndex = 2,
        MinDate = new DateTime(1900, 1, 1),
        MaxDate = DateTime.Today,
        Margin = Estilo.MargemCampo
    };
    private readonly TextBox txtEmail = Estilo.CriarCampoTexto(maxLength: 150, tabIndex: 3, placeholder: "exemplo@email.com");
    private readonly Button btnNovo = Estilo.CriarBotaoNovo(0);
    private readonly Button btnSalvar = Estilo.CriarBotaoSalvar(1);
    private readonly Button btnExcluir = Estilo.CriarBotaoExcluir(2);
    private readonly DataGridView grade = Estilo.CriarGrade(5);
}