namespace UnityEngine.Timeline;

[Token(Token = "0x2000005")]
internal class ActivationPlayableAsset : PlayableAsset, ITimelineClipAsset
{

	[Token(Token = "0x17000002")]
	public override ClipCaps clipCaps
	{
		[Address(RVA = "0x19A4BDC", Offset = "0x19A4BDC", Length = "0x8")]
		[Token(Token = "0x6000009")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19A4C50", Offset = "0x19A4C50", Length = "0x8")]
	[Token(Token = "0x600000B")]
	public ActivationPlayableAsset() { }

	[Address(RVA = "0x19A4BE4", Offset = "0x19A4BE4", Length = "0x6C")]
	[Token(Token = "0x600000A")]
	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject go) { }

	[Address(RVA = "0x19A4BDC", Offset = "0x19A4BDC", Length = "0x8")]
	[Token(Token = "0x6000009")]
	public override ClipCaps get_clipCaps() { }

}

