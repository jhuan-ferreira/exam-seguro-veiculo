using Microsoft.AspNetCore.Mvc;
using SeguroVeiculos.Application.Seguros.Requests;
using SeguroVeiculos.Application.Seguros.Responses;
using SeguroVeiculos.Application.Seguros.Services;

namespace SeguroVeiculos.Api.Controllers;

[ApiController]
[Route("api/seguros")]
[Produces("application/json")]
public sealed class SegurosController : ControllerBase
{
    private readonly SeguroService _seguroService;

    public SegurosController(SeguroService seguroService)
    {
        _seguroService = seguroService;
    }

    /// <summary>
    /// Registra um seguro de veiculo.
    /// </summary>
    /// <remarks>Grava veiculo, segurado e valores calculados do seguro em banco relacional.</remarks>
    [HttpPost]
    [ProducesResponseType(typeof(SeguroResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar(
        [FromBody] CriarSeguroRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _seguroService.CriarAsync(request, cancellationToken);
            return CreatedAtAction(nameof(Pesquisar), new { id = response.Id }, response);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { erro = exception.Message });
        }
    }

    /// <summary>
    /// Pesquisa um seguro pelo identificador.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(SeguroResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pesquisar(Guid id, CancellationToken cancellationToken)
    {
        var seguro = await _seguroService.ObterAsync(id, cancellationToken);
        return seguro is null ? NotFound() : Ok(seguro);
    }
}
