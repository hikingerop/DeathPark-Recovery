namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x2000126")]
public sealed class ExtenderProvidedPropertyAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004EB")]
	private PropertyDescriptor <ExtenderProperty>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40004EC")]
	private IExtenderProvider <Provider>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40004ED")]
	private Type <ReceiverType>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x17000167")]
	public private PropertyDescriptor ExtenderProperty
	{
		[Address(RVA = "0x171FBE0", Offset = "0x171FBE0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006FD")]
		 get { } //Length: 8
		[Address(RVA = "0x171FBE8", Offset = "0x171FBE8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006FE")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000168")]
	public private IExtenderProvider Provider
	{
		[Address(RVA = "0x171FBF0", Offset = "0x171FBF0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006FF")]
		 get { } //Length: 8
		[Address(RVA = "0x171FBF8", Offset = "0x171FBF8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000700")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000169")]
	public private Type ReceiverType
	{
		[Address(RVA = "0x171FC00", Offset = "0x171FC00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000701")]
		 get { } //Length: 8
		[Address(RVA = "0x171FC08", Offset = "0x171FC08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000702")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x171FBD8", Offset = "0x171FBD8", Length = "0x8")]
	[Token(Token = "0x60006FC")]
	public ExtenderProvidedPropertyAttribute() { }

	[Address(RVA = "0x171E508", Offset = "0x171E508", Length = "0x78")]
	[Token(Token = "0x60006FB")]
	internal static ExtenderProvidedPropertyAttribute Create(PropertyDescriptor extenderProperty, Type receiverType, IExtenderProvider provider) { }

	[Address(RVA = "0x171FC10", Offset = "0x171FC10", Length = "0xCC")]
	[Token(Token = "0x6000703")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x171FBE0", Offset = "0x171FBE0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006FD")]
	public PropertyDescriptor get_ExtenderProperty() { }

	[Address(RVA = "0x171FBF0", Offset = "0x171FBF0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006FF")]
	public IExtenderProvider get_Provider() { }

	[Address(RVA = "0x171FC00", Offset = "0x171FC00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000701")]
	public Type get_ReceiverType() { }

	[Address(RVA = "0x171FCDC", Offset = "0x171FCDC", Length = "0x8")]
	[Token(Token = "0x6000704")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x171FCE4", Offset = "0x171FCE4", Length = "0x38")]
	[Token(Token = "0x6000705")]
	public virtual bool IsDefaultAttribute() { }

	[Address(RVA = "0x171FBE8", Offset = "0x171FBE8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006FE")]
	private void set_ExtenderProperty(PropertyDescriptor value) { }

	[Address(RVA = "0x171FBF8", Offset = "0x171FBF8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000700")]
	private void set_Provider(IExtenderProvider value) { }

	[Address(RVA = "0x171FC08", Offset = "0x171FC08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000702")]
	private void set_ReceiverType(Type value) { }

}

