namespace GerenciamentoEscolar;

public class Disciplina
{
    public int IdDisciplina { get; set; }
    public string Codigo { get; set; } = "";
    public string Nome { get; set; } = "";
    public int CargaHoraria { get; set; }

    public override string ToString() => $"{Codigo} - {Nome}";
}