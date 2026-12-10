namespace GerenciamentoEscolar;

public partial class CadastroDisciplinasControl : UserControl
{
    private void MontarTela()
    {
        Text = "Cadastro de disciplinas";
        AutoScaleMode = AutoScaleMode.Font;
        txtCodigo.CharacterCasing = CharacterCasing.Upper;


        var lblDadosRegistro = Estilo.CriarTitulo("Dados do registro");
        var lblCodigo = new Label { Text = "Código:", AutoSize = true };
        var lblNome = new Label { Text = "Nome:", AutoSize = true };
        var lblCargaHoraria = new Label { Text = "Carga horária (horas):", AutoSize = true };
        var lblRegistrosCadastrados = Estilo.CriarTitulo("Registros cadastrados");

        var layoutTelaDisciplinas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14, 8, 14, 8),
            ColumnCount = 2,
            RowCount = 8
        };
        layoutTelaDisciplinas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        layoutTelaDisciplinas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

        layoutTelaDisciplinas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaDisciplinas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaDisciplinas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaDisciplinas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaDisciplinas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaDisciplinas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaDisciplinas.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutTelaDisciplinas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        layoutTelaDisciplinas.Controls.Add(lblDadosRegistro, 0, 0);

        layoutTelaDisciplinas.Controls.Add(lblCodigo, 0, 1);
        layoutTelaDisciplinas.Controls.Add(lblNome, 1, 1);

        layoutTelaDisciplinas.Controls.Add(txtCodigo, 0, 2);
        layoutTelaDisciplinas.Controls.Add(txtNome, 1, 2);

        layoutTelaDisciplinas.Controls.Add(lblCargaHoraria, 0, 3);

        layoutTelaDisciplinas.Controls.Add(txtCargaHoraria, 0, 4);

        var botoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            TabIndex = 3
        };
        botoes.Controls.AddRange(new Control[]{
            btnNovo, btnSalvar, btnExcluir
        });
        layoutTelaDisciplinas.Controls.Add(botoes, 0, 5);
        layoutTelaDisciplinas.SetColumnSpan(botoes, 2);

        layoutTelaDisciplinas.Controls.Add(lblRegistrosCadastrados, 0, 6);

        grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Codigo", HeaderText = "Código" });
        grade.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Nome", HeaderText = "Disciplina" });
        grade.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "CargaHoraria",
            HeaderText = "Carga horária",
            DefaultCellStyle = new DataGridViewCellStyle { Format = "0' h'" }
        });
        layoutTelaDisciplinas.Controls.Add(grade, 0, 7);
        layoutTelaDisciplinas.SetColumnSpan(grade, 2);

        Controls.Add(layoutTelaDisciplinas);
    }
    private readonly TextBox txtCodigo = Estilo.CriarCampoTexto(maxLength: 20, tabIndex: 0, placeholder: "Digite o código (ex.: LP2)");
    private readonly TextBox txtNome = Estilo.CriarCampoTexto(maxLength: 120, tabIndex: 1, placeholder: "Digite o nome da disciplina");
    private readonly TextBox txtCargaHoraria = Estilo.CriarCampoTexto(maxLength: 4, tabIndex: 2, placeholder: "Digite a carga horária em horas");
    private readonly Button btnNovo = Estilo.CriarBotaoNovo(0);
    private readonly Button btnSalvar = Estilo.CriarBotaoSalvar(1);
    private readonly Button btnExcluir = Estilo.CriarBotaoExcluir(2);
    private readonly DataGridView grade = Estilo.CriarGrade(4);
}