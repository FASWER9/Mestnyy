namespace Mestnyy.Models;

public record ParsedQuery(
    string? City,
    int Days,
    List<string> Interests,
    bool DaysLimited = false
);
