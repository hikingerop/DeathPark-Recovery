namespace System.Runtime.Remoting.Messaging;

[Token(Token = "0x2000384")]
internal class CADMethodReturnMessage : CADMessageBase
{
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000E1F")]
	private object _returnValue; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000E20")]
	private CADArgHolder _exception; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000E21")]
	private Type[] _sig; //Field offset: 0x48

	[Token(Token = "0x17000336")]
	internal int PropertiesCount
	{
		[Address(RVA = "0x11AE638", Offset = "0x11AE638", Length = "0x8")]
		[Token(Token = "0x6001BEC")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x11AE0B8", Offset = "0x11AE0B8", Length = "0x380")]
	[Token(Token = "0x6001BE7")]
	internal CADMethodReturnMessage(IMethodReturnMessage retMsg) { }

	[Address(RVA = "0x11AE030", Offset = "0x11AE030", Length = "0x88")]
	[Token(Token = "0x6001BE6")]
	internal static CADMethodReturnMessage Create(IMessage callMsg) { }

	[Address(RVA = "0x11AE638", Offset = "0x11AE638", Length = "0x8")]
	[Token(Token = "0x6001BEC")]
	internal int get_PropertiesCount() { }

	[Address(RVA = "0x11AE574", Offset = "0x11AE574", Length = "0x10")]
	[Token(Token = "0x6001BE9")]
	internal Object[] GetArgs(ArrayList args) { }

	[Address(RVA = "0x11AE438", Offset = "0x11AE438", Length = "0x13C")]
	[Token(Token = "0x6001BE8")]
	internal ArrayList GetArguments() { }

	[Address(RVA = "0x11AE594", Offset = "0x11AE594", Length = "0xA4")]
	[Token(Token = "0x6001BEB")]
	internal Exception GetException(ArrayList args) { }

	[Address(RVA = "0x11AE584", Offset = "0x11AE584", Length = "0x10")]
	[Token(Token = "0x6001BEA")]
	internal object GetReturnValue(ArrayList args) { }

}

