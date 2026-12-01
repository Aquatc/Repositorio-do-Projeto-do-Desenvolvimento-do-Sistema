using Biblioteca.Configs;
using Bibloteca.Configs;
using Bibloteca.Model;
using MySql.Data.MySqlClient;

namespace Bibloteca.DAO
{
    public class EmprestimoDAO
    {
        private readonly Conexao _conexao;

        public EmprestimoDAO(Conexao conexao)
        {
            _conexao = conexao;
        }

        // READ — empréstimos ainda não devolvidos (usado na tela Devolver Livro)
        public List<Emprestimo> ListarEmAberto()
        {
            var lista = new List<Emprestimo>();
            using var con = _conexao.GetConnection();
            using var comando = con.CreateCommand();
            comando.CommandText = @"SELECT e.*, l.titulo_liv, l.autor_liv
                                    FROM emprestimos e
                                    INNER JOIN livros l ON l.id_liv = e.id_liv
                                    WHERE e.devolvido_emp = 0
                                    ORDER BY e.data_prazo_emp";
            using var leitor = comando.ExecuteReader();

            while (leitor.Read())
            {
                lista.Add(new Emprestimo
                {
                    Id = leitor.GetInt32("id_emp"),
                    LivroId = leitor.GetInt32("id_liv"),
                    Leitor = DAOHelper.GetString(leitor, "leitor_emp"),
                    Matricula = DAOHelper.GetString(leitor, "matricula_emp"),
                    DataRetirada = DAOHelper.GetDateOnly(leitor, "data_retirada_emp"),
                    DataPrazo = DAOHelper.GetDateOnly(leitor, "data_prazo_emp"),
                    DataDevolucao = DAOHelper.GetDateOnly(leitor, "data_devolucao_emp"),
                    Observacao = DAOHelper.GetString(leitor, "observacao_emp"),
                    Devolvido = leitor.GetBoolean("devolvido_emp"),
                    LivroTitulo = DAOHelper.GetString(leitor, "titulo_liv"),
                    LivroAutor = DAOHelper.GetString(leitor, "autor_liv")
                });
            }
            return lista;
        }

        // CREATE — alugar: grava o empréstimo e marca o livro como indisponível
        public void Inserir(Emprestimo emprestimo)
        {
            using var con = _conexao.GetConnection();
            using var transacao = con.BeginTransaction();

            using (var marcar = con.CreateCommand())
            {
                marcar.Transaction = transacao;
                marcar.CommandText = "UPDATE livros SET disponivel_liv = 0 WHERE id_liv = @idLivro AND disponivel_liv = 1";
                marcar.Parameters.AddWithValue("@idLivro", emprestimo.LivroId);
                if (marcar.ExecuteNonQuery() == 0)
                {
                    throw new InvalidOperationException("Este livro não está disponível para aluguel.");
                }
            }

            using (var inserir = con.CreateCommand())
            {
                inserir.Transaction = transacao;
                inserir.CommandText = @"INSERT INTO emprestimos
                    (id_liv, leitor_emp, matricula_emp, data_retirada_emp, data_prazo_emp, observacao_emp, devolvido_emp)
                    VALUES
                    (@idLivro, @leitor, @matricula, @retirada, @prazo, @observacao, 0)";
                inserir.Parameters.AddWithValue("@idLivro", emprestimo.LivroId);
                inserir.Parameters.AddWithValue("@leitor", emprestimo.Leitor);
                inserir.Parameters.AddWithValue("@matricula", emprestimo.Matricula);
                inserir.Parameters.AddWithValue("@retirada", emprestimo.DataRetirada!.Value.ToDateTime(TimeOnly.MinValue));
                inserir.Parameters.AddWithValue("@prazo", emprestimo.DataPrazo!.Value.ToDateTime(TimeOnly.MinValue));
                inserir.Parameters.AddWithValue("@observacao", emprestimo.Observacao);
                inserir.ExecuteNonQuery();
            }

            transacao.Commit();
        }

        // UPDATE — devolver: marca o empréstimo como devolvido e libera o livro
        public void Devolver(int idEmprestimo)
        {
            using var con = _conexao.GetConnection();
            using var transacao = con.BeginTransaction();

            using (var liberar = con.CreateCommand())
            {
                liberar.Transaction = transacao;
                liberar.CommandText = @"UPDATE livros SET disponivel_liv = 1
                                        WHERE id_liv = (SELECT id_liv FROM emprestimos WHERE id_emp = @id)";
                liberar.Parameters.AddWithValue("@id", idEmprestimo);
                liberar.ExecuteNonQuery();
            }

            using (var devolver = con.CreateCommand())
            {
                devolver.Transaction = transacao;
                devolver.CommandText = @"UPDATE emprestimos
                                         SET devolvido_emp = 1, data_devolucao_emp = CURDATE()
                                         WHERE id_emp = @id";
                devolver.Parameters.AddWithValue("@id", idEmprestimo);
                devolver.ExecuteNonQuery();
            }

            transacao.Commit();
        }
    }
}