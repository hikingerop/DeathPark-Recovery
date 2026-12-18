namespace System.ComponentModel;

[Token(Token = "0x2000136")]
public abstract class PropertyDescriptor : MemberDescriptor
{
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000506")]
	private TypeConverter _converter; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000507")]
	private Hashtable _valueChangedHandlers; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000508")]
	private Object[] _editors; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000509")]
	private Type[] _editorTypes; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400050A")]
	private int _editorCount; //Field offset: 0x80

	[Token(Token = "0x17000176")]
	public abstract Type ComponentType
	{
		[Token(Token = "0x600074E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000177")]
	public override TypeConverter Converter
	{
		[Address(RVA = "0x17221F8", Offset = "0x17221F8", Length = "0x24C")]
		[Token(Token = "0x600074F")]
		 get { } //Length: 588
	}

	[Token(Token = "0x17000178")]
	public abstract bool IsReadOnly
	{
		[Token(Token = "0x6000750")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000179")]
	public abstract Type PropertyType
	{
		[Token(Token = "0x6000751")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1721C54", Offset = "0x1721C54", Length = "0x4")]
	[Token(Token = "0x600074C")]
	protected PropertyDescriptor(string name, Attribute[] attrs) { }

	[Address(RVA = "0x171E504", Offset = "0x171E504", Length = "0x4")]
	[Token(Token = "0x600074D")]
	protected PropertyDescriptor(MemberDescriptor descr, Attribute[] attrs) { }

	[Token(Token = "0x6000752")]
	public abstract bool CanResetValue(object component) { }

	[Address(RVA = "0x1722634", Offset = "0x1722634", Length = "0x1E0")]
	[Token(Token = "0x6000754")]
	protected object CreateInstance(Type type) { }

	[Address(RVA = "0x1722814", Offset = "0x1722814", Length = "0x1E4")]
	[Token(Token = "0x6000753")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x17229F8", Offset = "0x17229F8", Length = "0x10")]
	[Token(Token = "0x6000755")]
	protected virtual void FillAttributes(IList attributeList) { }

	[Token(Token = "0x600074E")]
	public abstract Type get_ComponentType() { }

	[Address(RVA = "0x17221F8", Offset = "0x17221F8", Length = "0x24C")]
	[Token(Token = "0x600074F")]
	public override TypeConverter get_Converter() { }

	[Token(Token = "0x6000750")]
	public abstract bool get_IsReadOnly() { }

	[Token(Token = "0x6000751")]
	public abstract Type get_PropertyType() { }

	[Address(RVA = "0x1722AFC", Offset = "0x1722AFC", Length = "0x54")]
	[Token(Token = "0x6000756")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1722B50", Offset = "0x1722B50", Length = "0xE0")]
	[Token(Token = "0x6000757")]
	protected virtual object GetInvocationTarget(Type type, object instance) { }

	[Address(RVA = "0x1722444", Offset = "0x1722444", Length = "0x1F0")]
	[Token(Token = "0x6000758")]
	protected Type GetTypeFromName(string typeName) { }

	[Token(Token = "0x6000759")]
	public abstract object GetValue(object component) { }

	[Address(RVA = "0x1722D28", Offset = "0x1722D28", Length = "0xB0")]
	[Token(Token = "0x600075A")]
	protected override void OnValueChanged(object component, EventArgs e) { }

	[Token(Token = "0x600075B")]
	public abstract void ResetValue(object component) { }

	[Token(Token = "0x600075C")]
	public abstract void SetValue(object component, object value) { }

	[Token(Token = "0x600075D")]
	public abstract bool ShouldSerializeValue(object component) { }

}

