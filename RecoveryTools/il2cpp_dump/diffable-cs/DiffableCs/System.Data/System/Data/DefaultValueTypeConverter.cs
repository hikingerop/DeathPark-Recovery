namespace System.Data;

[Token(Token = "0x2000056")]
internal sealed class DefaultValueTypeConverter : StringConverter
{

	[Address(RVA = "0x1486BC8", Offset = "0x1486BC8", Length = "0x8")]
	[Token(Token = "0x600051F")]
	public DefaultValueTypeConverter() { }

	[Address(RVA = "0x1486D5C", Offset = "0x1486D5C", Length = "0x16C")]
	[Token(Token = "0x6000521")]
	public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	[Address(RVA = "0x1486BD0", Offset = "0x1486BD0", Length = "0x18C")]
	[Token(Token = "0x6000520")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

}

