namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets::Assembly (1), Inherited = False)]
[ComVisible(True)]
[Token(Token = "0x200042E")]
public sealed class ComCompatibleVersionAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001176")]
	internal int _major; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4001177")]
	internal int _minor; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001178")]
	internal int _build; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4001179")]
	internal int _revision; //Field offset: 0x1C

	[Address(RVA = "0x11D7D64", Offset = "0x11D7D64", Length = "0x40")]
	[Token(Token = "0x6001F8A")]
	public ComCompatibleVersionAttribute(int major, int minor, int build, int revision) { }

}

