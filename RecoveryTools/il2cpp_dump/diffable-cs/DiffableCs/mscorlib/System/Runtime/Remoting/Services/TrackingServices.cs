namespace System.Runtime.Remoting.Services;

[ComVisible(True)]
[Token(Token = "0x200033C")]
public class TrackingServices
{
	[Token(Token = "0x4000D89")]
	private static ArrayList _handlers; //Field offset: 0x0

	[Address(RVA = "0x119DA88", Offset = "0x119DA88", Length = "0x70")]
	[Token(Token = "0x6001AA6")]
	private static TrackingServices() { }

	[Address(RVA = "0x119BF04", Offset = "0x119BF04", Length = "0x304")]
	[Token(Token = "0x6001AA5")]
	internal static void NotifyDisconnectedObject(object obj) { }

	[Address(RVA = "0x1198928", Offset = "0x1198928", Length = "0x318")]
	[Token(Token = "0x6001AA3")]
	internal static void NotifyMarshaledObject(object obj, ObjRef or) { }

	[Address(RVA = "0x1197CFC", Offset = "0x1197CFC", Length = "0x318")]
	[Token(Token = "0x6001AA4")]
	internal static void NotifyUnmarshaledObject(object obj, ObjRef or) { }

}

