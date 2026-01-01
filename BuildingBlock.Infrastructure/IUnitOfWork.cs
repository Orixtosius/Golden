using System;
using System.Collections.Generic;
using System.Text;

namespace BuildingBlock.Infrastructure
{
    public interface IUnitOfWork
    {
        public Task SaveChangesAsync(CancellationToken cancellationToken);
    }
}
