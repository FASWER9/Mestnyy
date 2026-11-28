namespace Mestnyy;

public record Place(
    string Name,
    string Category,
    string Description,
    string Address,
    double Lat,
    double Lon
);
