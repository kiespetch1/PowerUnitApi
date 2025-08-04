using FluentValidation;
using TestApi.Data;
using TestApi.Extensions;
using TestApi.Models;

namespace TestApi.Validators;

/// <summary>
///     Валидатор входных параметров для обновления энергоблока
/// </summary>
public class UpdatePowerUnitParametersValidator : ValidatorBase<UpdatePowerUnitParameters>
{
    /// <inheritdoc />
    public UpdatePowerUnitParametersValidator(DatabaseContext context) : base(context)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Название энергоблока обязательно");

        RuleFor(x => x.SensorsCount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Количество датчиков не может быть отрицательным");

        RuleFor(x => x.NextMaintenanceDate)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Дата планового обслуживания должна быть в будущем");
    }
}