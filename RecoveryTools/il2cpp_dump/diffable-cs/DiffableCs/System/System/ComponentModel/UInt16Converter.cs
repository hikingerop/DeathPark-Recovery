namespace System.ComponentModel;

[Token(Token = "0x2000147")]
public class UInt16Converter : BaseNumberConverter
{

	[Token(Token = "0x17000192")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x1727398", Offset = "0x1727398", Length = "0x30")]
		[Token(Token = "0x60007D4")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x172752C", Offset = "0x172752C", Length = "0x8")]
	[Token(Token = "0x60007D8")]
	public UInt16Converter() { }

	[Address(RVA = "0x17273C8", Offset = "0x17273C8", Length = "0x88")]
	[Token(Token = "0x60007D5")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x1727450", Offset = "0x1727450", Length = "0x38")]
	[Token(Token = "0x60007D6")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x1727398", Offset = "0x1727398", Length = "0x30")]
	[Token(Token = "0x60007D4")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x1727488", Offset = "0x1727488", Length = "0xA4")]
	[Token(Token = "0x60007D7")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

