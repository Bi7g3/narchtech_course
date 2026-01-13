using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.LessonService;
public interface ILessonRepository
{
    Task<Lesson?> GetAsync(
      Expression<Func<Lesson, bool>> predicate,
      Func<IQueryable<Lesson>, IIncludableQueryable<Lesson, object>>? include = null,
      bool withDeleted = false,
      bool enableTracking = true,
      CancellationToken cancellationToken = default
  );
    Task<IPaginate<Lesson>?> GetListAsync(
        Expression<Func<Lesson, bool>>? predicate = null,
        Func<IQueryable<Lesson>, IOrderedQueryable<Lesson>>? orderBy = null,
        Func<IQueryable<Lesson>, IIncludableQueryable<Lesson, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Lesson> AddAsync(Lesson lesson);
    Task<Lesson> UpdateAsync(Lesson lesson);
    Task<Lesson> DeleteAsync(Lesson lesson, bool permanent = false);
}
