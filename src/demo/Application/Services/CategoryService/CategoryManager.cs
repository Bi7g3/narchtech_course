using Application.Features.Categories.Rules;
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

namespace Application.Services.CategoryService;
public class CategoryManager : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMapper _mapper;
    private readonly CategoryBusinessRules _categoryBusinessRules;

    public CategoryManager(ICategoryRepository categoryRepository, IMapper mapper, CategoryBusinessRules categoryBusinessRules = null)
    {
        _categoryRepository = categoryRepository;
        _mapper = mapper;
        _categoryBusinessRules = categoryBusinessRules;
    }

    public async Task<Category> AddAsync(Category category)
    {
        Category addCategory=await _categoryRepository.AddAsync(category);
        return addCategory;
    }

    public async Task<Category> DeleteAsync(Category category, bool permanent = false)
    {
        Category deleteCategory = await _categoryRepository.DeleteAsync(category, permanent);
        return deleteCategory;
    }

    public async Task<Category?> GetAsync(Expression<Func<Category, bool>> predicate, Func<IQueryable<Category>, IIncludableQueryable<Category, object>>? include = null, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
        Category? category=await _categoryRepository.GetAsync(predicate,include,withDeleted,enableTracking,cancellationToken);
        return category;
    }

    public async Task<IPaginate<Category>?> GetListAsync(Expression<Func<Category, bool>>? predicate = null, Func<IQueryable<Category>, IOrderedQueryable<Category>>? orderBy = null, Func<IQueryable<Category>, IIncludableQueryable<Category, object>>? include = null, int index = 0, int size = 10, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
        IPaginate<Category> categoryList=await _categoryRepository.GetListAsync(predicate,orderBy,include,index,size,withDeleted,enableTracking,cancellationToken);
        return categoryList;
    }

    public async Task<Category> UpdateAsync(Category category)
    {
        Category updateCategory = await _categoryRepository.UpdateAsync(category);
        return updateCategory;
    }
}
