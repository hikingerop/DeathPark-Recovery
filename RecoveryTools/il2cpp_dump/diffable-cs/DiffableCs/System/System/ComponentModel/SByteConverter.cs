namespace System.ComponentModel;

[Token(Token = "0x200013E")]
public class SByteConverter : BaseNumberConverter
{

	[Token(Token = "0x1700018D")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x1725E8C", Offset = "0x1725E8C", Length = "0x30")]
		[Token(Token = "0x60007A5")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x1726020", Offset = "0x1726020", Length = "0x8")]
	[Token(Token = "0x60007A9")]
	public SByteConverter() { }

	[Address(RVA = "0x1725EBC", Offset = "0x1725EBC", Length = "0x88")]
	[Token(Token = "0x60007A6")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x1725F44", Offset = "0x1725F44", Length = "0x38")]
	[Token(Token = "0x60007A7")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x1725E8C", Offset = "0x1725E8C", Length = "0x30")]
	[Token(Token = "0x60007A5")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x1725F7C", Offset = "0x1725F7C", Length = "0xA4")]
	[Token(Token = "0x60007A8")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

