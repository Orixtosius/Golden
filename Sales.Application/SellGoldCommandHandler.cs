using BuildingBlock.Infrastructure;
using Sales.Application.Exceptions;
using Sales.Application.Pricing;
using Sales.Domain;

namespace Sales.Application
{
    public class SellGoldCommandHandler
    {
        private readonly IGoldSaleRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IGoldPriceProvider _priceProvider;

        public SellGoldCommandHandler(IGoldSaleRepository repository, IUnitOfWork unitOfWork,
            IGoldPriceProvider priceProvider)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _priceProvider = priceProvider;
        }

        public async Task<Guid> Handle(SellGoldCommand command, CancellationToken cancellationToken)
        {
            GoldTRYPriceSnapshot snapshot;
            try
            {
                var providerResponse = _priceProvider.GetLatestTRYPrice();
                snapshot = providerResponse.Result;
            }
            catch (GoldPriceUnavailableException)
            {
                throw;
            }

            var sale = new GoldSale(command.BuyerName, command.Grams, snapshot.PricePerGram);

            await _repository.AddAsync(sale, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return sale.Id;
        }
    }
}
