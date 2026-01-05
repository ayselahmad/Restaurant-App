using FluentValidation;
using RestaurantApp.Dtos;

namespace RestaurantApp.Validation;

public class CreateRestaurantValidator : AbstractValidator<CreateRestaurantRequest>
{
    public CreateRestaurantValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty();
    }
}
