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

namespace Application.Features.Sections.Commands.Delete;
public class DeleteSectionCommand:IRequest<DeletedSectionResponse>, ISecuredRequest, ICacheRemoverRequest, ITransactionalRequest, ILoggableRequest
{
    public Guid Id { get; set; }


    public string[] Roles => new[] { Admin, Write, SectionsOperationClaims.Delete };

    public bool BypassCache { get; }
    public string? CacheKey { get; }
    public string[]? CacheGroupKey => ["GetSections"];

    public class DeleteSectionCommandHandler : IRequestHandler<DeleteSectionCommand, DeletedSectionResponse>
    {
        private readonly ISectionRepository _sectionRepository;
        private readonly IMapper _mapper;
        private readonly SectionBusinessRules _sectionBusinessRules;

        public DeleteSectionCommandHandler(ISectionRepository sectionRepository, IMapper mapper, SectionBusinessRules sectionBusinessRules)
        {
            _sectionRepository = sectionRepository;
            _mapper = mapper;
            _sectionBusinessRules = sectionBusinessRules;
        }

        public async Task<DeletedSectionResponse> Handle(DeleteSectionCommand request, CancellationToken cancellationToken)
        {
            Section? section=await _sectionRepository.GetAsync(predicate:s=>s.Id==request.Id,cancellationToken:cancellationToken);

            await _sectionBusinessRules.SectionShouldExistWhenSelected(section);

           await _sectionRepository.DeleteAsync(section!);

            DeletedSectionResponse response=_mapper.Map<DeletedSectionResponse>(section);
            return response;
        }
    }
}
