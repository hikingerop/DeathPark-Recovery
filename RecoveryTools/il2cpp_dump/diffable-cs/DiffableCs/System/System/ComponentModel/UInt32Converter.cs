namespace System.ComponentModel;

[Token(Token = "0x2000148")]
public class UInt32Converter : BaseNumberConverter
{

	[Token(Token = "0x17000193")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x1727534", Offset = "0x1727534", Length = "0x30")]
		[Token(Token = "0x60007D9")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x17276C8", Offset = "0x17276C8", Length = "0x8")]
	[Token(Token = "0x60007DD")]
	public UInt32Converter() { }

	[Address(RVA = "0x1727564", Offset = "0x1727564", Length = "0x88")]
	[Token(Token = "0x60007DA")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x17275EC", Offset = "0x17275EC", Length = "0x38")]
	[Token(Token = "0x60007DB")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x1727534", Offset = "0x1727534", Length = "0x30")]
	[Token(Token = "0x60007D9")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x1727624", Offset = "0x1727624", Length = "0xA4")]
	[Token(Token = "0x60007DC")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

