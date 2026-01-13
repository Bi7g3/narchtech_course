using Application.Features.Courses.Constants;
using Application.Features.Sections.Constants;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Sections.Rules;
public class SectionBusinessRules: BaseBusinessRules
{
    private readonly ISectionRepository _sectionRepository;
    private readonly ILocalizationService _localizationService;
    private readonly ICourseRepository _courseRepository;

    public SectionBusinessRules(ISectionRepository sectionRepository, ILocalizationService localizationService, ICourseRepository courseRepository)
    {
        _sectionRepository = sectionRepository;
        _localizationService = localizationService;
        _courseRepository = courseRepository;
    }

    private async Task ThrowBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, SectionsMessages.SectionName);
        throw new BusinessException(message);
    }
    //Section var mı?
    public async Task SectionShouldExistWhenSelected(Section? section)
    {
        if (section is null)
        {
            await ThrowBusinessException(SectionsMessages.SectionNotExists);
        }
    }

    public async Task SectionIdShouldExistWhenSelected(Guid id)
    {
        Section? section = await _sectionRepository.GetAsync(predicate: x => x.Id == id && !x.DeletedDate.HasValue, enableTracking: false);
        await SectionShouldExistWhenSelected(section);
            
    }

    public async Task CourseShouldExist(Guid courseId)
    {
        Course? course = await _courseRepository.GetAsync(predicate: c => c.Id == courseId, enableTracking: false);
        if(course is null)
        {
            await ThrowBusinessException(SectionsMessages.CourseNotExists);
        }
    }
    //Aynı Course altında aynı Order olamaz
    public async Task SectionOrderShouldBeUniqueInCourse(Guid courseId,int order)
    {
        Section? section = await _sectionRepository.GetAsync(predicate: x => x.CourseId == courseId && x.Order == order);
        if(section is not null)
        {
            await ThrowBusinessException(SectionsMessages.SectionOrderShouldBeUniqueInCourse);
        }
    }

    //Aynı Course altında aynı Title olamaz

    public async Task SectionTitleShouldBeUniqueInCourse(Guid courseId,string title)
    {
        Section? section=await _sectionRepository.GetAsync(predicate:x=>x.CourseId==courseId && x.Title==title);
        if(section is not null)
        {
            await ThrowBusinessException(SectionsMessages.SectionTitleShouldBeUniqueInCourse);
        }

    }

}
