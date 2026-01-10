using FluentValidation;
using WideWorldImpostersAPI.DTOS.Request;

namespace WideWorldImpostersAPI.DTOS
{
    public class UpdateRequestPersonValidator : AbstractValidator<UpdatePersonDto>
    {
        public UpdateRequestPersonValidator()
        {
            RuleFor(x => x.Photo)
                .NotNull().NotEmpty().WithMessage("Debes añadir una Imagen");
            RuleFor(x => x.FullName)
                .NotNull().MaximumLength(30);
        }
    }
}
