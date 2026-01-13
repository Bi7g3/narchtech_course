using Application.Features.Sections.Constants;
using Application.Features.Sections.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using NArchitecture.Core.Application.Pipelines.Caching;
using NArchitecture.Core.Application.Pipelines.Logging;
using NArchitecture.Core.Application.Pipelines.Transaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using static Application.Features.Sections.Constants.SectionsOperationClaims;

namespace Application.Features.Sections.Commands.Update;
public class UpdateSectionCommand : IRequest<UpdatedSectionResponse>, ISecuredRequest, ICacheRemoverRequest, ITransactionalRequest, ILoggableRequest
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public int Order { get; set; }
    public Guid CourseId { get; set; }

    public string[] Roles => new[] { Admin, Write, SectionsOperationClaims.Update };

    public bool BypassCache { get; }

    public string? CacheKey { get; }

    public string[]? CacheGroupKey => ["GetSections"];


    public class UpdateSectionCommandHandler : IRequestHandler<UpdateSectionCommand, UpdatedSectionResponse>
    {
        private readonly ISectionRepository _sectionRepository;
        private readonly SectionBusinessRules _sectionBusinessRules;
        private readonly IMapper _mapper;

        public UpdateSectionCommandHandler(ISectionRepository sectionRepository, SectionBusinessRules sectionBusinessRules, IMapper mapper)
        {
            _sectionRepository = sectionRepository;
            _sectionBusinessRules = sectionBusinessRules;
            _mapper = mapper;
        }

        public async Task<UpdatedSectionResponse> Handle(UpdateSectionCommand request, CancellationToken cancellationToken)
        {
            await _sectionBusinessRules.SectionIdShouldExistWhenSelected(request.Id);

            Section? section = await _sectionRepository.GetAsync(predicate: x => x.Id == request.Id,
                include: x => x.Include(n => n.Course).Include(m => m.Lessons),
                enableTracking: false,
                cancellationToken: cancellationToken);

            section = _mapper.Map(request, section);


            await _sectionRepository.UpdateAsync(section!);
            UpdatedSectionResponse response = _mapper.Map<UpdatedSectionResponse>(section);
            return response;

        }
    }
}
