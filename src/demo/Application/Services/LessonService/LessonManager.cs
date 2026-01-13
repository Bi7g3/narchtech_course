using AutoMapper;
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
public class LessonManager : ILessonRepository
{
    private readonly ILessonRepository _lessonRepository;

    public async Task<Lesson> AddAsync(Lesson lesson)
    {
        Lesson addLesson=await _lessonRepository.AddAsync(lesson);
        return addLesson;
    }

    public async Task<Lesson> DeleteAsync(Lesson lesson, bool permanent = false)
    {
       Lesson deleteLesson=await _lessonRepository.DeleteAsync(lesson);
        return deleteLesson;
    }

    public async Task<Lesson?> GetAsync(Expression<Func<Lesson, bool>> predicate, Func<IQueryable<Lesson>, IIncludableQueryable<Lesson, object>>? include = null, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
        Lesson? getLesson = await _lessonRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return getLesson;
    }

    public async Task<IPaginate<Lesson>?> GetListAsync(Expression<Func<Lesson, bool>>? predicate = null, Func<IQueryable<Lesson>, IOrderedQueryable<Lesson>>? orderBy = null, Func<IQueryable<Lesson>, IIncludableQueryable<Lesson, object>>? include = null, int index = 0, int size = 10, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
        IPaginate<Lesson>? getListLesson = await _lessonRepository.GetListAsync(predicate, orderBy, include, index, size, withDeleted, enableTracking, cancellationToken);
        return getListLesson;
    }

    public async Task<Lesson> UpdateAsync(Lesson lesson)
    {
        Lesson updateLesson=await _lessonRepository.UpdateAsync(lesson);
        return updateLesson;
    }
}
