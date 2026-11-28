namespace Mestnyy;

public record ParsedQuery(
    string? City,
    int Days,
    List<string> Interests
);
