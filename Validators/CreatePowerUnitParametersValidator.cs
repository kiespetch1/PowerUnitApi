using FluentValidation;
using TestApi.Data;
using TestApi.Entities;
using TestApi.Extensions;
using TestApi.Models;

namespace TestApi.Validators;

/// <summary>
///     Валидатор входных параметров для создания энергоблока
/// </summary>
public class CreatePowerUnitParametersValidator : ValidatorBase<CreatePowerUnitParameters>
{
    /// <inheritdoc />
    public CreatePowerUnitParametersValidator(DatabaseContext context) : base(context)
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Название энергоблока обязательно");

        RuleFor(x => x.StationId)
            .Must(IsExist<Station, Guid>)
            .WithMessage("Станция не найдена");

        RuleFor(x => x.SensorsCount)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Количество датчиков не может быть отрицательным");

        RuleFor(x => x.NextMaintenanceDate)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Дата планового обслуживания должна быть в будущем");
    }
}