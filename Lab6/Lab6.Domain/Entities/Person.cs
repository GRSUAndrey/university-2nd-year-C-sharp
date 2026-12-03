using Lab6.Domain.Rules;

namespace Lab6.Domain.Entities;

public abstract class Person : BusinessObject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; } = new(1990, 1, 1);
    public string PhoneNumber { get; set; } = string.Empty;

    protected override IEnumerable<BusinessRule> GetBusinessRules()
    {
        yield return new BusinessRule(nameof(FullName), "ФИО обязательно.", () => string.IsNullOrWhiteSpace(FullName));
        yield return new BusinessRule(nameof(DateOfBirth), "Дата рождения не может быть в будущем.", () => DateOfBirth.Date > DateTime.Today);
        yield return new BusinessRule(nameof(DateOfBirth), "Дата рождения должна быть заполнена.", () => DateOfBirth == default);
    }
}
