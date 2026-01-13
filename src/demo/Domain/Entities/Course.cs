using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Course:Entity<Guid>
{
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsPublished { get; set; } = false;
    public Guid CategoryId { get; set; }
    public Guid UserId { get; set; }

    public virtual Category Category { get; set; } = default!;
    public virtual User User { get; set; } = default!;
    public virtual ICollection<Section> Sections { get; set; } = [];
    public virtual ICollection<Enrollment> Enrollments { get; set; } = [];

}
