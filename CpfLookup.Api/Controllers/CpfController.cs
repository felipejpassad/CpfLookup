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
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(maskedCpf) || string.IsNullOrWhiteSpace(fullName))
        {
            return BadRequest("Masked CPF and Full Name are required.");
        }

        var request = new CpfLookupRequest(maskedCpf, fullName);
        var response = await _cpfLookupService.FindFullCpfAsync(request, cancellationToken);

        if (!response.Success)
        {
            return NotFound(response);
        }

        return Ok(response);
    }
}
