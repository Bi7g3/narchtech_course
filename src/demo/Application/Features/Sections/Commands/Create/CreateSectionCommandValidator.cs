using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Features.Sections.Commands.Create;
public class CreateSectionCommandValidator:AbstractValidator<CreateSectionCommand>
{
    public CreateSectionCommandValidator()
    {
        RuleFor(s => s.Title)
            .NotEmpty().WithMessage("Bölüm başlığı boş olamaz.")
            .MinimumLength(2).WithMessage("Bölüm başlığı en az 2 karakter olmalıdır.")
            .MaximumLength(200).WithMessage("Bölüm başlığı en fazla 200 karakter olmalıdır.");

        RuleFor(s => s.Description)
           .MaximumLength(2000)
           .WithMessage("Açıklama en fazla 2000 karakter olabilir.");


        RuleFor(s => s.Order)
           .GreaterThan(0)
        .WithMessage("Bölüm sırası 0'dan büyük olmalıdır.");


        RuleFor(s => s.CourseId)
            .NotEmpty()
            .WithMessage("CourseId boş olamaz.");

    }

 
}
