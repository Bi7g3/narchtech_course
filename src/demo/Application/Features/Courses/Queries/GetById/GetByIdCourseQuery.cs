using Application.Features.Courses.Constants;
using Application.Services.CourseService;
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
using static Application.Features.Courses.Constants.CoursesOperationClaims; 

namespace Application.Features.Courses.Queries.GetById;
public class GetByIdCourseQuery:IRequest<GetByIdCourseResponse>,ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => new[] { Admin, Read, CoursesOperationClaims.Read };
   

    public class GetByIdQueryHandler : IRequestHandler<GetByIdCourseQuery, GetByIdCourseResponse>
    {
        private readonly ICourseService _courseService;
        private readonly IMapper _mapper;

        public GetByIdQueryHandler(ICourseService courseService, IMapper mapper)
        {
            _courseService = courseService;
            _mapper = mapper;
        }

        public async Task<GetByIdCourseResponse> Handle(GetByIdCourseQuery request, CancellationToken cancellationToken)
        {
            Course? course=await _courseService.GetAsync(predicate:k=>k.Id==request.Id,cancellationToken:cancellationToken);

            GetByIdCourseResponse response=_mapper.Map<GetByIdCourseResponse>(course);
            return response;

        }
    }
}
