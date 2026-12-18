namespace System.Reflection;

[ComVisible(True)]
[Token(Token = "0x20004E7")]
public class LocalVariableInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013B3")]
	internal Type type; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013B4")]
	internal bool is_pinned; //Field offset: 0x18
	[FieldOffset(Offset = "0x1A")]
	[Token(Token = "0x40013B5")]
	internal ushort position; //Field offset: 0x1A

	[Address(RVA = "0x11EF8B4", Offset = "0x11EF8B4", Length = "0x8")]
	[Token(Token = "0x6002350")]
	protected LocalVariableInfo() { }

	[Address(RVA = "0x11EF8BC", Offset = "0x11EF8BC", Length = "0xB4")]
	[Token(Token = "0x6002351")]
	public virtual string ToString() { }

}

