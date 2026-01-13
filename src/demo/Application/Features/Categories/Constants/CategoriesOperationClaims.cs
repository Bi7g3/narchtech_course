using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Categories.Constants;
public static class CategoriesOperationClaims
{
    private const string Section = "Categories";

    public const string Admin = $"{Section}.Admin";
    public const string Read = $"{Section}.Read";
    public const string Write = $"{Section}.Write";
    public const string Create = $"{Section}.Create";
    public const string Update = $"{Section}.Update";
    public const string Delete = $"{Section}.Delete";

}
