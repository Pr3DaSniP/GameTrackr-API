using FluentValidation;
using GameTrackr.API.DTOs;

namespace GameTrackr.API.Validators;

public class AddUserGameRequestValidator : AbstractValidator<AddUserGameRequest>
{
    public AddUserGameRequestValidator()
    {
        RuleFor(x => x.IgdbId)
            .GreaterThan(0)
            .WithMessage("IgdbId must be a positive integer.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(255)
            .WithMessage("Title must not exceed 255 characters.");

        RuleFor(x => x.CoverUrl)
            .MaximumLength(500)
            .WithMessage("CoverUrl must not exceed 500 characters.")
            .Must(url => url is null || Uri.TryCreate(url, UriKind.Absolute, out _))
            .WithMessage("CoverUrl must be a valid URL.")
            .When(x => x.CoverUrl is not null);

        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid status value.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 10)
            .WithMessage("Rating must be between 1 and 10.")
            .When(x => x.Rating is not null);

        RuleFor(x => x.PlaytimeMinutes)
            .GreaterThanOrEqualTo(0)
            .WithMessage("PlaytimeMinutes must be zero or positive.");

        RuleFor(x => x.Notes)
            .MaximumLength(2000)
            .WithMessage("Notes must not exceed 2000 characters.")
            .When(x => x.Notes is not null);

        RuleFor(x => x.CompletedAt)
            .GreaterThanOrEqualTo(x => x.StartedAt)
            .WithMessage("CompletedAt must be after StartedAt.")
            .When(x => x.StartedAt is not null && x.CompletedAt is not null);
    }
}

public class UpdateUserGameRequestValidator : AbstractValidator<UpdateUserGameRequest>
{
    public UpdateUserGameRequestValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid status value.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 10)
            .WithMessage("Rating must be between 1 and 10.")
            .When(x => x.Rating is not null);

        RuleFor(x => x.PlaytimeMinutes)
            .GreaterThanOrEqualTo(0)
            .WithMessage("PlaytimeMinutes must be zero or positive.");

        RuleFor(x => x.Notes)
            .MaximumLength(2000)
            .WithMessage("Notes must not exceed 2000 characters.")
            .When(x => x.Notes is not null);

        RuleFor(x => x.CompletedAt)
            .GreaterThanOrEqualTo(x => x.StartedAt)
            .WithMessage("CompletedAt must be after StartedAt.")
            .When(x => x.StartedAt is not null && x.CompletedAt is not null);
    }
}