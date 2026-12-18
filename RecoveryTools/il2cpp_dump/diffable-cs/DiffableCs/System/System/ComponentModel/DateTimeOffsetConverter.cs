namespace System.ComponentModel;

[Token(Token = "0x2000155")]
public class DateTimeOffsetConverter : TypeConverter
{

	[Address(RVA = "0x17293A8", Offset = "0x17293A8", Length = "0x8")]
	[Token(Token = "0x6000804")]
	public DateTimeOffsetConverter() { }

	[Address(RVA = "0x1728388", Offset = "0x1728388", Length = "0x8C")]
	[Token(Token = "0x6000800")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1728414", Offset = "0x1728414", Length = "0xB0")]
	[Token(Token = "0x6000801")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x17284C4", Offset = "0x17284C4", Length = "0x374")]
	[Token(Token = "0x6000802")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x1728838", Offset = "0x1728838", Length = "0xB70")]
	[Token(Token = "0x6000803")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

}

