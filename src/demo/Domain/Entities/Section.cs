using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Section:Entity<Guid>
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public int Order { get; set; }
    public Guid CourseId { get; set; }

    public virtual Course Course { get; set; } = default!;
    public virtual ICollection<Lesson> Lessons { get; set; } = [];

}
