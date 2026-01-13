using Application.Features.Sections.Constants;
using Application.Features.Sections.Rules;
using Application.Services.Repositories;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Pipelines.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Application.Features.Sections.Constants.SectionsOperationClaims;

namespace Application.Features.Sections.Queries.GetById;
public class GetByIdSectionQuery:IRequest<GetByIdSectionResponse>,ISecuredRequest
{
    public Guid Id { get; set; }

    public string[] Roles => new[] { Admin, Read, SectionsOperationClaims.Read };

    public class GetByIdSectionQueryHandler : IRequestHandler<GetByIdSectionQuery, GetByIdSectionResponse>
    {
        private readonly ISectionRepository _sectionRepository;
        private readonly IMapper _mapper;
        private readonly SectionBusinessRules _sectionBusinessRules;

        public GetByIdSectionQueryHandler(ISectionRepository sectionRepository, IMapper mapper, SectionBusinessRules sectionBusinessRules)
        {
            _sectionRepository = sectionRepository;
            _mapper = mapper;
            _sectionBusinessRules = sectionBusinessRules;
        }

        public async Task<GetByIdSectionResponse> Handle(GetByIdSectionQuery request, CancellationToken cancellationToken)
        {
            Section? section = await _sectionRepository.GetAsync(
                predicate: x => x.Id == request.Id,
                include: x => x.Include(y => y.Course).ThenInclude(z => z.Category), cancellationToken: cancellationToken);

            await _sectionBusinessRules.SectionShouldExistWhenSelected(section);

            GetByIdSectionResponse response = _mapper.Map<GetByIdSectionResponse>(section);
            return response;

        }
    }
}
