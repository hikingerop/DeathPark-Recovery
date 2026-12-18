namespace UnityEngine.Timeline;

[Token(Token = "0x200007F")]
internal static class TimelineUndo
{

	[Token(Token = "0x170000D2")]
	internal static bool undoEnabled
	{
		[Address(RVA = "0x19C8F80", Offset = "0x19C8F80", Length = "0x8")]
		[Token(Token = "0x6000379")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x19C8F80", Offset = "0x19C8F80", Length = "0x8")]
	[Token(Token = "0x6000379")]
	internal static bool get_undoEnabled() { }

	[Address(RVA = "0x19C8F88", Offset = "0x19C8F88", Length = "0x88")]
	[Token(Token = "0x600037A")]
	public static void PushDestroyUndo(TimelineAsset timeline, object thingToDirty, object objectToDestroy) { }

	[Address(RVA = "0x19C9010", Offset = "0x19C9010", Length = "0x4")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x600037B")]
	public static void PushUndo(Object[] thingsToDirty, string operation) { }

	[Address(RVA = "0x19C9014", Offset = "0x19C9014", Length = "0x4")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x600037C")]
	public static void PushUndo(object thingToDirty, string operation) { }

	[Address(RVA = "0x19C9018", Offset = "0x19C9018", Length = "0x4")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x600037D")]
	public static void RegisterCreatedObjectUndo(object thingCreated, string operation) { }

	[Address(RVA = "0x19C901C", Offset = "0x19C901C", Length = "0x4C")]
	[Token(Token = "0x600037E")]
	internal static string UndoName(string name) { }

}

