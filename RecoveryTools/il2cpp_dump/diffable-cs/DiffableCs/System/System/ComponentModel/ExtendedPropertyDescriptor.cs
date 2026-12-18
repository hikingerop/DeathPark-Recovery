namespace System.ComponentModel;

[Token(Token = "0x2000125")]
internal sealed class ExtendedPropertyDescriptor : PropertyDescriptor
{
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40004E9")]
	private readonly ReflectPropertyDescriptor _extenderInfo; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40004EA")]
	private readonly IExtenderProvider _provider; //Field offset: 0x90

	[Token(Token = "0x17000163")]
	public virtual Type ComponentType
	{
		[Address(RVA = "0x171E814", Offset = "0x171E814", Length = "0x20")]
		[Token(Token = "0x60006F3")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000166")]
	public virtual string DisplayName
	{
		[Address(RVA = "0x171E948", Offset = "0x171E948", Length = "0x1C8")]
		[Token(Token = "0x60006F6")]
		 get { } //Length: 456
	}

	[Token(Token = "0x17000164")]
	public virtual bool IsReadOnly
	{
		[Address(RVA = "0x171E834", Offset = "0x171E834", Length = "0xE4")]
		[Token(Token = "0x60006F4")]
		 get { } //Length: 228
	}

	[Token(Token = "0x17000165")]
	public virtual Type PropertyType
	{
		[Address(RVA = "0x171E918", Offset = "0x171E918", Length = "0x20")]
		[Token(Token = "0x60006F5")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x171E344", Offset = "0x171E344", Length = "0x1C0")]
	[Token(Token = "0x60006F1")]
	public ExtendedPropertyDescriptor(ReflectPropertyDescriptor extenderInfo, Type receiverType, IExtenderProvider provider, Attribute[] attributes) { }

	[Address(RVA = "0x171E580", Offset = "0x171E580", Length = "0x20")]
	[Token(Token = "0x60006F2")]
	public virtual bool CanResetValue(object comp) { }

	[Address(RVA = "0x171E814", Offset = "0x171E814", Length = "0x20")]
	[Token(Token = "0x60006F3")]
	public virtual Type get_ComponentType() { }

	[Address(RVA = "0x171E948", Offset = "0x171E948", Length = "0x1C8")]
	[Token(Token = "0x60006F6")]
	public virtual string get_DisplayName() { }

	[Address(RVA = "0x171E834", Offset = "0x171E834", Length = "0xE4")]
	[Token(Token = "0x60006F4")]
	public virtual bool get_IsReadOnly() { }

	[Address(RVA = "0x171E918", Offset = "0x171E918", Length = "0x20")]
	[Token(Token = "0x60006F5")]
	public virtual Type get_PropertyType() { }

	[Address(RVA = "0x171ED1C", Offset = "0x171ED1C", Length = "0x20")]
	[Token(Token = "0x60006F7")]
	public virtual object GetValue(object comp) { }

	[Address(RVA = "0x171EE6C", Offset = "0x171EE6C", Length = "0x20")]
	[Token(Token = "0x60006F8")]
	public virtual void ResetValue(object comp) { }

	[Address(RVA = "0x171F320", Offset = "0x171F320", Length = "0x24")]
	[Token(Token = "0x60006F9")]
	public virtual void SetValue(object component, object value) { }

	[Address(RVA = "0x171F79C", Offset = "0x171F79C", Length = "0x20")]
	[Token(Token = "0x60006FA")]
	public virtual bool ShouldSerializeValue(object comp) { }

}

