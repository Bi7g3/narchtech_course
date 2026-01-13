using Application.Features.Courses.Constants;
using Application.Features.Sections.Constants;
using Application.Features.Sections.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Features.Sections.Constants.SectionsOperationClaims;   

namespace Application.Features.Sections.Commands.Create;
public class CreateSectionCommand : IRequest<CreatedSectionResponse>, ISecuredRequest, ICacheRemoverRequest, ITransactionalRequest, ILoggableRequest
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public int Order { get; set; }
    public Guid CourseId { get; set; }

    public bool BypassCache { get; }

    public string? CacheKey { get; }

    public string[]? CacheGroupKey => ["GetSections"];

    public string[] Roles => new[] { Admin, Write, SectionsOperationClaims.Create };

    public class CreateSectionCommandHandler : IRequestHandler<CreateSectionCommand, CreatedSectionResponse>
    {
        private readonly SectionBusinessRules _sectionBusinessRules;
        private readonly IMapper _mapper;
        private readonly ISectionRepository _sectionRepository;

        public CreateSectionCommandHandler(SectionBusinessRules sectionBusinessRules, IMapper mapper, ISectionRepository sectionRepository)
        {
            _sectionBusinessRules = sectionBusinessRules;
            _mapper = mapper;
            _sectionRepository = sectionRepository;
        }

        public async Task<CreatedSectionResponse> Handle(CreateSectionCommand request, CancellationToken cancellationToken)
        {

            await _sectionBusinessRules.CourseShouldExist(request.CourseId);
            await _sectionBusinessRules.SectionOrderShouldBeUniqueInCourse(request.CourseId, request.Order);
            await _sectionBusinessRules.SectionTitleShouldBeUniqueInCourse(request.CourseId, request.Title);

            Section section = _mapper.Map<Section>(request);
            section.Id = Guid.NewGuid();

            await _sectionRepository.AddAsync(section);

            CreatedSectionResponse response = _mapper.Map<CreatedSectionResponse>(section);
            return response;

        }
    }

}
