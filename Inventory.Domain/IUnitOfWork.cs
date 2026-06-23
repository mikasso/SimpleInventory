using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }

}
