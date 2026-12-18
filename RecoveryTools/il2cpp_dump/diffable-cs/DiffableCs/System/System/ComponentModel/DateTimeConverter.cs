namespace System.ComponentModel;

[Token(Token = "0x2000118")]
public class DateTimeConverter : TypeConverter
{

	[Address(RVA = "0x171BF18", Offset = "0x171BF18", Length = "0x8")]
	[Token(Token = "0x6000694")]
	public DateTimeConverter() { }

	[Address(RVA = "0x171B708", Offset = "0x171B708", Length = "0x8C")]
	[Token(Token = "0x6000690")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x171B794", Offset = "0x171B794", Length = "0xB0")]
	[Token(Token = "0x6000691")]
	public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	[Address(RVA = "0x171B844", Offset = "0x171B844", Length = "0x318")]
	[Token(Token = "0x6000692")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x171BB5C", Offset = "0x171BB5C", Length = "0x3BC")]
	[Token(Token = "0x6000693")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

}

