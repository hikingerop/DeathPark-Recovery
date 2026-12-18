namespace System.ComponentModel;

[Token(Token = "0x200011F")]
public class DoubleConverter : BaseNumberConverter
{

	[Token(Token = "0x17000155")]
	internal virtual bool AllowHex
	{
		[Address(RVA = "0x171CF3C", Offset = "0x171CF3C", Length = "0x8")]
		[Token(Token = "0x60006BC")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000156")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x171CF44", Offset = "0x171CF44", Length = "0x30")]
		[Token(Token = "0x60006BD")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x171D100", Offset = "0x171D100", Length = "0x8")]
	[Token(Token = "0x60006C1")]
	public DoubleConverter() { }

	[Address(RVA = "0x171CF74", Offset = "0x171CF74", Length = "0xB4")]
	[Token(Token = "0x60006BE")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x171D028", Offset = "0x171D028", Length = "0x34")]
	[Token(Token = "0x60006BF")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x171CF3C", Offset = "0x171CF3C", Length = "0x8")]
	[Token(Token = "0x60006BC")]
	internal virtual bool get_AllowHex() { }

	[Address(RVA = "0x171CF44", Offset = "0x171CF44", Length = "0x30")]
	[Token(Token = "0x60006BD")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x171D05C", Offset = "0x171D05C", Length = "0xA4")]
	[Token(Token = "0x60006C0")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

