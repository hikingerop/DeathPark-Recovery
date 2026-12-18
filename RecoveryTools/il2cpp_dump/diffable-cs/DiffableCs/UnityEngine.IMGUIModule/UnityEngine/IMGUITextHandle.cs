namespace UnityEngine;

[Token(Token = "0x2000021")]
internal class IMGUITextHandle : TextHandle
{
	[Token(Token = "0x2000022")]
	public class TextHandleTuple
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000CC")]
		public float lastTimeUsed; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40000CD")]
		public int hashCode; //Field offset: 0x14

		[Address(RVA = "0x1A8DBF0", Offset = "0x1A8DBF0", Length = "0x38")]
		[Token(Token = "0x60001E7")]
		public TextHandleTuple(float lastTimeUsed, int hashCode) { }

	}

	[Token(Token = "0x40000C7")]
	private static Dictionary<Int32, IMGUITextHandle> textHandles; //Field offset: 0x0
	[Token(Token = "0x40000C8")]
	private static LinkedList<TextHandleTuple> textHandlesTuple; //Field offset: 0x8
	[Token(Token = "0x40000C9")]
	private static float lastCleanupTime; //Field offset: 0x10
	[Token(Token = "0x40000CA")]
	private static int newHandlesSinceCleanup; //Field offset: 0x14
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40000C6")]
	internal LinkedListNode<TextHandleTuple> tuple; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40000CB")]
	internal bool isCachedOnNative; //Field offset: 0xB8

	[Address(RVA = "0x1A8DC40", Offset = "0x1A8DC40", Length = "0xE0")]
	[Token(Token = "0x60001E6")]
	private static IMGUITextHandle() { }

	[Address(RVA = "0x1A8DB94", Offset = "0x1A8DB94", Length = "0x5C")]
	[Token(Token = "0x60001E5")]
	public IMGUITextHandle() { }

	[Address(RVA = "0x1A8D950", Offset = "0x1A8D950", Length = "0x244")]
	[Token(Token = "0x60001DF")]
	private static void ClearUnusedTextHandles() { }

	[Address(RVA = "0x1A8D26C", Offset = "0x1A8D26C", Length = "0x364")]
	[Token(Token = "0x60001E3")]
	private static void ConvertGUIStyleToGenerationSettings(TextGenerationSettings settings, GUIStyle style, Color textColor, string text, Rect rect) { }

	[Address(RVA = "0x1A8B594", Offset = "0x1A8B594", Length = "0xA4")]
	[Token(Token = "0x60001DB")]
	internal static void EmptyManagedCache() { }

	[Address(RVA = "0x1A8AA74", Offset = "0x1A8AA74", Length = "0x100")]
	[Token(Token = "0x60001E1")]
	internal static float GetLineHeight(GUIStyle style) { }

	[Address(RVA = "0x1A8B040", Offset = "0x1A8B040", Length = "0x8")]
	[Token(Token = "0x60001E2")]
	internal Vector2 GetPreferredSize() { }

	[Address(RVA = "0x1A8AE1C", Offset = "0x1A8AE1C", Length = "0x12C")]
	[Token(Token = "0x60001DC")]
	internal static IMGUITextHandle GetTextHandle(GUIStyle style, Rect position, string content, Color32 textColor) { }

	[Address(RVA = "0x1A8B3D0", Offset = "0x1A8B3D0", Length = "0x128")]
	[Token(Token = "0x60001DD")]
	internal static IMGUITextHandle GetTextHandle(GUIStyle style, Rect position, string content, Color32 textColor, ref bool isCached) { }

	[Address(RVA = "0x1A8D5D0", Offset = "0x1A8D5D0", Length = "0x368")]
	[Token(Token = "0x60001E0")]
	private static IMGUITextHandle GetTextHandle(TextGenerationSettings settings, bool isCalledFromNative, ref bool isCached) { }

	[Address(RVA = "0x1A8DC28", Offset = "0x1A8DC28", Length = "0x18")]
	[Token(Token = "0x60001E4")]
	private static TextOverflowMode LegacyClippingToNewOverflow(TextClipping clipping) { }

	[Address(RVA = "0x1A8D938", Offset = "0x1A8D938", Length = "0x18")]
	[Token(Token = "0x60001DE")]
	private static bool ShouldCleanup(float currentTime, float lastTime, float cleanupThreshold) { }

}

