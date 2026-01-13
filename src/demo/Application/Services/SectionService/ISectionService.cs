using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.SectionService;
public interface ISectionService
{
    Task<Section?> GetAsync(
       Expression<Func<Section, bool>> predicate,
       Func<IQueryable<Section>, IIncludableQueryable<Section, object>>? include = null,
       bool withDeleted = false,
       bool enableTracking = true,
       CancellationToken cancellationToken = default
   );
    Task<IPaginate<Section>?> GetListAsync(
        Expression<Func<Section, bool>>? predicate = null,
        Func<IQueryable<Section>, IOrderedQueryable<Section>>? orderBy = null,
        Func<IQueryable<Section>, IIncludableQueryable<Section, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Section> AddAsync(Section Section);
    Task<Section> UpdateAsync(Section Section);
    Task<Section> DeleteAsync(Section Section, bool permanent = false);

}
