namespace System.Runtime.Serialization;

[Token(Token = "0x20003C3")]
internal class FixupHolderList
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000EBD")]
	internal FixupHolder[] m_values; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000EBE")]
	internal int m_count; //Field offset: 0x18

	[Address(RVA = "0x11BF4F4", Offset = "0x11BF4F4", Length = "0x8")]
	[Token(Token = "0x6001D7A")]
	internal FixupHolderList() { }

	[Address(RVA = "0x11BF5FC", Offset = "0x11BF5FC", Length = "0x6C")]
	[Token(Token = "0x6001D7B")]
	internal FixupHolderList(int startingSize) { }

	[Address(RVA = "0x11BF668", Offset = "0x11BF668", Length = "0xA8")]
	[Token(Token = "0x6001D7C")]
	internal override void Add(FixupHolder fixup) { }

	[Address(RVA = "0x11BF710", Offset = "0x11BF710", Length = "0x88")]
	[Token(Token = "0x6001D7D")]
	private void EnlargeArray() { }

}

