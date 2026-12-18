namespace System.Runtime.Serialization.Formatters.Binary;

[DefaultMember("Item")]
[Token(Token = "0x200040A")]
internal sealed class IntSizedArray : ICloneable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010B8")]
	internal Int32[] objects; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010B9")]
	internal Int32[] negObjects; //Field offset: 0x18

	[Token(Token = "0x170003E7")]
	internal int Item
	{
		[Address(RVA = "0x11D5CD4", Offset = "0x11D5CD4", Length = "0x78")]
		[Token(Token = "0x6001F46")]
		internal get { } //Length: 120
		[Address(RVA = "0x11D5D4C", Offset = "0x11D5D4C", Length = "0xB8")]
		[Token(Token = "0x6001F47")]
		internal set { } //Length: 184
	}

	[Address(RVA = "0x11D5B2C", Offset = "0x11D5B2C", Length = "0x70")]
	[Token(Token = "0x6001F43")]
	public IntSizedArray() { }

	[Address(RVA = "0x11D5B9C", Offset = "0x11D5B9C", Length = "0xE0")]
	[Token(Token = "0x6001F44")]
	private IntSizedArray(IntSizedArray sizedArray) { }

	[Address(RVA = "0x11D5C7C", Offset = "0x11D5C7C", Length = "0x58")]
	[Token(Token = "0x6001F45")]
	public override object Clone() { }

	[Address(RVA = "0x11D5CD4", Offset = "0x11D5CD4", Length = "0x78")]
	[Token(Token = "0x6001F46")]
	internal int get_Item(int index) { }

	[Address(RVA = "0x11D5E04", Offset = "0x11D5E04", Length = "0x21C")]
	[Token(Token = "0x6001F48")]
	internal void IncreaseCapacity(int index) { }

	[Address(RVA = "0x11D5D4C", Offset = "0x11D5D4C", Length = "0xB8")]
	[Token(Token = "0x6001F47")]
	internal void set_Item(int index, int value) { }

}

