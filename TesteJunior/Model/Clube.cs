using System.ComponentModel.DataAnnotations;

namespace TesteJunior.Model
{
    public class Clube
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [Required]
        public string Nome { get; set; } = string.Empty;
        [Required]
        public string Cidade { get; set; } = string.Empty;
        [Required]
        public string Estado { get; set; } = string.Empty;
        [Required]
        public string Esporte { get; set; } = string.Empty;
        [Required]
        public List<Atleta> Atletas { get; set; } = new List<Atleta>();

    }
}
