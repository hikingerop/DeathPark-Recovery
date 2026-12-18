namespace System.ComponentModel;

[Token(Token = "0x2000129")]
public interface ICustomTypeDescriptor
{

	[Token(Token = "0x600070B")]
	public AttributeCollection GetAttributes() { }

	[Token(Token = "0x600070C")]
	public TypeConverter GetConverter() { }

	[Token(Token = "0x600070D")]
	public PropertyDescriptorCollection GetProperties() { }

	[Token(Token = "0x600070E")]
	public PropertyDescriptorCollection GetProperties(Attribute[] attributes) { }

	[Token(Token = "0x600070F")]
	public object GetPropertyOwner(PropertyDescriptor pd) { }

}

