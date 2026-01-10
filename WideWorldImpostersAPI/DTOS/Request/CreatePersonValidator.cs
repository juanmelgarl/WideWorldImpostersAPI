using FluentValidation;
namespace WideWorldImpostersAPI.DTOS.Request

{
    public class CreatePersonValidator :  AbstractValidator<CreatePersonRerquestDto>
    {
        public CreatePersonValidator()
        {
               RuleFor(x => x.LastEditedBy)
                .NotEmpty().GreaterThanOrEqualTo(1);
            RuleFor(x => x.FullName)
                .NotNull().MaximumLength(30);
            RuleFor(x => x.EmailAddress)
            .NotNull().NotEmpty();
            RuleFor(x => x.Photo)
                .NotNull().WithMessage("Debes añadir una Imagen(si o si)");
            


        }
    }
}
