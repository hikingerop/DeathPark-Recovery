namespace System.Xml.Linq;

[Token(Token = "0x2000021")]
public class XObjectChangeEventArgs : EventArgs
{
	[Token(Token = "0x4000055")]
	public static readonly XObjectChangeEventArgs Add; //Field offset: 0x0
	[Token(Token = "0x4000056")]
	public static readonly XObjectChangeEventArgs Remove; //Field offset: 0x8
	[Token(Token = "0x4000057")]
	public static readonly XObjectChangeEventArgs Name; //Field offset: 0x10
	[Token(Token = "0x4000058")]
	public static readonly XObjectChangeEventArgs Value; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000054")]
	private XObjectChange _objectChange; //Field offset: 0x10

	[Address(RVA = "0x154B2A8", Offset = "0x154B2A8", Length = "0xB4")]
	[Token(Token = "0x60000D0")]
	private static XObjectChangeEventArgs() { }

	[Address(RVA = "0x154B23C", Offset = "0x154B23C", Length = "0x6C")]
	[Token(Token = "0x60000CF")]
	public XObjectChangeEventArgs(XObjectChange objectChange) { }

}

