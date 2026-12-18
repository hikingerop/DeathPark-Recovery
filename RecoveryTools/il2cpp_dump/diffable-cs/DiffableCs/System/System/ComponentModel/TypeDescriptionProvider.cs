namespace System.ComponentModel;

[Token(Token = "0x2000143")]
public abstract class TypeDescriptionProvider
{
	[Token(Token = "0x2000144")]
	private sealed class EmptyCustomTypeDescriptor : CustomTypeDescriptor
	{

		[Address(RVA = "0x1726BF0", Offset = "0x1726BF0", Length = "0x8")]
		[Token(Token = "0x60007C9")]
		public EmptyCustomTypeDescriptor() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000520")]
	private readonly TypeDescriptionProvider _parent; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000521")]
	private EmptyCustomTypeDescriptor _emptyDescriptor; //Field offset: 0x18

	[Address(RVA = "0x171C834", Offset = "0x171C834", Length = "0x8")]
	[Token(Token = "0x60007BF")]
	protected TypeDescriptionProvider() { }

	[Address(RVA = "0x1726A90", Offset = "0x1726A90", Length = "0xC0")]
	[Token(Token = "0x60007C0")]
	public override object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, Object[] args) { }

	[Address(RVA = "0x1726B50", Offset = "0x1726B50", Length = "0x18")]
	[Token(Token = "0x60007C1")]
	public override IDictionary GetCache(object instance) { }

	[Address(RVA = "0x1726B68", Offset = "0x1726B68", Length = "0x88")]
	[Token(Token = "0x60007C2")]
	public override ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

	[Address(RVA = "0x1726BF8", Offset = "0x1726BF8", Length = "0x108")]
	[Token(Token = "0x60007C3")]
	protected private override IExtenderProvider[] GetExtenderProviders(object instance) { }

	[Address(RVA = "0x1726D00", Offset = "0x1726D00", Length = "0x10")]
	[Token(Token = "0x60007C4")]
	public Type GetReflectionType(Type objectType) { }

	[Address(RVA = "0x1726D10", Offset = "0x1726D10", Length = "0x1C")]
	[Token(Token = "0x60007C5")]
	public override Type GetReflectionType(Type objectType, object instance) { }

	[Address(RVA = "0x1726D2C", Offset = "0x1726D2C", Length = "0x10")]
	[Token(Token = "0x60007C6")]
	public ICustomTypeDescriptor GetTypeDescriptor(Type objectType) { }

	[Address(RVA = "0x1726D3C", Offset = "0x1726D3C", Length = "0x88")]
	[Token(Token = "0x60007C7")]
	public ICustomTypeDescriptor GetTypeDescriptor(object instance) { }

	[Address(RVA = "0x1726DC4", Offset = "0x1726DC4", Length = "0x9C")]
	[Token(Token = "0x60007C8")]
	public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

}

