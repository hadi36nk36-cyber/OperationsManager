using OperationsManager.Api.Domain.Exceptions;

namespace OperationsManager.Api.Domain.ValueObjects;

public record NationalCode
{
    public string Value { get; }

    public NationalCode(string value)
    {
        if (!IsValid(value))
            throw new BusinessException("کد ملی وارد شده معتبر نیست.");

        Value = value;
    }

    public static bool IsValid(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (value.Length != 10 || !value.All(c => c >= '0' && c <= '9'))
            return false;

        int[] coefficients = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
        int sum = 0;
        for (int i = 0; i < 9; i++)
        {
            sum += (value[i] - '0') * coefficients[i];
        }

        int remainder = sum % 11;
        int controlDigit = value[9] - '0';

        return (remainder < 2 && controlDigit == remainder) || (remainder >= 2 && controlDigit == 11 - remainder);
    }

    public override string ToString() => Value;
}