using FluentValidation;
using RemoteAccess.Domain.Models.Ecxeptions;

namespace RemoteAccess.Application.Features.Devices.Queries;

public sealed class SearchDevicesQueryValidator : AbstractValidator<SearchDevicesQuery>
{
    public SearchDevicesQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0).WithMessage(ValidationErrorMessages.SearchPageInvalid)
            .Must((query, page) => ((long)page - 1) * query.PageSize <= int.MaxValue)
            .WithMessage(ValidationErrorMessages.SearchPageInvalid);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage(ValidationErrorMessages.SearchPageSizeInvalid);
        RuleFor(x => x.Search).NotEmpty().WithMessage(ValidationErrorMessages.DeviceSearchRequired);
    }
}
