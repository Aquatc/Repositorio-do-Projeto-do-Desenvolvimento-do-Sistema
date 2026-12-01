using System.ComponentModel.DataAnnotations;

namespace Bibloteca.Model
{
    public class Livro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O autor é obrigatório.")]
        [StringLength(200, ErrorMessage = "O autor deve ter no máximo 200 caracteres.")]
        public string Autor { get; set; } = string.Empty;

        public DateOnly? DataPublicacao { get; set; }

        [Required(ErrorMessage = "O gênero é obrigatório.")]
        [StringLength(100, ErrorMessage = "O gênero deve ter no máximo 100 caracteres.")]
        public string Genero { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "A descrição deve ter no máximo 2000 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        public bool Disponivel { get; set; } = true;
    }
}