using Domain.Entities;
using Microsoft.EntityFrameworkCore.Query;
using NArchitecture.Core.Persistence.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.CourseService;
public interface ICourseService
{
    Task<Course?> GetAsync(
        Expression<Func<Course, bool>> predicate,
        Func<IQueryable<Course>, IIncludableQueryable<Course, object>>? include = null,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<IPaginate<Course>?> GetListAsync(
        Expression<Func<Course, bool>>? predicate = null,
        Func<IQueryable<Course>, IOrderedQueryable<Course>>? orderBy = null,
        Func<IQueryable<Course>, IIncludableQueryable<Course, object>>? include = null,
        int index = 0,
        int size = 10,
        bool withDeleted = false,
        bool enableTracking = true,
        CancellationToken cancellationToken = default
    );
    Task<Course> AddAsync(Course course);
    Task<Course> UpdateAsync(Course course);
    Task<Course> DeleteAsync(Course course, bool permanent = false);
}
