using Biblioteca.Configs;
using Biblioteca.Model;
using Bibloteca.Configs;
using Bibloteca.Model;
using MySql.Data.MySqlClient;

namespace Bibloteca.DAO
{
    public class LivroDAO
    {
        private readonly Conexao _conexao;

        public LivroDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        // READ — lista todos os livros
        public List<Livro> Listar()
        {
            var lista = new List<Livro>();
            using var con = _conexao.GetConnection();
            using var comando = con.CreateCommand();
            comando.CommandText = "SELECT * FROM livros ORDER BY titulo_liv";
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(MapearLivro(leitor));
            }
            return lista;
        }

        // READ — somente os livros disponíveis para aluguel
        public List<Livro> ListarDisponiveis()
        {
            var lista = new List<Livro>();
            using var con = _conexao.GetConnection();
            using var comando = con.CreateCommand();
            comando.CommandText = "SELECT * FROM livros WHERE disponivel_liv = 1 ORDER BY titulo_liv";
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(MapearLivro(leitor));
            }
            return lista;
        }

        // READ — um livro pelo ID (null se não existir)
        public Livro? ObterPorId(int id)
        {
            using var con = _conexao.GetConnection();
            using var comando = con.CreateCommand();
            comando.CommandText = "SELECT * FROM livros WHERE id_liv = @id";
            comando.Parameters.AddWithValue("@id", id);

            using var leitor = comando.ExecuteReader();
            if (!leitor.Read())
            {
                return null;
            }
            return MapearLivro(leitor);
        }

        // CREATE
        public void Inserir(Livro livro)
        {
            using var con = _conexao.GetConnection();
            const string sql = @"INSERT INTO livros
                (titulo_liv, autor_liv, data_publicacao_liv, genero_liv, descricao_liv, disponivel_liv)
                VALUES
                (@titulo, @autor, @data, @genero, @descricao, @disponivel)";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            PreencherParametros(comando, livro);
            comando.ExecuteNonQuery();
        }

        // UPDATE
        public void Atualizar(Livro livro)
        {
            using var con = _conexao.GetConnection();
            const string sql = @"UPDATE livros
                SET titulo_liv = @titulo,
                    autor_liv = @autor,
                    data_publicacao_liv = @data,
                    genero_liv = @genero,
                    descricao_liv = @descricao,
                    disponivel_liv = @disponivel
                WHERE id_liv = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            PreencherParametros(comando, livro);
            comando.Parameters.AddWithValue("@id", livro.Id);
            comando.ExecuteNonQuery();
        }

        // DELETE
        public void Excluir(int id)
        {
            using var con = _conexao.GetConnection();
            const string sql = "DELETE FROM livros WHERE id_liv = @id";

            using var comando = con.CreateCommand();
            comando.CommandText = sql;
            comando.Parameters.AddWithValue("@id", id);
            comando.ExecuteNonQuery();
        }

        private static void PreencherParametros(MySqlCommand comando, Livro livro)
        {
            object data = livro.DataPublicacao.HasValue
                ? livro.DataPublicacao.Value.ToDateTime(TimeOnly.MinValue)
                : DBNull.Value;

            comando.Parameters.AddWithValue("@titulo", livro.Titulo);
            comando.Parameters.AddWithValue("@autor", livro.Autor);
            comando.Parameters.AddWithValue("@data", data);
            comando.Parameters.AddWithValue("@genero", livro.Genero);
            comando.Parameters.AddWithValue("@descricao", livro.Descricao);
            comando.Parameters.AddWithValue("@disponivel", livro.Disponivel);
        }

        private static Livro MapearLivro(MySqlDataReader leitor)
        {
            return new Livro
            {
                Id = leitor.GetInt32("id_liv"),
                Titulo = DAOHelper.GetString(leitor, "titulo_liv"),
                Autor = DAOHelper.GetString(leitor, "autor_liv"),
                DataPublicacao = DAOHelper.GetDateOnly(leitor, "data_publicacao_liv"),
                Genero = DAOHelper.GetString(leitor, "genero_liv"),
                Descricao = DAOHelper.GetString(leitor, "descricao_liv"),
                Disponivel = leitor.GetBoolean("disponivel_liv")
            };
        }
    }
}