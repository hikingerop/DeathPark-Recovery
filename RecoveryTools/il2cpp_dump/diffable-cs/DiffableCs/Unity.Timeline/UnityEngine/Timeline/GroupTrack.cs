namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[SupportsChildTracks((Type) null, 2147483647)]
[Token(Token = "0x200004F")]
[TrackClipType(typeof(TrackAsset))]
public class GroupTrack : TrackAsset
{

	[Token(Token = "0x170000C7")]
	public virtual IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x19BFC68", Offset = "0x19BFC68", Length = "0x58")]
		[Token(Token = "0x60002BC")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x19BFCC0", Offset = "0x19BFCC0", Length = "0x54")]
	[Token(Token = "0x60002BD")]
	public GroupTrack() { }

	[Address(RVA = "0x19BFC60", Offset = "0x19BFC60", Length = "0x8")]
	[Token(Token = "0x60002BB")]
	internal virtual bool CanCompileClips() { }

	[Address(RVA = "0x19BFC68", Offset = "0x19BFC68", Length = "0x58")]
	[Token(Token = "0x60002BC")]
	public virtual IEnumerable<PlayableBinding> get_outputs() { }

}

