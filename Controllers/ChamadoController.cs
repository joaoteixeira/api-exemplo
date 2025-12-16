using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ApiServico.Models.Dtos;
using ApiServico.Models;
using ApiServico.DataContexts;
using Microsoft.EntityFrameworkCore;
using ApiServico.Controllers;
using Microsoft.AspNetCore.Authorization;

namespace ApiServico.Controllers
{
    [Route("/chamados")]
    [ApiController]
    [Authorize]
    public class ChamadoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ChamadoController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> BuscarTodos()
        {
            var chamados = await _context.Chamados.ToListAsync();

            return Ok(chamados);
        }

        public async Task<IActionResult> Criar([FromBody] ChamadoDto novoChamado)
        {
            var chamado = new Chamado()
            {
                Titulo = novoChamado.Titulo,
                Descricao = novoChamado.Descricao,
            };

            await _context.Chamados.AddAsync(chamado);

            return Created("", chamado);
        }

        public async Task<IActionResult> Atualizar(int id, ...)
        {
            // var chamado = await FirstOrDefaultAsync(x => x.Id == id);

            await _context.SaveChangesAsync();

            return Ok(chamado);
        }

        public async Task<IActionResult> Remover(int id)
        {
            return NoContent();
        }


    }
}
