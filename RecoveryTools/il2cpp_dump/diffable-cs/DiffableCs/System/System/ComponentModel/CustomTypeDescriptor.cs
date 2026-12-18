namespace System.ComponentModel;

[Token(Token = "0x2000117")]
public abstract class CustomTypeDescriptor : ICustomTypeDescriptor
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004CE")]
	private readonly ICustomTypeDescriptor _parent; //Field offset: 0x10

	[Address(RVA = "0x171B2D8", Offset = "0x171B2D8", Length = "0x8")]
	[Token(Token = "0x600068A")]
	protected CustomTypeDescriptor() { }

	[Address(RVA = "0x171B2E0", Offset = "0x171B2E0", Length = "0xD8")]
	[Token(Token = "0x600068B")]
	public override AttributeCollection GetAttributes() { }

	[Address(RVA = "0x171B3B8", Offset = "0x171B3B8", Length = "0xD8")]
	[Token(Token = "0x600068C")]
	public override TypeConverter GetConverter() { }

	[Address(RVA = "0x171B490", Offset = "0x171B490", Length = "0xDC")]
	[Token(Token = "0x600068D")]
	public override PropertyDescriptorCollection GetProperties() { }

	[Address(RVA = "0x171B56C", Offset = "0x171B56C", Length = "0xE4")]
	[Token(Token = "0x600068E")]
	public override PropertyDescriptorCollection GetProperties(Attribute[] attributes) { }

	[Address(RVA = "0x171B650", Offset = "0x171B650", Length = "0xB8")]
	[Token(Token = "0x600068F")]
	public override object GetPropertyOwner(PropertyDescriptor pd) { }

}

