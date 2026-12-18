namespace System.ComponentModel;

[Token(Token = "0x200012D")]
public class Int32Converter : BaseNumberConverter
{

	[Token(Token = "0x1700016C")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x17203D0", Offset = "0x17203D0", Length = "0x30")]
		[Token(Token = "0x6000717")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x1720564", Offset = "0x1720564", Length = "0x8")]
	[Token(Token = "0x600071B")]
	public Int32Converter() { }

	[Address(RVA = "0x1720400", Offset = "0x1720400", Length = "0x88")]
	[Token(Token = "0x6000718")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x1720488", Offset = "0x1720488", Length = "0x38")]
	[Token(Token = "0x6000719")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x17203D0", Offset = "0x17203D0", Length = "0x30")]
	[Token(Token = "0x6000717")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x17204C0", Offset = "0x17204C0", Length = "0xA4")]
	[Token(Token = "0x600071A")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

