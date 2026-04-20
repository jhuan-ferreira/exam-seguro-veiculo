using Microsoft.AspNetCore.Mvc;
using SeguroVeiculos.Application.Reports.Response;
using SeguroVeiculos.Application.Seguros.Services;

namespace SeguroVeiculos.Api.Controllers;

[ApiController]
[Route("api/relatorios")]
[Produces("application/json")]
public sealed class RelatoriosController : ControllerBase
{
    private readonly SeguroService _seguroService;

    public RelatoriosController(SeguroService seguroService)
    {
        _seguroService = seguroService;
    }

    /// <summary>
    /// Gera o relatorio JSON com medias aritmeticas dos seguros.
    /// </summary>
    [HttpGet("medias-seguros")]
    [ProducesResponseType(typeof(RelatorioMediasSegurosResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GerarMediasSeguros(CancellationToken cancellationToken)
    {
        var relatorio = await _seguroService.GerarRelatorioMediasAsync(cancellationToken);
        return Ok(relatorio);
    }
}
