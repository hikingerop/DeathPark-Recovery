namespace System.ComponentModel;

[Token(Token = "0x2000119")]
public class DecimalConverter : BaseNumberConverter
{

	[Token(Token = "0x1700014E")]
	internal virtual bool AllowHex
	{
		[Address(RVA = "0x171BF20", Offset = "0x171BF20", Length = "0x8")]
		[Token(Token = "0x6000695")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700014F")]
	internal virtual Type TargetType
	{
		[Address(RVA = "0x171BF28", Offset = "0x171BF28", Length = "0x60")]
		[Token(Token = "0x6000696")]
		internal get { } //Length: 96
	}

	[Address(RVA = "0x171C5EC", Offset = "0x171C5EC", Length = "0x8")]
	[Token(Token = "0x600069C")]
	public DecimalConverter() { }

	[Address(RVA = "0x171BF88", Offset = "0x171BF88", Length = "0xAC")]
	[Token(Token = "0x6000697")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x171C034", Offset = "0x171C034", Length = "0x314")]
	[Token(Token = "0x6000698")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x171C348", Offset = "0x171C348", Length = "0xEC")]
	[Token(Token = "0x6000699")]
	internal virtual object FromString(string value, int radix) { }

	[Address(RVA = "0x171C434", Offset = "0x171C434", Length = "0xAC")]
	[Token(Token = "0x600069A")]
	internal virtual object FromString(string value, NumberFormatInfo formatInfo) { }

	[Address(RVA = "0x171BF20", Offset = "0x171BF20", Length = "0x8")]
	[Token(Token = "0x6000695")]
	internal virtual bool get_AllowHex() { }

	[Address(RVA = "0x171BF28", Offset = "0x171BF28", Length = "0x60")]
	[Token(Token = "0x6000696")]
	internal virtual Type get_TargetType() { }

	[Address(RVA = "0x171C4E0", Offset = "0x171C4E0", Length = "0x10C")]
	[Token(Token = "0x600069B")]
	internal virtual string ToString(object value, NumberFormatInfo formatInfo) { }

}

