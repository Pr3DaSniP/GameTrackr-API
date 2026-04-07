using FluentValidation;
using GameTrackr.API.DTOs;

namespace GameTrackr.API.Validators;

public class AddGameRequestValidator : AbstractValidator<AddGameRequest>
{
    public AddGameRequestValidator()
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
    }
}

public class UpdateGameRequestValidator : AbstractValidator<UpdateGameRequest>
{
    public UpdateGameRequestValidator()
    {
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
    }
}