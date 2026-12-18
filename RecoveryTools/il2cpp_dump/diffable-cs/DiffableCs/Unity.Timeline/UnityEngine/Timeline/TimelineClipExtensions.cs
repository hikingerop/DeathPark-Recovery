namespace UnityEngine.Timeline;

[Extension]
[Token(Token = "0x200007B")]
public static class TimelineClipExtensions
{
	[Token(Token = "0x4000189")]
	private static readonly string k_UndoSetParentTrackText; //Field offset: 0x0

	[Address(RVA = "0x19C8708", Offset = "0x19C8708", Length = "0x60")]
	[Token(Token = "0x600036F")]
	private static TimelineClipExtensions() { }

	[Address(RVA = "0x19C7F98", Offset = "0x19C7F98", Length = "0x324")]
	[Extension]
	[Token(Token = "0x600036C")]
	public static void MoveToTrack(TimelineClip clip, TrackAsset destinationTrack) { }

	[Address(RVA = "0x19C82BC", Offset = "0x19C82BC", Length = "0x120")]
	[Token(Token = "0x600036E")]
	private static void MoveToTrack_Impl(TimelineClip clip, TrackAsset destinationTrack, object asset, TrackAsset parentTrack) { }

	[Address(RVA = "0x19C83DC", Offset = "0x19C83DC", Length = "0x19C")]
	[Extension]
	[Token(Token = "0x600036D")]
	public static bool TryMoveToTrack(TimelineClip clip, TrackAsset destinationTrack) { }

}

