using KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates;
using KinemoPlatform.API.Subscriptions.Interfaces.REST.Resources;

namespace KinemoPlatform.API.Subscriptions.Interfaces.REST.Transform;

public static class CinemaResourceFromEntityAssembler
{
    public static CinemaResource ToResourceFromEntity(Cinema cinema)
    {
        return new CinemaResource(cinema.Id, cinema.Name);
    }
}