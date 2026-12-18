namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[HideInMenu]
[Token(Token = "0x2000046")]
[TrackBindingType(typeof(GameObject))]
public class MarkerTrack : TrackAsset
{

	[Token(Token = "0x170000BF")]
	public virtual IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x19BE5B0", Offset = "0x19BE5B0", Length = "0x174")]
		[Token(Token = "0x6000291")]
		 get { } //Length: 372
	}

	[Address(RVA = "0x19BE724", Offset = "0x19BE724", Length = "0x54")]
	[Token(Token = "0x6000292")]
	public MarkerTrack() { }

	[Address(RVA = "0x19BE5B0", Offset = "0x19BE5B0", Length = "0x174")]
	[Token(Token = "0x6000291")]
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

}

