namespace UnityEngine.Timeline;

[Token(Token = "0x2000061")]
public class PlayableTrack : TrackAsset
{

	[Address(RVA = "0x19C35D8", Offset = "0x19C35D8", Length = "0x58")]
	[Token(Token = "0x6000323")]
	public PlayableTrack() { }

	[Address(RVA = "0x19C3544", Offset = "0x19C3544", Length = "0x94")]
	[Token(Token = "0x6000322")]
	protected virtual void OnCreateClip(TimelineClip clip) { }

}

