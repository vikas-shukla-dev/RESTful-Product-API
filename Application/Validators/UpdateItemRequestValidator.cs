using Application.DTOs;
using FluentValidation;

namespace Application.Validators;

public class UpdateItemRequestValidator
    : AbstractValidator<UpdateItemRequest>
{
    public UpdateItemRequestValidator()
    {
        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0.");
    }
}