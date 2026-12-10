using MySql.Data.MySqlClient;

namespace GerenciamentoEscolar;

public static class ConsultaDisciplinas
{
    public static async Task<List<Disciplina>> ListarAsync()
    {
        const string sql = "SELECT IdDisciplina, Codigo, Nome, CargaHoraria FROM Disciplina ORDER BY Codigo";
        var disciplinas = new List<Disciplina>();

        using var conexao = Conexao.Criar();
        await conexao.OpenAsync();
        using var comando = new MySqlCommand(sql, conexao);
        using var leitor = await comando.ExecuteReaderAsync();

        while (await leitor.ReadAsync())
        {
            disciplinas.Add(new Disciplina
            {
                IdDisciplina = leitor.GetInt32(0),
                Codigo = leitor.GetString(1),
                Nome = leitor.GetString(2),
                CargaHoraria = leitor.GetInt32(3)
            });
        }

        return disciplinas;
    }
}