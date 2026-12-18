namespace System.Runtime.InteropServices;

[AttributeUsage(5, Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x2000420")]
public sealed class ClassInterfaceAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400110C")]
	internal ClassInterfaceType _val; //Field offset: 0x10

	[Address(RVA = "0x11D79EC", Offset = "0x11D79EC", Length = "0x28")]
	[Token(Token = "0x6001F7B")]
	public ClassInterfaceAttribute(ClassInterfaceType classInterfaceType) { }

}

