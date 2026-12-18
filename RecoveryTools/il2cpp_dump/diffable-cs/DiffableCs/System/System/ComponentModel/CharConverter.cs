namespace System.ComponentModel;

[Token(Token = "0x2000110")]
public class CharConverter : TypeConverter
{

	[Address(RVA = "0x1715D28", Offset = "0x1715D28", Length = "0x8")]
	[Token(Token = "0x6000675")]
	public CharConverter() { }

	[Address(RVA = "0x1715A94", Offset = "0x1715A94", Length = "0x8C")]
	[Token(Token = "0x6000672")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1715C10", Offset = "0x1715C10", Length = "0x118")]
	[Token(Token = "0x6000674")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x1715B20", Offset = "0x1715B20", Length = "0xF0")]
	[Token(Token = "0x6000673")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

}

