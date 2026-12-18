namespace UnityEngine.Timeline;

[Token(Token = "0x200007A")]
internal static class NotificationUtilities
{

	[Address(RVA = "0x19C75E4", Offset = "0x19C75E4", Length = "0xC")]
	[Token(Token = "0x6000368")]
	public static ScriptPlayable<TimeNotificationBehaviour> CreateNotificationsPlayable(PlayableGraph graph, IEnumerable<IMarker> markers, PlayableDirector director) { }

	[Address(RVA = "0x19C7E1C", Offset = "0x19C7E1C", Length = "0x8")]
	[Token(Token = "0x6000369")]
	public static ScriptPlayable<TimeNotificationBehaviour> CreateNotificationsPlayable(PlayableGraph graph, IEnumerable<IMarker> markers, TimelineAsset timelineAsset) { }

	[Address(RVA = "0x19C75F0", Offset = "0x19C75F0", Length = "0x82C")]
	[Token(Token = "0x600036A")]
	private static ScriptPlayable<TimeNotificationBehaviour> CreateNotificationsPlayable(PlayableGraph graph, IEnumerable<IMarker> markers, IPlayableAsset asset, PlayableDirector director) { }

	[Address(RVA = "0x19C7E24", Offset = "0x19C7E24", Length = "0x174")]
	[Token(Token = "0x600036B")]
	public static bool TrackTypeSupportsNotifications(Type type) { }

}

