namespace UnityEngine.Bindings;

[Token(Token = "0x20001E9")]
[VisibleToOtherModules]
internal static class ExceptionMarshaller
{
	[ThreadStatic]
	[Token(Token = "0x40006B4")]
	private static Exception s_pendingException; //Field offset: 0x80000000

	[Address(RVA = "0x1A44B98", Offset = "0x1A44B98", Length = "0x50")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000D33")]
	private static void SetPendingException(Exception ex) { }

}

