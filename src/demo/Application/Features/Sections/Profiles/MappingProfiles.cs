using Application.Features.Categories.Queries.GetList;
using Application.Features.Sections.Commands.Create;
using Application.Features.Sections.Commands.Delete;
using Application.Features.Sections.Commands.Update;
using Application.Features.Sections.Queries.GetById;
using Application.Features.Sections.Queries.GetList;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Sections.Profiles;
public class MappingProfiles:Profile
{
    public MappingProfiles()
    {
        CreateMap<Section,CreatedSectionResponse>().ReverseMap();
        CreateMap<Section, CreateSectionCommand>().ReverseMap();

        CreateMap<UpdatedSectionResponse, Section>().ReverseMap();
        CreateMap<UpdateSectionCommand, Section>().ReverseMap();

        CreateMap<DeleteSectionCommand,Section>().ReverseMap();
        CreateMap<DeletedSectionResponse,Section>().ReverseMap();   


        CreateMap<GetByIdSectionResponse,Section>().ReverseMap();            

        CreateMap<GetByIdSectionQuery,Section>().ReverseMap();


        CreateMap<Section,GetListSectionListItemDto>()
            .ForMember(dest => dest.CourseName,opt => opt.MapFrom(src => src.Course.Title))
            .ForMember(dest=>dest.CategoryName,opt=>opt.MapFrom(src=>src.Course.Category.Name))

            .ReverseMap();

        CreateMap<GetListResponse<GetListSectionListItemDto>, IPaginate<Section>>()          
            .ReverseMap();




    }
}
