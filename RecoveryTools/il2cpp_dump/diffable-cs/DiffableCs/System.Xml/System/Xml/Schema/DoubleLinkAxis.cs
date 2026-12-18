namespace System.Xml.Schema;

[Token(Token = "0x200014C")]
internal class DoubleLinkAxis : Axis
{
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000705")]
	internal Axis next; //Field offset: 0x40

	[Token(Token = "0x170003B5")]
	internal Axis Next
	{
		[Address(RVA = "0x168C134", Offset = "0x168C134", Length = "0x8")]
		[Token(Token = "0x6000E59")]
		internal get { } //Length: 8
		[Address(RVA = "0x168C13C", Offset = "0x168C13C", Length = "0x8")]
		[Token(Token = "0x6000E5A")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x168C144", Offset = "0x168C144", Length = "0x54")]
	[Token(Token = "0x6000E5B")]
	internal DoubleLinkAxis(Axis axis, DoubleLinkAxis inputaxis) { }

	[Address(RVA = "0x168C198", Offset = "0x168C198", Length = "0xC0")]
	[Token(Token = "0x6000E5C")]
	internal static DoubleLinkAxis ConvertTree(Axis axis) { }

	[Address(RVA = "0x168C134", Offset = "0x168C134", Length = "0x8")]
	[Token(Token = "0x6000E59")]
	internal Axis get_Next() { }

	[Address(RVA = "0x168C13C", Offset = "0x168C13C", Length = "0x8")]
	[Token(Token = "0x6000E5A")]
	internal void set_Next(Axis value) { }

}

