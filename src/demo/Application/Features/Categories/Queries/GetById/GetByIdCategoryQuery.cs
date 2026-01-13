using Application.Features.Categories.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Features.Categories.Constants.CategoriesOperationClaims;

namespace Application.Features.Categories.Queries.GetById;
public class GetByIdCategoryQuery:IRequest<GetByIdCategoryResponse>,ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => new[] { Admin, Write };

  
    public class GetByIdCategoryQueryHandler:IRequestHandler<GetByIdCategoryQuery, GetByIdCategoryResponse>
    {

        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly CategoryBusinessRules _categoryBusinessRules;

        public GetByIdCategoryQueryHandler(ICategoryRepository categoryRepository, IMapper mapper, CategoryBusinessRules categoryBusinessRules)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _categoryBusinessRules = categoryBusinessRules;
        }

        public async Task<GetByIdCategoryResponse> Handle(GetByIdCategoryQuery request, CancellationToken cancellationToken)
        {
            Category? catagory=await _categoryRepository.GetAsync(
                predicate:b => b.Id == request.Id,
                cancellationToken:cancellationToken);

            await _categoryBusinessRules.CategoryShouldExistWhenSelected(catagory);

            GetByIdCategoryResponse response = _mapper.Map<GetByIdCategoryResponse>(catagory);
            return response;

        }
    }
}
