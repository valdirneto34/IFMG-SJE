using MySql.Data.MySqlClient;

namespace GerenciamentoEscolar;

public static class Conexao
{
    private const string StringConexao = "Server=localhost;Port=3306;Database=GerenciamentoEscolar;User ID=app_escola;Password=admin123;";
    public static MySqlConnection Criar()
    {
        return new MySqlConnection(StringConexao);
    }
}