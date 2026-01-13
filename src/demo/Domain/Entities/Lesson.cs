using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Lesson:Entity<Guid>
{

    public string Title { get; set; } = default!;
    public string? Content { get; set; }
    public string? VideoUrl { get; set; }
    public int DurationInMinutes { get; set; }
    public int Order { get; set; }
    public Guid SectionId { get; set; }

    public virtual Section Section { get; set; } = default!;

}
