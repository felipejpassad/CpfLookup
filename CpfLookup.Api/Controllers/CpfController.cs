using CpfLookup.Application.DTOs;
using CpfLookup.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CpfLookup.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CpfController : ControllerBase
{
    private readonly ICpfLookupService _cpfLookupService;

    public CpfController(ICpfLookupService cpfLookupService)
    {
        _cpfLookupService = cpfLookupService;
    }

    [HttpGet("findFullCPF")]
    public async Task<ActionResult<CpfLookupResponse>> FindFullCpf(
        [FromQuery] string maskedCpf, 
        [FromQuery] string fullName, 
        [FromQuery] string apiKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(maskedCpf) || string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(apiKey))
        {
            return BadRequest("Masked CPF, Full Name, and API Key are required.");
        }

        var request = new CpfLookupRequest(maskedCpf, fullName, apiKey);
        var response = await _cpfLookupService.FindFullCpfAsync(request, cancellationToken);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }
}
