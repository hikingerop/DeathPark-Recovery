namespace System.ComponentModel;

[Token(Token = "0x2000149")]
public class UInt64Converter : BaseNumberConverter
{

	[Token(Token = "0x17000194")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x17276D0", Offset = "0x17276D0", Length = "0x30")]
		[Token(Token = "0x60007DE")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x1727864", Offset = "0x1727864", Length = "0x8")]
	[Token(Token = "0x60007E2")]
	public UInt64Converter() { }

	[Address(RVA = "0x1727700", Offset = "0x1727700", Length = "0x88")]
	[Token(Token = "0x60007DF")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x1727788", Offset = "0x1727788", Length = "0x38")]
	[Token(Token = "0x60007E0")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x17276D0", Offset = "0x17276D0", Length = "0x30")]
	[Token(Token = "0x60007DE")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x17277C0", Offset = "0x17277C0", Length = "0xA4")]
	[Token(Token = "0x60007E1")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

