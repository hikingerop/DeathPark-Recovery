namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets::Interface (1024), Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x200041D")]
public sealed class InterfaceTypeAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001106")]
	internal ComInterfaceType _val; //Field offset: 0x10

	[Address(RVA = "0x11D799C", Offset = "0x11D799C", Length = "0x28")]
	[Token(Token = "0x6001F79")]
	public InterfaceTypeAttribute(ComInterfaceType interfaceType) { }

}

