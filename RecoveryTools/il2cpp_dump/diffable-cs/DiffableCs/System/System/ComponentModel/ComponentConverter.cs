namespace System.ComponentModel;

[Token(Token = "0x2000154")]
public class ComponentConverter : ReferenceConverter
{

	[Address(RVA = "0x17282AC", Offset = "0x17282AC", Length = "0x6C")]
	[Token(Token = "0x60007FD")]
	public ComponentConverter(Type type) { }

	[Address(RVA = "0x1728318", Offset = "0x1728318", Length = "0x68")]
	[Token(Token = "0x60007FE")]
	public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	[Address(RVA = "0x1728380", Offset = "0x1728380", Length = "0x8")]
	[Token(Token = "0x60007FF")]
	public virtual bool GetPropertiesSupported(ITypeDescriptorContext context) { }

}

