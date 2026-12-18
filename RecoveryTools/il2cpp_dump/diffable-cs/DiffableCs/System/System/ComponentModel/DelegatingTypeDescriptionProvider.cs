namespace System.ComponentModel;

[Token(Token = "0x200011C")]
internal sealed class DelegatingTypeDescriptionProvider : TypeDescriptionProvider
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004D3")]
	private readonly Type _type; //Field offset: 0x20

	[Token(Token = "0x17000152")]
	internal TypeDescriptionProvider Provider
	{
		[Address(RVA = "0x171C83C", Offset = "0x171C83C", Length = "0x5C")]
		[Token(Token = "0x60006A8")]
		internal get { } //Length: 92
	}

	[Address(RVA = "0x171C80C", Offset = "0x171C80C", Length = "0x28")]
	[Token(Token = "0x60006A7")]
	internal DelegatingTypeDescriptionProvider(Type type) { }

	[Address(RVA = "0x171C898", Offset = "0x171C898", Length = "0x50")]
	[Token(Token = "0x60006A9")]
	public virtual object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, Object[] args) { }

	[Address(RVA = "0x171C83C", Offset = "0x171C83C", Length = "0x5C")]
	[Token(Token = "0x60006A8")]
	internal TypeDescriptionProvider get_Provider() { }

	[Address(RVA = "0x171C8E8", Offset = "0x171C8E8", Length = "0x28")]
	[Token(Token = "0x60006AA")]
	public virtual IDictionary GetCache(object instance) { }

	[Address(RVA = "0x171C910", Offset = "0x171C910", Length = "0x28")]
	[Token(Token = "0x60006AB")]
	public virtual ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

	[Address(RVA = "0x171C938", Offset = "0x171C938", Length = "0x28")]
	[Token(Token = "0x60006AC")]
	protected private virtual IExtenderProvider[] GetExtenderProviders(object instance) { }

	[Address(RVA = "0x171C960", Offset = "0x171C960", Length = "0x38")]
	[Token(Token = "0x60006AD")]
	public virtual Type GetReflectionType(Type objectType, object instance) { }

	[Address(RVA = "0x171C998", Offset = "0x171C998", Length = "0x38")]
	[Token(Token = "0x60006AE")]
	public virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

}

