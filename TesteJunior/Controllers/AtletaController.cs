using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using TesteJunior.Model;
using TesteJunior.Model.DTO;

namespace TesteJunior.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AtletaController: ControllerBase
    {
        public List<Atleta> Atletas { get; set; } = new List<Atleta>()
            {
                new Atleta()
                {
                    Id = 1,
                    Nome = "Atleta 1",
                    Posicao = "Atacante",
                    ClubeId = 1
                },
                new Atleta()
                {
                    Id = 2,
                    Nome = "Atleta 2",
                    Posicao = "Meio-campo",
                    ClubeId = 1
                }
            };



        [HttpGet("GetAll/{Atleta}")]
        public List<Atleta> GetAll()
        {
            return Atletas;
        }

        [HttpPost("Create/{Atleta}")]
        public Atleta CreateAtleta(AtletaDTO dadosAtleta)
        {
            Atleta atleta = new Atleta()
            {
                Nome = dadosAtleta.Nome,
                Posicao = dadosAtleta.Posicao,
                ClubeId = dadosAtleta.ClubeId
            };

            Atletas.Add(atleta);

            return atleta;
        }

        [HttpPut("Update/{Atleta}")]
        public string UpdateAtleta(AtletaDTO dadosAtleta, [FromRoute] int id)
        {

            Atleta? atletaEncontrado = Atletas.FirstOrDefault(atleta => atleta.Id == id);
            if (atletaEncontrado == null)
            {
                return $"O atleta com id {id} não foi encontrado";
            }
            atletaEncontrado.Id = id;
            atletaEncontrado.ClubeId = dadosAtleta.ClubeId;
            atletaEncontrado.Posicao = dadosAtleta.Posicao;
            atletaEncontrado.Nome = dadosAtleta.Nome;




            Atletas.Add(atletaEncontrado);

            return $"O atleta {atletaEncontrado} foi ataulizado";
        }

        [HttpDelete("Delete/{Atleta}")]
        public string DeleteAtleta([FromRoute] int id)
        {

            Atleta? atletaEncontrado = Atletas.FirstOrDefault(atleta => atleta.Id == id);
            if (atletaEncontrado == null)
            {
                return $"O atleta com id {id} não foi encontrado";
            }

            Atletas.Remove(atletaEncontrado);

            return $"O atleta {atletaEncontrado} foi removido";
        }
    }
}
