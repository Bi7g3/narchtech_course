using Application.Features.Categories.Constants;
using Application.Services.Repositories;
using Domain.Entities;
using NArchitecture.Core.Application.Rules;
using NArchitecture.Core.CrossCuttingConcerns.Exception.Types;
using NArchitecture.Core.Localization.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Categories.Rules;
public class CategoryBusinessRules:BaseBusinessRules
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILocalizationService _localizationService;

    public CategoryBusinessRules(ICategoryRepository categoryRepository, ILocalizationService localizationService)
    {
        _categoryRepository = categoryRepository;
        _localizationService = localizationService;
    }

    private async Task ThrowBusinessException(string messageKey)
    {
        string message = await _localizationService.GetLocalizedAsync(messageKey, CategoriesMessages.SectionName);
        throw new BusinessException(message);
    }

    public async Task CategoryShouldExistWhenSelected(Category? category)
    {
        if (category is null)
            await ThrowBusinessException(CategoriesMessages.CategoryNotExists);
    }

    public async Task CategoryIdShouldExistWhenSelected(Guid id)
    {
        Category? category = await _categoryRepository.GetAsync(predicate: c => c.Id == id, enableTracking: false);
        await CategoryShouldExistWhenSelected(category);
    }

    public async Task CategoryNameShouldNotExistWhenCreating(string name)
    {
        Category? category = await _categoryRepository.GetAsync(predicate: c => c.Name == name, enableTracking: false);
        if (category is not null)
            await ThrowBusinessException(CategoriesMessages.CategoryNameAlreadyExists);
    }

    public async Task CategoryNameShouldNotExistWhenUpdating(Guid id, string name)
    {
        Category? category = await _categoryRepository.GetAsync(predicate: c => c.Name == name && c.Id != id, enableTracking: false);
        if (category is not null)
            await ThrowBusinessException(CategoriesMessages.CategoryNameAlreadyExists);
    }

}
