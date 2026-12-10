namespace GerenciamentoEscolar;

public class Aluno
{
    public int IdAluno { get; set; }
    public string Matricula { get; set; } = "";
    public string Nome { get; set; } = "";
    public DateTime DataNascimento { get; set; }
    public string Email { get; set; } = "";

    public override string ToString() => $"{Matricula} - {Nome}";
}