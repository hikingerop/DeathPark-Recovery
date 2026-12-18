namespace UnityEngine;

[NativeHeader("Runtime/NameFormatter/NameFormatter.h")]
[Token(Token = "0x20001B7")]
[VisibleToOtherModules]
internal sealed class NameFormatter
{

	[Address(RVA = "0x1A3E064", Offset = "0x1A3E064", Length = "0x1C4")]
	[FreeFunction]
	[Token(Token = "0x6000C0E")]
	public static string FormatVariableName(string name) { }

	[Address(RVA = "0x1A3E228", Offset = "0x1A3E228", Length = "0x44")]
	[Token(Token = "0x6000C0F")]
	private static void FormatVariableName_Injected(ref ManagedSpanWrapper name, out ManagedSpanWrapper ret) { }

}

