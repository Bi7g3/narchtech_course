using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Category:Entity<Guid>
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = [];

}
