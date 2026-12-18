namespace System.ComponentModel;

[Token(Token = "0x2000152")]
public class CollectionConverter : TypeConverter
{

	[Address(RVA = "0x1713F28", Offset = "0x1713F28", Length = "0x8")]
	[Token(Token = "0x60007F9")]
	public CollectionConverter() { }

	[Address(RVA = "0x1713A44", Offset = "0x1713A44", Length = "0x160")]
	[Token(Token = "0x60007F6")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x1728224", Offset = "0x1728224", Length = "0x8")]
	[Token(Token = "0x60007F7")]
	public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	[Address(RVA = "0x172822C", Offset = "0x172822C", Length = "0x8")]
	[Token(Token = "0x60007F8")]
	public virtual bool GetPropertiesSupported(ITypeDescriptorContext context) { }

}

