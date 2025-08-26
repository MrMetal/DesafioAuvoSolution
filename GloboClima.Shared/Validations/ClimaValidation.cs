using FluentValidation;
using GloboClima.Shared.Requests;

namespace GloboClima.Shared.Validations;

public class FavoritoValidation : AbstractValidator<FavoritoRequest>
{
    public FavoritoValidation()
    {
        RuleFor(x => x.Cidade)
            .NotNull()
            .WithMessage("Campo obrigatório");

        RuleFor(x => x.Pais)
            .NotNull()
            .WithMessage("Campo obrigatório");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result =
            await ValidateAsync(
                ValidationContext<FavoritoRequest>.CreateWithOptions((FavoritoRequest)model, x => x.IncludeProperties(propertyName)));

        return result.IsValid ? Array.Empty<string>() : result.Errors.Select(e => e.ErrorMessage);
    };
}