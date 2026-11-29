using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace KinemoPlatform.API.Shared.Infrastructure.Interfaces.ASP.Configuration;
public sealed class LegacyEndpointConvention : IApplicationModelConvention
{
    public void Apply(ApplicationModel application)
    {
        foreach (var controller in application.Controllers)
        foreach (var action in controller.Actions)
            if (action.Attributes.OfType<ObsoleteAttribute>().Any())
                action.ApiExplorer.IsVisible = false;
    }
}
