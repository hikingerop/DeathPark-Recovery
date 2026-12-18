namespace System.ComponentModel;

[Token(Token = "0x200012E")]
public class Int64Converter : BaseNumberConverter
{

	[Token(Token = "0x1700016D")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x172056C", Offset = "0x172056C", Length = "0x30")]
		[Token(Token = "0x600071C")]
		internal get { } //Length: 48
	}

	[Address(RVA = "0x1720700", Offset = "0x1720700", Length = "0x8")]
	[Token(Token = "0x6000720")]
	public Int64Converter() { }

	[Address(RVA = "0x172059C", Offset = "0x172059C", Length = "0x88")]
	[Token(Token = "0x600071D")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x1720624", Offset = "0x1720624", Length = "0x38")]
	[Token(Token = "0x600071E")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x172056C", Offset = "0x172056C", Length = "0x30")]
	[Token(Token = "0x600071C")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x172065C", Offset = "0x172065C", Length = "0xA4")]
	[Token(Token = "0x600071F")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

