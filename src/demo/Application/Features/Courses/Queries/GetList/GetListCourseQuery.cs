using Application.Features.Categories.Queries.GetList;
using Application.Features.Courses.Constants;
using Application.Features.Sections.Constants;
using Application.Services.CourseService;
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
using System.Text;
using System.Threading.Tasks;
using static Application.Features.Courses.Constants.CoursesOperationClaims;

namespace Application.Features.Courses.Queries.GetList;
public class GetListCourseQuery:IRequest<GetListResponse<GetListCourseListItemDto>>,ISecuredRequest,ICachableRequest
{
    public PageRequest PageRequest { get; set; } = default!;

    public string[] Roles => new[] { Admin, Read, CoursesOperationClaims.Read };
    public bool BypassCache { get; }
    public string? CacheKey => $"GetListCourses({PageRequest.PageIndex},{PageRequest.PageSize})";
    public string? CacheGroupKey => "GetListCourses";
    public TimeSpan? SlidingExpiration { get; }
    public class GetListCourseQueryHandler : IRequestHandler<GetListCourseQuery, GetListResponse<GetListCourseListItemDto>>
    {
        private readonly ICourseService _courseService;
        private readonly IMapper _mapper;

        public GetListCourseQueryHandler(ICourseService courseService, IMapper mapper)
        {
            _courseService = courseService;
            _mapper = mapper;
        }

        public async Task<GetListResponse<GetListCourseListItemDto>> Handle(GetListCourseQuery request, CancellationToken cancellationToken)
        {
            IPaginate<Course>? course = await _courseService.GetListAsync(
                include:c=>c.Include(x=>x.Category),
                index: request.PageRequest.PageIndex,
                size: request.PageRequest.PageSize,
                cancellationToken: cancellationToken);

            GetListResponse<GetListCourseListItemDto> response = _mapper.Map<GetListResponse<GetListCourseListItemDto>>(course);
            return response;


        }
    }
}
