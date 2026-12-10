namespace GerenciamentoEscolar;

public class Professor
{
    public int IdProfessor { get; set; }
    public string IdentificacaoFuncional { get; set; } = "";
    public string Nome { get; set; } = "";
    public string Email { get; set; } = "";
    public string AreaAtuacao { get; set; } = "";

    public override string ToString() => $"{IdentificacaoFuncional} - {Nome}";
}