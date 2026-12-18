namespace System.ComponentModel;

[Token(Token = "0x2000124")]
public class ExpandableObjectConverter : TypeConverter
{

	[Address(RVA = "0x171E2CC", Offset = "0x171E2CC", Length = "0x8")]
	[Token(Token = "0x60006EE")]
	public ExpandableObjectConverter() { }

	[Address(RVA = "0x171E2D4", Offset = "0x171E2D4", Length = "0x68")]
	[Token(Token = "0x60006EF")]
	public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	[Address(RVA = "0x171E33C", Offset = "0x171E33C", Length = "0x8")]
	[Token(Token = "0x60006F0")]
	public virtual bool GetPropertiesSupported(ITypeDescriptorContext context) { }

}

