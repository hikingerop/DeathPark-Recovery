namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x2000376")]
public sealed class CallContext
{

	[Address(RVA = "0x11A98F8", Offset = "0x11A98F8", Length = "0x8")]
	[Token(Token = "0x6001B9B")]
	private CallContext() { }

	[Address(RVA = "0x11A9900", Offset = "0x11A9900", Length = "0x8")]
	[Token(Token = "0x6001B9C")]
	internal static object SetCurrentCallContext(LogicalCallContext ctx) { }

	[Address(RVA = "0x11A9908", Offset = "0x11A9908", Length = "0x44")]
	[Token(Token = "0x6001B9D")]
	internal static LogicalCallContext SetLogicalCallContext(LogicalCallContext callCtx) { }

}

