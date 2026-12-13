namespace DvdBounce;

using MediaBrowser.Common.Plugins;

using DvdBounce.Configuration;

class Plugin : BasePlugin<PluginConfiguration>
{
    public static Plugin? Instance { get; private set; }

    public Plugin(IApplicationPaths applicationPaths, IXmlSerializer xmlSerializer)
        : base(applicationPaths, xmlSerializer)
    {
        Instance = this;
    }
    
    public override string Name => "Bouncing DVD screensaver";
    
    public override Guid Id => Guid.Parse("cc62dcac-dee6-4f41-a811-5650da1748ed");
}