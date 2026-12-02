using FluentValidation;
using HawalekNow.Application.Modules.Search.Validation;

namespace HawalekNow.Application.Modules.Search.Features.Synonyms.SaveSynonym;

public sealed class SaveSynonymValidator : AbstractValidator<SaveSynonymCommand>
{
    public SaveSynonymValidator()
    {
        RuleFor(value => value.Id).Must(value => value != Guid.Empty);
        RuleFor(value => value.Value).Must(SynonymInput.Valid);
        RuleFor(value => value.Value.RowVersion).Must(SynonymInput.Version).When(value => value.Id is not null
            && value.Value is not null);
    }
}
