namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets::Field (256), Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x200042D")]
public sealed class FieldOffsetAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001175")]
	internal int _val; //Field offset: 0x10

	[Address(RVA = "0x11D7D3C", Offset = "0x11D7D3C", Length = "0x28")]
	[Token(Token = "0x6001F89")]
	public FieldOffsetAttribute(int offset) { }

}

