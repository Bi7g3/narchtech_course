using Application.Features.Categories.Rules;
using Application.Features.Sections.Rules;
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

namespace Application.Services.SectionService;
public class SectionManager : ISectionService
{
    private readonly ISectionRepository _sectionRepository;
   
    private readonly SectionBusinessRules _sectionBusinessRules;

    public SectionManager(ISectionRepository sectionRepository, 
        SectionBusinessRules sectionBusinessRules)
    {
        _sectionRepository = sectionRepository;       
        _sectionBusinessRules = sectionBusinessRules;
    }

    public async Task<Section> AddAsync(Section Section)
    {
        Section addSection=await _sectionRepository.AddAsync(Section);
        return addSection;
    }

    public async Task<Section> DeleteAsync(Section Section, bool permanent = false)
    {
        Section deleteSection = await _sectionRepository.DeleteAsync(Section);
        return deleteSection;
    }

    public async Task<Section?> GetAsync(Expression<Func<Section, bool>> predicate, Func<IQueryable<Section>, IIncludableQueryable<Section, object>>? include = null, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
      Section? getSection=await _sectionRepository.GetAsync(predicate,include,withDeleted,enableTracking,cancellationToken);
        return getSection;
    }

    public async Task<IPaginate<Section>?> GetListAsync(Expression<Func<Section, bool>>? predicate = null, Func<IQueryable<Section>, IOrderedQueryable<Section>>? orderBy = null, Func<IQueryable<Section>, IIncludableQueryable<Section, object>>? include = null, int index = 0, int size = 10, bool withDeleted = false, bool enableTracking = true, CancellationToken cancellationToken = default)
    {
       IPaginate<Section>? sectionList=await _sectionRepository.GetListAsync(predicate,orderBy,include,index,size,withDeleted,enableTracking,cancellationToken);
        return sectionList;
    }

    public async Task<Section> UpdateAsync(Section Section)
    {
        Section updateSection = await _sectionRepository.UpdateAsync(Section);
        return updateSection;
    }
}
