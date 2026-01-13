using NArchitecture.Core.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Categories.Commands.Delete;
public class DeletedCategoryResponse:IResponse
{
    public Guid Id { get; set; }
}
