using LabApi.Events.CustomHandlers;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace RestoreFemurBreaker;

public class RestoreFemurBreaker : Plugin<Config>
{
	public override string Name => "Restore Femur Breaker";
	public override string Description => "Random chance of closing only Gate A, only Gate B, both gates, or neither gate after the nuke is activated.";
	public override string Author { get; } = "OPGman";
    public override Version Version => new( 2, 0, 0 );
    public override Version RequiredApiVersion { get; } = new Version( LabApiProperties.CompiledVersion );

	public static RestoreFemurBreaker Instance = null!;
	public EventHandlers Events { get; } = new();

	public override void Enable()
	{
		Instance = this;
		CustomHandlersManager.RegisterEventsHandler( Events );
		AudioClipStorage.LoadClip( Config.SoundPath, "femur_breaker" );
	}

	public override void Disable()
	{
		Instance = null!;
		CustomHandlersManager.UnregisterEventsHandler( Events );
	}
}
