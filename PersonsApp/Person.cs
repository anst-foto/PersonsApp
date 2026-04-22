using System;

namespace PersonsApp;

public record Person
{
    public int Id { get; init; }
    
    public required string LastName { get; init; }
    public required string FirstName { get; init; }
    public string? Patronymic { get; init; }
    public string FullName => Patronymic is null
        ? $"{LastName} {FirstName}"
        : $"{LastName} {FirstName} {Patronymic}";
    
    public required DateOnly BirthDate { get; init; }

    public int Age
    {
        get
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var age = today.Year - BirthDate.Year;
            if (BirthDate > today.AddYears(-age)) age--;

            return age;
        }
    }

    public override string ToString() => 
        $"#{Id}: \t {FullName}, \t {Age} ({BirthDate:d}).";
}