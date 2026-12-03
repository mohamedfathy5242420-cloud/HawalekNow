using FluentValidation;
using HawalekNow.Application.Modules.Search.Validation;

namespace HawalekNow.Application.Modules.Search.Features.Synonyms.DeleteSynonym;

public sealed class DeleteSynonymValidator : AbstractValidator<DeleteSynonymCommand>
{
    public DeleteSynonymValidator()
    {
        RuleFor(value => value.Id).NotEmpty();
        RuleFor(value => value.RowVersion).Must(SynonymInput.Version);
    }
}
