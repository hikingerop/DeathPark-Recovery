namespace UnityEngine.Timeline;

[Token(Token = "0x200007C")]
internal static class TimelineCreateUtilities
{
	[CompilerGenerated]
	[Token(Token = "0x200007D")]
	private sealed class <>c__DisplayClass0_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400018A")]
		public string name; //Field offset: 0x10

		[Address(RVA = "0x19C8A44", Offset = "0x19C8A44", Length = "0x8")]
		[Token(Token = "0x6000375")]
		public <>c__DisplayClass0_0() { }

		[Address(RVA = "0x19C8F20", Offset = "0x19C8F20", Length = "0x30")]
		[Token(Token = "0x6000376")]
		internal bool <GenerateUniqueActorName>b__0(ScriptableObject x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200007E")]
	private sealed class <>c__DisplayClass0_1
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400018B")]
		public string result; //Field offset: 0x10

		[Address(RVA = "0x19C8A4C", Offset = "0x19C8A4C", Length = "0x8")]
		[Token(Token = "0x6000377")]
		public <>c__DisplayClass0_1() { }

		[Address(RVA = "0x19C8F50", Offset = "0x19C8F50", Length = "0x30")]
		[Token(Token = "0x6000378")]
		internal bool <GenerateUniqueActorName>b__1(ScriptableObject x) { }

	}


	[Address(RVA = "0x19C8A54", Offset = "0x19C8A54", Length = "0x1B8")]
	[Token(Token = "0x6000373")]
	public static AnimationClip CreateAnimationClipForTrack(string name, TrackAsset track, bool isLegacy) { }

	[Address(RVA = "0x19C8768", Offset = "0x19C8768", Length = "0x2DC")]
	[Token(Token = "0x6000370")]
	public static string GenerateUniqueActorName(List<ScriptableObject> tracks, string name) { }

	[Address(RVA = "0x19C866C", Offset = "0x19C866C", Length = "0x9C")]
	[Token(Token = "0x6000372")]
	public static void RemoveAssetFromObject(object childAsset, object masterAsset) { }

	[Address(RVA = "0x19C8578", Offset = "0x19C8578", Length = "0xF4")]
	[Token(Token = "0x6000371")]
	public static void SaveAssetIntoObject(object childAsset, object masterAsset) { }

	[Address(RVA = "0x19C8C0C", Offset = "0x19C8C0C", Length = "0x314")]
	[Token(Token = "0x6000374")]
	public static bool ValidateParentTrack(TrackAsset parent, Type childType) { }

}

