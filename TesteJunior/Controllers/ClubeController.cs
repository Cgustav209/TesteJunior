using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;
using TesteJunior.Model;
using TesteJunior.Model.DTO;

namespace TesteJunior.Controllers
{
    [ApiController]
    [Route ("api/[controller]")]
    public class ClubeController:ControllerBase
    {
      
            public List<Clube> Clubes { get; set; } = new List<Clube>()
            {
                new Clube()
                {
                    Id = 1,
                    Nome = "Clube 1",
                    Cidade = "Cidade 1",
                    Estado = "Estado 1",
                    Esporte = "Esporte 1"
                },
               
            };
            
           
        
        [HttpGet("GetAll/{Clube}")]
        public List<Clube> GetAll()
        {
            return Clubes;
        }

        [HttpPost("Create")]
        public Clube CreateClube(ClubeDTO dadosClube)
        {
                Clube clube = new Clube()
                {
                    
                    Nome = dadosClube.Nome,
                    Cidade = dadosClube.Cidade,
                    Estado = dadosClube.Estado,
                    Esporte = dadosClube.Esporte
                };

            Clubes.Add(clube);

            return clube;
        }

        [HttpPut("Update/{Clube}")]
        public string UpdateClube(ClubeDTO dadosClube, [FromRoute] int id)
        {

            Clube? clubeEncontrado = Clubes.FirstOrDefault(clube => clube.Id == id);
           
            if (clubeEncontrado == null)
            {
                return $"O clube com id {id} não foi encontrado";
            }
            
      
            clubeEncontrado.Id = id;
            clubeEncontrado.Nome = dadosClube.Nome;
            clubeEncontrado.Cidade = dadosClube.Cidade;
            clubeEncontrado.Estado = dadosClube.Estado;
            clubeEncontrado.Esporte = dadosClube.Esporte;



            Clubes.Add(clubeEncontrado);

            return $"O atleta {clubeEncontrado} foi ataulizado" ;
        }

        [HttpDelete("Delete/{Clube}")]
        public string DeleteAtleta([FromRoute] int id)
        {

            Clube? clubeEncontrado = Clubes.FirstOrDefault(clube => clube.Id == id);

            if (clubeEncontrado == null)
            {
                return $"O clube com id {id} não foi encontrado";
            }

            Clubes.Remove(clubeEncontrado);

            return $"O atleta {clubeEncontrado} foi removido";
        }
    }
}
