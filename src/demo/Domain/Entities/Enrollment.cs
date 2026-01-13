using NArchitecture.Core.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities;
public class Enrollment:Entity<Guid>
{
    public Guid UserId { get; set; }
    public Guid CourseId { get; set; }
    public DateTime EnrolledAt { get; set; }
    public int ProgressPercentage { get; set; }
    public bool IsCompleted { get; set; }

    public virtual User User { get; set; } = default!;
    public virtual Course Course { get; set; } = default!;

}
