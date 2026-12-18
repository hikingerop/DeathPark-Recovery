namespace System.Runtime.InteropServices;

[AttributeUsage(5597, Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x2000421")]
public sealed class ComVisibleAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400110D")]
	internal bool _val; //Field offset: 0x10

	[Address(RVA = "0x11D7A14", Offset = "0x11D7A14", Length = "0x28")]
	[Token(Token = "0x6001F7C")]
	public ComVisibleAttribute(bool visibility) { }

}

