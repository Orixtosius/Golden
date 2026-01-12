using BuildingBlock.Infrastructure;
using BuildingBlock.Application;
using Sales.Application.Exceptions;
using Sales.Application.Pricing;
using Sales.Domain;

namespace Sales.Application.Buying;

public class BuyGoldCommandHandler : ICommandHandler<BuyGoldCommand, Guid>
{
    private readonly IGoldSaleRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGoldPriceProvider _priceProvider;

    public BuyGoldCommandHandler(IGoldSaleRepository repository, IUnitOfWork unitOfWork,
        IGoldPriceProvider priceProvider)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _priceProvider = priceProvider;
    }

    public async Task<Guid> Handle(BuyGoldCommand command, CancellationToken cancellationToken)
    {
        GoldTRYPriceSnapshot snapshot;
        try
        {
            var providerResponse = _priceProvider.GetLatestBuyPrice();
            snapshot = providerResponse.Result;
        }
        catch (GoldPriceUnavailableException)
        {
            throw;
        }

        var sale = new GoldSale(command.SellerName, command.Grams, snapshot.PricePerGram);

        await _repository.AddAsync(sale, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return sale.Id;
    }
}
