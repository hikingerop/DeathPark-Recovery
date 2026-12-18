namespace System.ComponentModel;

[Token(Token = "0x200012C")]
public class Int16Converter : BaseNumberConverter
{

	[Token(Token = "0x1700016B")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x1720234", Offset = "0x1720234", Length = "0x30")]
		[Token(Token = "0x6000712")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x17203C8", Offset = "0x17203C8", Length = "0x8")]
	[Token(Token = "0x6000716")]
	public Int16Converter() { }

	[Address(RVA = "0x1720264", Offset = "0x1720264", Length = "0x88")]
	[Token(Token = "0x6000713")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x17202EC", Offset = "0x17202EC", Length = "0x38")]
	[Token(Token = "0x6000714")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x1720234", Offset = "0x1720234", Length = "0x30")]
	[Token(Token = "0x6000712")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x1720324", Offset = "0x1720324", Length = "0xA4")]
	[Token(Token = "0x6000715")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

