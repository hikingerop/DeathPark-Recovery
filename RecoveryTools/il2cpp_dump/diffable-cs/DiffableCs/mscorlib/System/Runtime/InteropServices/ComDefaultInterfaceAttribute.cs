namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets::Class (4), Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x200041E")]
public sealed class ComDefaultInterfaceAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001107")]
	internal Type _val; //Field offset: 0x10

	[Address(RVA = "0x11D79C4", Offset = "0x11D79C4", Length = "0x28")]
	[Token(Token = "0x6001F7A")]
	public ComDefaultInterfaceAttribute(Type defaultInterface) { }

}

