namespace GerenciamentoEscolar;

public partial class CadastroProfessoresControl : UserControl
{
    private void MontarTela()
    {
        Text = "Cadastro de professores";
        AutoScaleMode = AutoScaleMode.Font;

        var lblDadosRegistro = Estilo.CriarTitulo("Dados do registro");
        var lblNome = new Label { Text = "Nome:", AutoSize = true };
        var lblIdentificacao = new Label { Text = "Identificação funcional:", AutoSize = true };
        var lblEmail = new Label { Text = "E-mail:", AutoSize = true };
        var lblAreaAtuacao = new Label { Text = "Área de atuação:", AutoSize = true };
        var lblRegistrosCadastrados = Estilo.CriarTitulo("Registros cadastrados");

        var layoutTelaProfessores = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 8, 14, 8),
            ColumnCount = 2,
            RowCount = 8
        };
        layoutTelaProfessores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layoutTelaProfessores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        layoutTelaProfessores.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaProfessores.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaProfessores.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaProfessores.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaProfessores.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaProfessores.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaProfessores.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaProfessores.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        layoutTelaProfessores.Controls.Add(lblDadosRegistro, 0, 0);

        layoutTelaProfessores.Controls.Add(lblNome, 0, 1);
        layoutTelaProfessores.Controls.Add(lblIdentificacao, 1, 1);

        layoutTelaProfessores.Controls.Add(txtNome, 0, 2);
        layoutTelaProfessores.Controls.Add(txtIdentificacaoFuncional, 1, 2);

        layoutTelaProfessores.Controls.Add(lblEmail, 0, 3);
        layoutTelaProfessores.Controls.Add(lblAreaAtuacao, 1, 3);

        layoutTelaProfessores.Controls.Add(txtEmail, 0, 4);
        layoutTelaProfessores.Controls.Add(txtAreaAtuacao, 1, 4);

        var botoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            TabIndex = 4
        };
        botoes.Controls.AddRange(new Control[]{
            btnNovo, btnSalvar, btnExcluir
        });
        layoutTelaProfessores.Controls.Add(botoes, 0, 5);
        layoutTelaProfessores.SetColumnSpan(botoes, 2);

        layoutTelaProfessores.Controls.Add(lblRegistrosCadastrados, 0, 6);

        grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IdentificacaoFuncional", HeaderText = "ID funcional" });
        grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Professor" });
        grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "AreaAtuacao", HeaderText = "Área" });
        grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "E-mail" });

        layoutTelaProfessores.Controls.Add(grade, 0, 7);
        layoutTelaProfessores.SetColumnSpan(grade, 2);

        Controls.Add(layoutTelaProfessores);
    }
    private readonly TextBox txtNome = Estilo.CriarCampoTexto(maxLength: 120, tabIndex: 0, placeholder: "Digite o nome completo");
    private readonly TextBox txtIdentificacaoFuncional = Estilo.CriarCampoTexto(maxLength: 30, tabIndex: 1, placeholder: "Digite a identificação funcional");
    private readonly TextBox txtEmail = Estilo.CriarCampoTexto(maxLength: 150, tabIndex: 2, placeholder: "exemplo@email.com");
    private readonly TextBox txtAreaAtuacao = Estilo.CriarCampoTexto(maxLength: 100, tabIndex: 3, placeholder: "Digite a área de atuação");
    private readonly Button btnNovo = Estilo.CriarBotaoNovo(0);
    private readonly Button btnSalvar = Estilo.CriarBotaoSalvar(1);
    private readonly Button btnExcluir = Estilo.CriarBotaoExcluir(2);
    private readonly DataGridView grade = Estilo.CriarGrade(5);
}