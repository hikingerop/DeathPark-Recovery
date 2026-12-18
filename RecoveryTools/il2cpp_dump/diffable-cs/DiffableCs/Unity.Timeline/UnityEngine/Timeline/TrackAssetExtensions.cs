namespace UnityEngine.Timeline;

[Extension]
[Token(Token = "0x200004E")]
public static class TrackAssetExtensions
{

	[Address(RVA = "0x19B1018", Offset = "0x19B1018", Length = "0x3C")]
	[Extension]
	[Token(Token = "0x60002BA")]
	internal static void ComputeBlendsFromOverlaps(TrackAsset asset, bool force = false) { }

	[Address(RVA = "0x19BF87C", Offset = "0x19BF87C", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x60002B8")]
	public static GroupTrack GetGroup(TrackAsset asset) { }

	[Address(RVA = "0x19BF940", Offset = "0x19BF940", Length = "0x320")]
	[Extension]
	[Token(Token = "0x60002B9")]
	public static void SetGroup(TrackAsset asset, GroupTrack group) { }

}

