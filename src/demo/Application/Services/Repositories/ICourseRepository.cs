using Domain.Entities;
using NArchitecture.Core.Persistence.Repositories;
using Nest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.Repositories;
public interface ICourseRepository:IAsyncRepository<Course,Guid>,IRepository<Course,Guid>
{
}
