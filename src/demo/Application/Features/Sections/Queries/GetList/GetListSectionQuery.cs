using Application.Features.Sections.Constants;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Requests;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;
using static Application.Features.Sections.Constants.SectionsOperationClaims;
namespace Application.Features.Sections.Queries.GetList;
public class GetListSectionQuery:IRequest<GetListResponse<GetListSectionListItemDto>>,ISecuredRequest,ICachableRequest
{
    public PageRequest PageRequest { get; set; }

    public string[] Roles => new[] { Admin, Read, SectionsOperationClaims.Read };

    public bool BypassCache { get; }
    public string? CacheKey => $"GetListSections({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetSections";
    public TimeSpan? SlidingExpiration { get; }

    public class GetListSectionQueryHandler:IRequestHandler<GetListSectionQuery, GetListResponse<GetListSectionListItemDto>>
    {
        private readonly ISectionRepository _sectionRepository;
        private readonly IMapper _mapper;

        public GetListSectionQueryHandler(ISectionRepository sectionRepository, IMapper mapper)
        {
            _sectionRepository = sectionRepository;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListSectionListItemDto>> Handle(GetListSectionQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Section> sections = await _sectionRepository.GetListAsync(
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                include: m => m.Include(c => c.Course).ThenInclude(c=>c.Category),                
                orderBy: x => x.OrderBy(s => s.Course.Title).ThenBy(s=>s.Order),
                enableTracking: false,
                cancellationToken: cancellationToken
                );

           GetListResponse<GetListSectionListItemDto> response = _mapper.Map<GetListResponse<GetListSectionListItemDto>>(sections);
            return response;
        }
    }
}
