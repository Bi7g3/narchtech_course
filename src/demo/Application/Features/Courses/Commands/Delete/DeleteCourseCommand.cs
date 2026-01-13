using Application.Features.Courses.Constants;
using Application.Services.CourseService;
using AutoMapper;
using Domain.Entities;
using MediatR;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Features.Courses.Constants.CoursesOperationClaims;

namespace Application.Features.Courses.Commands.Delete;
public class DeleteCourseCommand : IRequest<DeletedCourseResponse>, ISecuredRequest, ICacheRemoverRequest, ILoggableRequest, ITransactionalRequest
{
    public Guid Id { get; set; }

    public string[] Roles => new[] { Admin, Write, CoursesOperationClaims.Delete };

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetCourses"];

    public class DeleteCourseCommandHandler:IRequestHandler<DeleteCourseCommand,DeletedCourseResponse>
    {
        private readonly ICourseService _courseService;
        private readonly IMapper _mapper;

        public DeleteCourseCommandHandler(ICourseService courseService, IMapper mapper)
        {
            _courseService = courseService;
            _mapper = mapper;
        }

        public async Task<DeletedCourseResponse> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
        {
            Course? course=await _courseService.GetAsync(predicate:k=>k.Id==request.Id,cancellationToken:cancellationToken);

            await _courseService.DeleteAsync(course!);

        DeletedCourseResponse response=_mapper.Map<DeletedCourseResponse>(course);
            return response;
        }
    }
}
