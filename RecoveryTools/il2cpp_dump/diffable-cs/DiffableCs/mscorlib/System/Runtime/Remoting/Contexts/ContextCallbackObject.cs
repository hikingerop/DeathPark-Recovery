namespace System.Runtime.Remoting.Contexts;

[Token(Token = "0x200034C")]
internal class ContextCallbackObject : ContextBoundObject
{

	[Address(RVA = "0x11A47A8", Offset = "0x11A47A8", Length = "0x8")]
	[Token(Token = "0x6001B1F")]
	public ContextCallbackObject() { }

	[Address(RVA = "0x11A47B0", Offset = "0x11A47B0", Length = "0x4")]
	[Token(Token = "0x6001B1E")]
	public void DoCallBack(CrossContextDelegate deleg) { }

}

