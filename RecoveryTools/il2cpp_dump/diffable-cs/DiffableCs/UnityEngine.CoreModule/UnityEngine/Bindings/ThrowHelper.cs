namespace UnityEngine.Bindings;

[Token(Token = "0x20001E3")]
[VisibleToOtherModules]
internal static class ThrowHelper
{

	[Address(RVA = "0x1A3AAE8", Offset = "0x1A3AAE8", Length = "0x90")]
	[DoesNotReturn]
	[Token(Token = "0x6000D2A")]
	public static void ThrowArgumentNullException(object obj, string parameterName) { }

	[Address(RVA = "0x1A3A2E4", Offset = "0x1A3A2E4", Length = "0x84")]
	[DoesNotReturn]
	[Token(Token = "0x6000D2B")]
	public static void ThrowNullReferenceException(object obj) { }

}

