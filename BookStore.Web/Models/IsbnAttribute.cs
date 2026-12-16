using System.ComponentModel.DataAnnotations;

namespace BookStore.Web.Models;

public class IsbnAttribute : ValidationAttribute
{
    public bool RequireChecksum { get; set; }

    public IsbnAttribute() => ErrorMessage = "Niepoprawny numer ISBN (wymagane 10 lub 13 cyfr)";

    public override bool IsValid(object? value)
    {
        if (value is null)
            return true;

        if (value is not string s || string.IsNullOrWhiteSpace(s))
            return true;

        var cleaned = s.Replace("-", "").Replace(" ", "");

        if (cleaned.Length != 10 && cleaned.Length != 13)
            return false;

        if (!cleaned.All(char.IsDigit))
            return false;

        if (RequireChecksum && cleaned.Length == 13)
        {
            var sum = 0;
            for (var i = 0; i < 13; i++)
            {
                var digit = cleaned[i] - '0';
                sum += i % 2 == 0 ? digit : digit * 3;
            }

            return sum % 10 == 0;
        }

        return true;
    }
}
