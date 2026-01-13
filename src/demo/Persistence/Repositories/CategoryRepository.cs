using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Repositories;
public class CategoryRepository : EfRepositoryBase<Category, Guid, BaseDbContext>, ICategoryRepository
{
    public CategoryRepository(BaseDbContext context) : base(context)
    {
    }

    

    public async Task<IList<Category>> SearchByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        var result = await GetListAsync(
            predicate: c => c.Name.Contains(name),
            cancellationToken: cancellationToken
        );

        return result.Items;

    }
}
