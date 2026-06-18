using Microsoft.AspNetCore.Mvc;
using UnitConversionAPI.Models.Requests;
using UnitConversionAPI.Models.Responses;
using UnitConversionAPI.Services.Interfaces;

namespace UnitConversionAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _service;

    public ConversionController(
        IConversionService service)
    {
        _service = service;
    }

    [HttpPost("convert")]
    public IActionResult Convert(
        ConversionRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var result =
            _service.Convert(
                request.Category,
                request.FromUnit,
                request.ToUnit,
                request.Value);

        return Ok(
            new ConversionResponse
            {
                OriginalValue = request.Value,
                ConvertedValue = result,
                FromUnit = request.FromUnit,
                ToUnit = request.ToUnit
            });
    }
}