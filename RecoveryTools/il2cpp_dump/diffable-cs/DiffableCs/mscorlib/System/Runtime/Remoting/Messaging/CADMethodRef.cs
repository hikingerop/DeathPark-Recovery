namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000381")]
internal class CADMethodRef
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E14")]
	private bool ctor; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000E15")]
	private string typeName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000E16")]
	private string methodName; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000E17")]
	private String[] param_names; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000E18")]
	private String[] generic_arg_names; //Field offset: 0x30

	[Address(RVA = "0x11ABEE4", Offset = "0x11ABEE4", Length = "0x28C")]
	[Token(Token = "0x6001BD3")]
	public CADMethodRef(IMethodMessage msg) { }

	[Address(RVA = "0x11AB940", Offset = "0x11AB940", Length = "0x144")]
	[Token(Token = "0x6001BD1")]
	private Type[] GetTypes(String[] typeArray) { }

	[Address(RVA = "0x11ABA84", Offset = "0x11ABA84", Length = "0x460")]
	[Token(Token = "0x6001BD2")]
	public MethodBase Resolve() { }

}

