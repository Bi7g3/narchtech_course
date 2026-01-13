using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Repositories;
public interface ICategoryRepository:IAsyncRepository<Category,Guid>,IRepository<Category,Guid>
{

    // Yeni: İsme göre arama
    Task<IList<Category>> SearchByNameAsync(string name, CancellationToken cancellationToken = default);
}
