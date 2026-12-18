namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x20001ED")]
internal static class KeyboardEventExtensions
{

	[Address(RVA = "0x1C8A28C", Offset = "0x1C8A28C", Length = "0xE8")]
	[Extension]
	[Token(Token = "0x6000DF1")]
	internal static bool ShouldSendNavigationMoveEvent(KeyDownEvent e) { }

	[Address(RVA = "0x1C8A61C", Offset = "0x1C8A61C", Length = "0x44")]
	[Extension]
	[Token(Token = "0x6000DF2")]
	internal static bool ShouldSendNavigationMoveEventRuntime(Event e) { }

}

