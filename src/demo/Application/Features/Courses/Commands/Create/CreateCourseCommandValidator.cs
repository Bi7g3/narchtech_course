using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Courses.Commands.Create;
public class CreateCourseCommandValidator : AbstractValidator<CreateCourseCommand>
{
    public CreateCourseCommandValidator()
    {
        RuleFor(c => c.Title).NotEmpty().WithMessage("Kur Başlığı boş olamaz")
            .MaximumLength(100).WithMessage("Başlık en fazla 100 karakter olmalıdır")
            .MinimumLength(2).WithMessage("Başlık en az 2 karakter olmalıdır. ");


        RuleFor(c => c.Description).MaximumLength(200).WithMessage("Description en fazla 200 karakter olmalıdır");

        RuleFor(c => c.Price).NotEmpty();


    }
}
