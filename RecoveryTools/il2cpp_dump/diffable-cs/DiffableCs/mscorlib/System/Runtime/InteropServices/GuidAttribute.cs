namespace System.Runtime.InteropServices;

[AttributeUsage(5149, Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x2000425")]
public sealed class GuidAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001162")]
	internal string _val; //Field offset: 0x10

	[Address(RVA = "0x11D7A44", Offset = "0x11D7A44", Length = "0x28")]
	[Token(Token = "0x6001F7E")]
	public GuidAttribute(string guid) { }

}

