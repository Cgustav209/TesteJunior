namespace TesteJunior.Model.DTO
{
    public class CubeDTO
    {
        public string Nome { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;

        public string Esporte { get; set; } = string.Empty;
        public List<Atleta> Atletas { get; set; } = new List<Atleta>();

    }
}
