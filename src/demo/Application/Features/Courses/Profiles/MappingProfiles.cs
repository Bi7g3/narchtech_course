using Application.Features.Courses.Commands.Create;
using Application.Features.Courses.Commands.Delete;
using Application.Features.Courses.Commands.Update;
using Application.Features.Courses.Queries.GetById;
using Application.Features.Courses.Queries.GetList;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Courses.Profiles;
public class MappingProfiles:Profile
{
    public MappingProfiles()
    {
        CreateMap<CreatedCourseResponse,Course>().ReverseMap();
        CreateMap<CreateCourseCommand,Course>().ReverseMap();

        CreateMap<DeletedCourseResponse, Course>().ReverseMap();
        CreateMap<DeleteCourseCommand, Course>().ReverseMap();

        CreateMap<UpdatedCourseResponse, Course>().ReverseMap();
        CreateMap<UpdateCourseCommand, Course>().ReverseMap();

        CreateMap<GetByIdCourseResponse,Course>().ReverseMap();
        CreateMap<Course,GetListCourseListItemDto>()
            .ForMember(dest=>dest.CategoryName,opt=>opt.MapFrom(src=>src.Category.Name))
            .ReverseMap();

        CreateMap<Paginate<Course>, GetListResponse<GetListCourseListItemDto>>().ReverseMap();
    }
}
