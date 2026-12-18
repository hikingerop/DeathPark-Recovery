namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x200027A")]
public static class MouseCaptureController
{

	[Address(RVA = "0x1CA279C", Offset = "0x1CA279C", Length = "0xD4")]
	[Extension]
	[Token(Token = "0x600113E")]
	public static void CaptureMouse(IEventHandler handler) { }

	[Address(RVA = "0x1CA10C8", Offset = "0x1CA10C8", Length = "0xB0")]
	[Extension]
	[Token(Token = "0x600113D")]
	public static bool HasMouseCapture(IEventHandler handler) { }

}

