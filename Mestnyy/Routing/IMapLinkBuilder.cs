using Mestnyy.Models;

namespace Mestnyy.Routing;

public interface IMapLinkBuilder
{
    string BuildRouteUrl(List<Place> places);
}
