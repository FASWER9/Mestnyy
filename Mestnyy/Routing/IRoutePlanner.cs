using Mestnyy.Models;

namespace Mestnyy.Routing;

public interface IRoutePlanner
{
    List<List<Place>> BuildRoute(List<Place> places, int days);
}
