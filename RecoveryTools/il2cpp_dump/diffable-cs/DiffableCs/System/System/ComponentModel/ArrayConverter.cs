namespace System.ComponentModel;

[Token(Token = "0x2000108")]
public class ArrayConverter : CollectionConverter
{
	[Token(Token = "0x2000109")]
	private class ArrayPropertyDescriptor : SimplePropertyDescriptor
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40004B8")]
		private readonly int _index; //Field offset: 0x98

		[Address(RVA = "0x1713D60", Offset = "0x1713D60", Length = "0xB8")]
		[Token(Token = "0x600064B")]
		public ArrayPropertyDescriptor(Type arrayType, Type elementType, int index) { }

		[Address(RVA = "0x1713F30", Offset = "0x1713F30", Length = "0x88")]
		[Token(Token = "0x600064C")]
		public virtual object GetValue(object instance) { }

		[Address(RVA = "0x1713FB8", Offset = "0x1713FB8", Length = "0xF4")]
		[Token(Token = "0x600064D")]
		public virtual void SetValue(object instance, object value) { }

	}


	[Address(RVA = "0x1713F20", Offset = "0x1713F20", Length = "0x8")]
	[Token(Token = "0x600064A")]
	public ArrayConverter() { }

	[Address(RVA = "0x17138B4", Offset = "0x17138B4", Length = "0x190")]
	[Token(Token = "0x6000647")]
	public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	[Address(RVA = "0x1713BA4", Offset = "0x1713BA4", Length = "0x1BC")]
	[Token(Token = "0x6000648")]
	public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	[Address(RVA = "0x1713F18", Offset = "0x1713F18", Length = "0x8")]
	[Token(Token = "0x6000649")]
	public virtual bool GetPropertiesSupported(ITypeDescriptorContext context) { }

}

