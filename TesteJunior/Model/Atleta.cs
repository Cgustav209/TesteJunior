using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TesteJunior.Model
{
    public class Atleta
    {
        [Key]
        [Required]
        public int Id { get; set; }
        [Required]
        public string Nome { get; set; } = string.Empty;
        [Required]
        public string Posicao { get; set; } = string.Empty;
        [Required]
        public int ClubeId { get; set; }

        [ForeignKey("ClubeId")]
        public Clube Clube { get; set; } = new Clube();

    }
}
