namespace System.Reflection.Emit;

[Token(Token = "0x20004FE")]
public sealed class FieldBuilder : FieldInfo
{

	[Token(Token = "0x17000507")]
	public virtual FieldAttributes Attributes
	{
		[Address(RVA = "0x11F6F10", Offset = "0x11F6F10", Length = "0x8")]
		[Token(Token = "0x6002487")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000508")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F6F18", Offset = "0x11F6F18", Length = "0x8")]
		[Token(Token = "0x6002488")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000509")]
	public virtual RuntimeFieldHandle FieldHandle
	{
		[Address(RVA = "0x11F6F20", Offset = "0x11F6F20", Length = "0x8")]
		[Token(Token = "0x6002489")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700050A")]
	public virtual Type FieldType
	{
		[Address(RVA = "0x11F6F28", Offset = "0x11F6F28", Length = "0x8")]
		[Token(Token = "0x600248A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700050B")]
	public virtual string Name
	{
		[Address(RVA = "0x11F6F30", Offset = "0x11F6F30", Length = "0x8")]
		[Token(Token = "0x600248B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700050C")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F6F38", Offset = "0x11F6F38", Length = "0x8")]
		[Token(Token = "0x600248C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11F6F10", Offset = "0x11F6F10", Length = "0x8")]
	[Token(Token = "0x6002487")]
	public virtual FieldAttributes get_Attributes() { }

	[Address(RVA = "0x11F6F18", Offset = "0x11F6F18", Length = "0x8")]
	[Token(Token = "0x6002488")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F6F20", Offset = "0x11F6F20", Length = "0x8")]
	[Token(Token = "0x6002489")]
	public virtual RuntimeFieldHandle get_FieldHandle() { }

	[Address(RVA = "0x11F6F28", Offset = "0x11F6F28", Length = "0x8")]
	[Token(Token = "0x600248A")]
	public virtual Type get_FieldType() { }

	[Address(RVA = "0x11F6F30", Offset = "0x11F6F30", Length = "0x8")]
	[Token(Token = "0x600248B")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F6F38", Offset = "0x11F6F38", Length = "0x8")]
	[Token(Token = "0x600248C")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F6F40", Offset = "0x11F6F40", Length = "0x8")]
	[Token(Token = "0x600248D")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F6F48", Offset = "0x11F6F48", Length = "0x8")]
	[Token(Token = "0x600248E")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F6F50", Offset = "0x11F6F50", Length = "0x8")]
	[Token(Token = "0x600248F")]
	public virtual object GetValue(object obj) { }

	[Address(RVA = "0x11F6F58", Offset = "0x11F6F58", Length = "0x8")]
	[Token(Token = "0x6002490")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F6F60", Offset = "0x11F6F60", Length = "0x38")]
	[Token(Token = "0x6002491")]
	public virtual void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture) { }

}

