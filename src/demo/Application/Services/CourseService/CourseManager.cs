using Application.Services.Repositories;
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

namespace Application.Services.CourseService;
public class CourseManager : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly IMapper _mapper;

    public CourseManager(ICourseRepository courseRepository, IMapper mapper)
    {
        _courseRepository = courseRepository;
        _mapper = mapper;
    }

    public async Task<Course> AddAsync(Course course)
    {
        Course add=await _courseRepository.AddAsync(course);
        return add;

    }

    public async Task<Course> DeleteAsync(Course course, bool permanent = false)
    {
        Course delete=await _courseRepository.DeleteAsync(course,permanent);
        return delete;
    }

    public async Task<Course?> GetAsync(Expression<Func<Course, bool>> predicate, Func<IQueryable<Course>, IIncludableQueryable<Course, object>>? include = null, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
        Course? course=await _courseRepository.GetAsync(predicate, include, withDeleted, enableTracking, cancellationToken);
        return course;
    }

    public async Task<IPaginate<Course>?> GetListAsync(Expression<Func<Course, bool>>? predicate = null, Func<IQueryable<Course>, IOrderedQueryable<Course>>? orderBy = null, Func<IQueryable<Course>, IIncludableQueryable<Course, object>>? include = null, int index = 0, int size = 10, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
        IPaginate<Course> list=await _courseRepository.GetListAsync(predicate, orderBy, include, index, size, withDeleted, enableTracking, cancellationToken);
        return list;
    }

    public async Task<Course> UpdateAsync(Course course)
    {
        Course update=await _courseRepository.UpdateAsync(course);
        return update;
    }
}
