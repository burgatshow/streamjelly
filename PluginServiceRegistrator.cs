using Jellyfin.Plugin.StreamJelly.History;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.StreamJelly;

/// <summary>Registers the playback history: the store (shared with the API) and the recorder.</summary>
public class PluginServiceRegistrator : IPluginServiceRegistrator
{
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
    {
        serviceCollection.AddSingleton<HistoryStore>();
        serviceCollection.AddHostedService<PlaybackRecorder>();
    }
}
