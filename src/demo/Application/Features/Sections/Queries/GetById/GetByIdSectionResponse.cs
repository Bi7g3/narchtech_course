using NArchitecture.Core.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Sections.Queries.GetById;
public class GetByIdSectionResponse:IResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public int Order { get; set; }
    public string?  CourseName { get; set; }
    public Guid CourseId { get; set; }
}
