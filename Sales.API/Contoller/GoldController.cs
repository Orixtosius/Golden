using Microsoft.AspNetCore.Mvc;
using Sales.Application;
using Sales.Application.Exceptions;
using Sales.Application.Pricing;

namespace Sales.API.Contoller;

[ApiController]
[Route("gold")]
public class GoldController : ControllerBase
{
    private readonly IGoldPriceProvider _priceProvider;
    private readonly SellGoldCommandHandler _handler;
    public GoldController(IGoldPriceProvider priceProvider, SellGoldCommandHandler handler)
    {
        _priceProvider = priceProvider;
        _handler = handler;

    }

    [HttpGet("price")]
    public IActionResult GetCurrentGoldPrice()
    {
        try
        {
            var price = _priceProvider.GetLatestTRYPrice();
            return Ok(price);
        }
        catch (GoldPriceUnavailableException)
        {
            return StatusCode(503, "GoldPriceUnavailable");
        }
    }

    [HttpPost("sales")]
    public async Task<IActionResult> SellGold(
        [FromBody] SellGoldCommand command,
        CancellationToken cancellationToken)
    {
        var id = await _handler.Handle(command, cancellationToken);

        return Created($"/sales/{id}", id);
    }
}
