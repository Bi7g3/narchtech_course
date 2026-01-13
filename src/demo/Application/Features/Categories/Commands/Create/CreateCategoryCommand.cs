using Application.Features.Categories.Constants;
using MediatR;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using static Application.Features.Categories.Constants.CategoriesOperationClaims;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Application.Services.Repositories;
using Application.Features.Categories.Rules;
using Domain.Entities;

namespace Application.Features.Categories.Commands.Create;
public class CreateCategoryCommand : IRequest<CreatedCategoryResponse>,ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{


    public string Name { get; set; } = default!;
    public string? Description { get; set; }

    public string[] Roles => new[] { Admin, Write, CategoriesOperationClaims.Create };


    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCategories"];


    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CreatedCategoryResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICategoryRepository _categoryRepository;
        private readonly CategoryBusinessRules _categoryBusinessRules;

        public CreateCategoryCommandHandler(IMapper mapper, ICategoryRepository categoryRepository, CategoryBusinessRules categoryBusinessRules)
        {
            _mapper = mapper;
            _categoryRepository = categoryRepository;
            _categoryBusinessRules = categoryBusinessRules;
        }

        public async Task<CreatedCategoryResponse> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
            await _categoryBusinessRules.CategoryNameShouldNotExistWhenCreating(request.Name);

            Category category = _mapper.Map<Category>(request);
            category.Id = Guid.NewGuid();

            await _categoryRepository.AddAsync(category);

            CreatedCategoryResponse response = _mapper.Map<CreatedCategoryResponse>(category);
            return response;

        }
    }
}
