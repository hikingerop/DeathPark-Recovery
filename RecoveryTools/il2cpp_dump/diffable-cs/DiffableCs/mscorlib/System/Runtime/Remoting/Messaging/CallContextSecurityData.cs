namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200037A")]
internal class CallContextSecurityData : ICloneable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DF8")]
	private IPrincipal _principal; //Field offset: 0x10

	[Token(Token = "0x17000329")]
	internal bool HasInfo
	{
		[Address(RVA = "0x11AB060", Offset = "0x11AB060", Length = "0x10")]
		[Token(Token = "0x6001BB1")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x11AB184", Offset = "0x11AB184", Length = "0x8")]
	[Token(Token = "0x6001BB3")]
	public CallContextSecurityData() { }

	[Address(RVA = "0x11AAD64", Offset = "0x11AAD64", Length = "0x68")]
	[Token(Token = "0x6001BB2")]
	public override object Clone() { }

	[Address(RVA = "0x11AB060", Offset = "0x11AB060", Length = "0x10")]
	[Token(Token = "0x6001BB1")]
	internal bool get_HasInfo() { }

}

