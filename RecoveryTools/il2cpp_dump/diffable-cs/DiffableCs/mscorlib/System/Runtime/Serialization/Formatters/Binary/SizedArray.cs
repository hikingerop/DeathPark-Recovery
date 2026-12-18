namespace System.Runtime.Serialization.Formatters.Binary;

[DefaultMember("Item")]
[Token(Token = "0x2000409")]
internal sealed class SizedArray : ICloneable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010B6")]
	internal Object[] objects; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010B7")]
	internal Object[] negObjects; //Field offset: 0x18

	[Token(Token = "0x170003E6")]
	internal object Item
	{
		[Address(RVA = "0x11D579C", Offset = "0x11D579C", Length = "0x74")]
		[Token(Token = "0x6001F40")]
		internal get { } //Length: 116
		[Address(RVA = "0x11D5810", Offset = "0x11D5810", Length = "0x100")]
		[Token(Token = "0x6001F41")]
		internal set { } //Length: 256
	}

	[Address(RVA = "0x11D55A4", Offset = "0x11D55A4", Length = "0x70")]
	[Token(Token = "0x6001F3C")]
	internal SizedArray() { }

	[Address(RVA = "0x11D5614", Offset = "0x11D5614", Length = "0x7C")]
	[Token(Token = "0x6001F3D")]
	internal SizedArray(int length) { }

	[Address(RVA = "0x11D5690", Offset = "0x11D5690", Length = "0xB4")]
	[Token(Token = "0x6001F3E")]
	private SizedArray(SizedArray sizedArray) { }

	[Address(RVA = "0x11D5744", Offset = "0x11D5744", Length = "0x58")]
	[Token(Token = "0x6001F3F")]
	public override object Clone() { }

	[Address(RVA = "0x11D579C", Offset = "0x11D579C", Length = "0x74")]
	[Token(Token = "0x6001F40")]
	internal object get_Item(int index) { }

	[Address(RVA = "0x11D5910", Offset = "0x11D5910", Length = "0x21C")]
	[Token(Token = "0x6001F42")]
	internal void IncreaseCapacity(int index) { }

	[Address(RVA = "0x11D5810", Offset = "0x11D5810", Length = "0x100")]
	[Token(Token = "0x6001F41")]
	internal void set_Item(int index, object value) { }

}

