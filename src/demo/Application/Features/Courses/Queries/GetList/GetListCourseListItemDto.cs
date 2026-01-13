using NArchitecture.Core.Application.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Courses.Queries.GetList;
public class GetListCourseListItemDto:IResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsPublished { get; set; } = false;
    public string CategoryName { get; set; } = default!;
    public Guid CategoryId { get; set; }
    public Guid UserId { get; set; }
    public DateTime UpdatedDate { get; set; }
}
