using BuildingBlock.Application;
using Microsoft.AspNetCore.Mvc;
using Sales.Application.Buying;
using Sales.Application.Pricing;
using Sales.Application.Selling;

namespace Sales.API.Contoller;

[ApiController]
[Route("gold")]
public class GoldController : ControllerBase
{
    private readonly IGoldPriceProvider _priceProvider;
    private readonly ICommandHandler<SellGoldCommand, Guid> _sellHandler;
    private readonly ICommandHandler<BuyGoldCommand, Guid> _buyHandler;
    public GoldController(IGoldPriceProvider priceProvider,
        ICommandHandler<SellGoldCommand, Guid> handler,
        ICommandHandler<BuyGoldCommand, Guid> buyHandler)
    {
        _priceProvider = priceProvider;
        _sellHandler = handler;
        _buyHandler = buyHandler;

    }

    [HttpGet("prices")]
    public IActionResult GetCurrentGoldPrice()
    {
        return Ok(_priceProvider.GetLatestBuyPrice());
    }

    [HttpPost("sales")]
    public async Task<IActionResult> SellGold(
        [FromBody] SellGoldCommand command,
        CancellationToken cancellationToken)
    {
        var id = await _sellHandler.Handle(command, cancellationToken);

        return Created($"/sales/{id}", id);
    }

    [HttpPost("purchases")]
    public async Task<IActionResult> BuyGold(
    [FromBody] BuyGoldCommand command,
    CancellationToken cancellationToken)
    {
        var id = await _buyHandler.Handle(command, cancellationToken);

        return Created($"/purchases/{id}", id);
    }
}
