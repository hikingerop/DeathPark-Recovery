namespace System.ComponentModel;

[Token(Token = "0x2000140")]
public class StringConverter : TypeConverter
{

	[Address(RVA = "0x17262B4", Offset = "0x17262B4", Length = "0x8")]
	[Token(Token = "0x60007B2")]
	public StringConverter() { }

	[Address(RVA = "0x17261F4", Offset = "0x17261F4", Length = "0x8C")]
	[Token(Token = "0x60007B0")]
	public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	[Address(RVA = "0x1726280", Offset = "0x1726280", Length = "0x34")]
	[Token(Token = "0x60007B1")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

}

