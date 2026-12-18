namespace UnityEngine.UI;

[Token(Token = "0x200001D")]
public static class FontUpdateTracker
{
	[Token(Token = "0x400006C")]
	private static Dictionary<Font, HashSet`1<Text>> m_Tracked; //Field offset: 0x0

	[Address(RVA = "0x1B15E9C", Offset = "0x1B15E9C", Length = "0x8C")]
	[Token(Token = "0x60000E2")]
	private static FontUpdateTracker() { }

	[Address(RVA = "0x1B15A90", Offset = "0x1B15A90", Length = "0x204")]
	[Token(Token = "0x60000E0")]
	private static void RebuildForFont(Font f) { }

	[Address(RVA = "0x1B15848", Offset = "0x1B15848", Length = "0x248")]
	[Token(Token = "0x60000DF")]
	public static void TrackText(Text t) { }

	[Address(RVA = "0x1B15C94", Offset = "0x1B15C94", Length = "0x208")]
	[Token(Token = "0x60000E1")]
	public static void UntrackText(Text t) { }

}

