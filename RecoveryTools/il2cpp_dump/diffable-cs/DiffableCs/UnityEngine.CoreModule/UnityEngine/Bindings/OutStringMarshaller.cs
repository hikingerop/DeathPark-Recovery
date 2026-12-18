namespace UnityEngine.Bindings;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20001EC")]
[VisibleToOtherModules]
internal struct OutStringMarshaller
{

	[Address(RVA = "0x1A44C40", Offset = "0x1A44C40", Length = "0x88")]
	[Token(Token = "0x6000D36")]
	public static string GetStringAndDispose(ManagedSpanWrapper managedSpan) { }

}

