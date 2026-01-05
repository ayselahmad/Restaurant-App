using FluentValidation;
using RestaurantApp.Dtos;

namespace RestaurantApp.Validation;

public class CreateReservationValidator : AbstractValidator<CreateReservationRequest>
{
    public CreateReservationValidator()
    {
        RuleFor(x => x.CustomerName)
            .NotEmpty()
            .WithMessage("Customer name is required.");

        RuleFor(x => x.GuestCount)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Guest count must be at least 1.");

        RuleFor(x => x.ReservationDate)
            .GreaterThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Reservation date must be greater than or equal to the current date.");
    }
}
