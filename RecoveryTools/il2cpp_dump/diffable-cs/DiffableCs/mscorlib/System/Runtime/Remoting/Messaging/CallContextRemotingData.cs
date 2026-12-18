namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x200037B")]
internal class CallContextRemotingData : ICloneable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000DF9")]
	private string _logicalCallID; //Field offset: 0x10

	[Token(Token = "0x1700032B")]
	internal bool HasInfo
	{
		[Address(RVA = "0x11AB050", Offset = "0x11AB050", Length = "0x10")]
		[Token(Token = "0x6001BB6")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x1700032A")]
	internal string LogicalCallID
	{
		[Address(RVA = "0x11AB18C", Offset = "0x11AB18C", Length = "0x8")]
		[Token(Token = "0x6001BB4")]
		internal get { } //Length: 8
		[Address(RVA = "0x11AB194", Offset = "0x11AB194", Length = "0x8")]
		[Token(Token = "0x6001BB5")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x11AB19C", Offset = "0x11AB19C", Length = "0x8")]
	[Token(Token = "0x6001BB8")]
	public CallContextRemotingData() { }

	[Address(RVA = "0x11AACFC", Offset = "0x11AACFC", Length = "0x68")]
	[Token(Token = "0x6001BB7")]
	public override object Clone() { }

	[Address(RVA = "0x11AB050", Offset = "0x11AB050", Length = "0x10")]
	[Token(Token = "0x6001BB6")]
	internal bool get_HasInfo() { }

	[Address(RVA = "0x11AB18C", Offset = "0x11AB18C", Length = "0x8")]
	[Token(Token = "0x6001BB4")]
	internal string get_LogicalCallID() { }

	[Address(RVA = "0x11AB194", Offset = "0x11AB194", Length = "0x8")]
	[Token(Token = "0x6001BB5")]
	internal void set_LogicalCallID(string value) { }

}

