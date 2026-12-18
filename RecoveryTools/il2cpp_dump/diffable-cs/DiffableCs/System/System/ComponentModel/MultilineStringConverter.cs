namespace System.ComponentModel;

[Token(Token = "0x2000134")]
public class MultilineStringConverter : TypeConverter
{

	[Address(RVA = "0x1721288", Offset = "0x1721288", Length = "0x8")]
	[Token(Token = "0x600073B")]
	public MultilineStringConverter() { }

	[Address(RVA = "0x172112C", Offset = "0x172112C", Length = "0x14C")]
	[Token(Token = "0x6000738")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x1721278", Offset = "0x1721278", Length = "0x8")]
	[Token(Token = "0x6000739")]
	public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	[Address(RVA = "0x1721280", Offset = "0x1721280", Length = "0x8")]
	[Token(Token = "0x600073A")]
	public virtual bool GetPropertiesSupported(ITypeDescriptorContext context) { }

}

