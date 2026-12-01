using System.ComponentModel.DataAnnotations;

namespace Bibloteca.Model
{
    public class Emprestimo
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione um livro.")]
        public int LivroId { get; set; }

        [Required(ErrorMessage = "O nome do leitor é obrigatório.")]
        [StringLength(200, ErrorMessage = "O nome deve ter no máximo 200 caracteres.")]
        public string Leitor { get; set; } = string.Empty;

        [Required(ErrorMessage = "A matrícula é obrigatória.")]
        [StringLength(50, ErrorMessage = "A matrícula deve ter no máximo 50 caracteres.")]
        public string Matricula { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data de retirada é obrigatória.")]
        public DateOnly? DataRetirada { get; set; }

        [Required(ErrorMessage = "A data de devolução é obrigatória.")]
        public DateOnly? DataPrazo { get; set; }

        public DateOnly? DataDevolucao { get; set; }

        [StringLength(1000, ErrorMessage = "A observação deve ter no máximo 1000 caracteres.")]
        public string Observacao { get; set; } = string.Empty;

        public bool Devolvido { get; set; }

        // Vêm do JOIN com a tabela livros (não existem na tabela emprestimos)
        public string LivroTitulo { get; set; } = string.Empty;
        public string LivroAutor { get; set; } = string.Empty;
    }
}