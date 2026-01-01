using BuildingBlock.Infrastructure;
using Sales.Domain;

namespace Sales.Application
{
    public class SellGoldCommandHandler
    {
        private readonly IGoldSaleRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public SellGoldCommandHandler(IGoldSaleRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(SellGoldCommand command, CancellationToken cancellationToken)
        {
            var sale = new GoldSale(command.BuyerName, command.Grams);

            await _repository.AddAsync(sale, cancellationToken);

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return sale.Id;
        }
    }
}
