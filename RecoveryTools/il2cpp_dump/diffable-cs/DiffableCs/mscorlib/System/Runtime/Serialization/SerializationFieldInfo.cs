namespace System.Runtime.Serialization;

[Token(Token = "0x20003D0")]
internal sealed class SerializationFieldInfo : FieldInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ED2")]
	private RuntimeFieldInfo m_field; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000ED3")]
	private string m_serializationName; //Field offset: 0x18

	[Token(Token = "0x170003D0")]
	public virtual FieldAttributes Attributes
	{
		[Address(RVA = "0x11C0B64", Offset = "0x11C0B64", Length = "0x20")]
		[Token(Token = "0x6001DB4")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170003CB")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11C0A3C", Offset = "0x11C0A3C", Length = "0x1C")]
		[Token(Token = "0x6001DA8")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170003CF")]
	public virtual RuntimeFieldHandle FieldHandle
	{
		[Address(RVA = "0x11C0B44", Offset = "0x11C0B44", Length = "0x20")]
		[Token(Token = "0x6001DB3")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170003CE")]
	internal RuntimeFieldInfo FieldInfo
	{
		[Address(RVA = "0x11C0B3C", Offset = "0x11C0B3C", Length = "0x8")]
		[Token(Token = "0x6001DB2")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170003CD")]
	public virtual Type FieldType
	{
		[Address(RVA = "0x11C0ADC", Offset = "0x11C0ADC", Length = "0x20")]
		[Token(Token = "0x6001DAD")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170003C9")]
	public virtual int MetadataToken
	{
		[Address(RVA = "0x11C0A14", Offset = "0x11C0A14", Length = "0x20")]
		[Token(Token = "0x6001DA5")]
		 get { } //Length: 32
	}

	[Token(Token = "0x170003C8")]
	public virtual Module Module
	{
		[Address(RVA = "0x11C09F8", Offset = "0x11C09F8", Length = "0x1C")]
		[Token(Token = "0x6001DA4")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170003CA")]
	public virtual string Name
	{
		[Address(RVA = "0x11C0A34", Offset = "0x11C0A34", Length = "0x8")]
		[Token(Token = "0x6001DA7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170003CC")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11C0A58", Offset = "0x11C0A58", Length = "0x1C")]
		[Token(Token = "0x6001DA9")]
		 get { } //Length: 28
	}

	[Address(RVA = "0x11B9A78", Offset = "0x11B9A78", Length = "0x90")]
	[Token(Token = "0x6001DA6")]
	internal SerializationFieldInfo(RuntimeFieldInfo field, string namePrefix) { }

	[Address(RVA = "0x11C0B64", Offset = "0x11C0B64", Length = "0x20")]
	[Token(Token = "0x6001DB4")]
	public virtual FieldAttributes get_Attributes() { }

	[Address(RVA = "0x11C0A3C", Offset = "0x11C0A3C", Length = "0x1C")]
	[Token(Token = "0x6001DA8")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11C0B44", Offset = "0x11C0B44", Length = "0x20")]
	[Token(Token = "0x6001DB3")]
	public virtual RuntimeFieldHandle get_FieldHandle() { }

	[Address(RVA = "0x11C0B3C", Offset = "0x11C0B3C", Length = "0x8")]
	[Token(Token = "0x6001DB2")]
	internal RuntimeFieldInfo get_FieldInfo() { }

	[Address(RVA = "0x11C0ADC", Offset = "0x11C0ADC", Length = "0x20")]
	[Token(Token = "0x6001DAD")]
	public virtual Type get_FieldType() { }

	[Address(RVA = "0x11C0A14", Offset = "0x11C0A14", Length = "0x20")]
	[Token(Token = "0x6001DA5")]
	public virtual int get_MetadataToken() { }

	[Address(RVA = "0x11C09F8", Offset = "0x11C09F8", Length = "0x1C")]
	[Token(Token = "0x6001DA4")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11C0A34", Offset = "0x11C0A34", Length = "0x8")]
	[Token(Token = "0x6001DA7")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11C0A58", Offset = "0x11C0A58", Length = "0x1C")]
	[Token(Token = "0x6001DA9")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11C0A74", Offset = "0x11C0A74", Length = "0x24")]
	[Token(Token = "0x6001DAA")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11C0A98", Offset = "0x11C0A98", Length = "0x24")]
	[Token(Token = "0x6001DAB")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11C0AFC", Offset = "0x11C0AFC", Length = "0x20")]
	[Token(Token = "0x6001DAE")]
	public virtual object GetValue(object obj) { }

	[Address(RVA = "0x11BA928", Offset = "0x11BA928", Length = "0x80")]
	[Token(Token = "0x6001DAF")]
	internal object InternalGetValue(object obj) { }

	[Address(RVA = "0x11BA220", Offset = "0x11BA220", Length = "0xB0")]
	[Token(Token = "0x6001DB1")]
	internal void InternalSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

	[Address(RVA = "0x11C0ABC", Offset = "0x11C0ABC", Length = "0x20")]
	[Token(Token = "0x6001DAC")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11C0B1C", Offset = "0x11C0B1C", Length = "0x20")]
	[Token(Token = "0x6001DB0")]
	public virtual void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

}

