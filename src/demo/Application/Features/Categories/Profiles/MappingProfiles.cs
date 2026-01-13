using Application.Features.Categories.Commands.Create;
using Application.Features.Categories.Commands.Delete;
using Application.Features.Categories.Commands.Update;
using Application.Features.Categories.Queries.GetById;
using Application.Features.Categories.Queries.GetList;
using AutoMapper;
using Domain.Entities;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Categories.Profiles;
public class MappingProfiles:Profile
{
    public MappingProfiles()
    {
        CreateMap<CreatedCategoryResponse, Category>().ReverseMap();
        CreateMap<CreateCategoryCommand, Category>().ReverseMap();

        CreateMap<Category, DeletedCategoryResponse>().ReverseMap();
        CreateMap<DeleteCategoryCommand, Category>().ReverseMap();

        CreateMap<UpdatedCategoryResponse, Category>().ReverseMap();
        CreateMap<UpdateCategoryCommand, Category>().ReverseMap();

        CreateMap<GetListCategoryListItemDto, Category>().ReverseMap();
        CreateMap<IPaginate<Category>, GetListResponse<GetListCategoryListItemDto>>().ReverseMap();

        CreateMap<GetByIdCategoryResponse,Category>().ReverseMap();


    }
}
