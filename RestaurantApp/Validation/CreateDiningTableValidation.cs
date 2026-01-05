using FluentValidation;
using RestaurantApp.Dtos;

namespace RestaurantApp.Validation;

public class CreateDiningTableValidator : AbstractValidator<CreateDiningTableRequest>
{
    public CreateDiningTableValidator()
    {
        RuleFor(x => x.Capacity)
            .GreaterThanOrEqualTo(1);
    }
}
