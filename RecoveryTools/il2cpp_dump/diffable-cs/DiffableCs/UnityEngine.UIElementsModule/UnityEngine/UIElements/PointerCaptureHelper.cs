namespace UnityEngine.UIElements;

[Extension]
[Token(Token = "0x200029A")]
public static class PointerCaptureHelper
{

	[Address(RVA = "0x1CBF5FC", Offset = "0x1CBF5FC", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x600122B")]
	internal static void ActivateCompatibilityMouseEvents(IPanel panel, int pointerId) { }

	[Address(RVA = "0x1CBF238", Offset = "0x1CBF238", Length = "0x38")]
	[Extension]
	[Token(Token = "0x6001227")]
	public static void CapturePointer(IEventHandler handler, int pointerId) { }

	[Address(RVA = "0x1CBF410", Offset = "0x1CBF410", Length = "0xC8")]
	[Extension]
	[Token(Token = "0x6001229")]
	public static IEventHandler GetCapturingElement(IPanel panel, int pointerId) { }

	[Address(RVA = "0x1CBF0C4", Offset = "0x1CBF0C4", Length = "0x104")]
	[Token(Token = "0x6001225")]
	private static PointerDispatchState GetStateFor(IEventHandler handler) { }

	[Address(RVA = "0x1CBF1C8", Offset = "0x1CBF1C8", Length = "0x38")]
	[Extension]
	[Token(Token = "0x6001226")]
	public static bool HasPointerCapture(IEventHandler handler, int pointerId) { }

	[Address(RVA = "0x1CBF6F4", Offset = "0x1CBF6F4", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x600122C")]
	internal static void PreventCompatibilityMouseEvents(IPanel panel, int pointerId) { }

	[Address(RVA = "0x1CBFB08", Offset = "0x1CBFB08", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x600122E")]
	internal static void ProcessPointerCapture(IPanel panel, int pointerId) { }

	[Address(RVA = "0x1CBF39C", Offset = "0x1CBF39C", Length = "0x38")]
	[Extension]
	[Token(Token = "0x6001228")]
	public static void ReleasePointer(IEventHandler handler, int pointerId) { }

	[Address(RVA = "0x1CBF508", Offset = "0x1CBF508", Length = "0xC4")]
	[Extension]
	[Token(Token = "0x600122A")]
	public static void ReleasePointer(IPanel panel, int pointerId) { }

	[Address(RVA = "0x1CBF7E8", Offset = "0x1CBF7E8", Length = "0x1EC")]
	[Extension]
	[Token(Token = "0x600122D")]
	internal static bool ShouldSendCompatibilityMouseEvents(IPanel panel, IPointerEvent evt) { }

}

