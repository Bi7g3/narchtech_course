using Application.Features.Categories.Constants;
using Application.Features.Courses.Constants;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Courses.Rules;
public class CourseBusinessRules:BaseBusinessRules
{
    private readonly ICourseRepository _courseRepository;
    private readonly ILocalizationService _localizationService;

    public CourseBusinessRules(ICourseRepository courseRepository, ILocalizationService localizationService)
    {
        _courseRepository = courseRepository;
        _localizationService = localizationService;
    }

    private async Task ThrowBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CoursesMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CourseShouldExistWhenSelected(Course course)
    {
        if(course is null)
            await ThrowBusinessException(CoursesMessages.CourseNotExists);
    }

    public async Task CourseIdShouldExistWhenSelected(Guid id)
    {
        Course? course = await _courseRepository.GetAsync(predicate: c => c.Id == id, enableTracking: false);
        await CourseShouldExistWhenSelected(course!);
    }
    public async Task CourseNameShouldNotExistWhenUpdating(string title)
    {
        Course? course = await _courseRepository.GetAsync(predicate: c => c.Title == title);
        if (course is not null)
            await ThrowBusinessException(CoursesMessages.CourseNameAlreadyExists);
    }
}
