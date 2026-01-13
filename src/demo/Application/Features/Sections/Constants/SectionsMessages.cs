using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Sections.Constants;
public class SectionsMessages
{
    public const string SectionName = "Sections";

    public const string SectionNotExists = "SectionNotExists";

    public const string SectionNameAlreadyExists = "SectionNameAlreadyExists";

    public const string CourseNotExists = "CourseNotExists"; // Kurs Var mı?

    public const string SectionOrderShouldBeUniqueInCourse = "SectionOrderAlreadyExists"; //Aynı Course altında aynı Order olamaz

    public const string SectionTitleShouldBeUniqueInCourse = "SectionTitleShouldBeUniqueInCourse";  //Aynı Course altında aynı Title olamaz
}
