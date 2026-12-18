namespace System.Reflection.Emit;

[Token(Token = "0x2000505")]
public sealed class PropertyBuilder : PropertyInfo
{

	[Token(Token = "0x1700051A")]
	public virtual bool CanRead
	{
		[Address(RVA = "0x11F7938", Offset = "0x11F7938", Length = "0x38")]
		[Token(Token = "0x60024BE")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700051B")]
	public virtual bool CanWrite
	{
		[Address(RVA = "0x11F7970", Offset = "0x11F7970", Length = "0x38")]
		[Token(Token = "0x60024BF")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700051C")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F79A8", Offset = "0x11F79A8", Length = "0x38")]
		[Token(Token = "0x60024C0")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700051D")]
	public virtual string Name
	{
		[Address(RVA = "0x11F79E0", Offset = "0x11F79E0", Length = "0x38")]
		[Token(Token = "0x60024C1")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700051E")]
	public virtual Type PropertyType
	{
		[Address(RVA = "0x11F7A18", Offset = "0x11F7A18", Length = "0x38")]
		[Token(Token = "0x60024C2")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700051F")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F7A50", Offset = "0x11F7A50", Length = "0x38")]
		[Token(Token = "0x60024C3")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x11F7938", Offset = "0x11F7938", Length = "0x38")]
	[Token(Token = "0x60024BE")]
	public virtual bool get_CanRead() { }

	[Address(RVA = "0x11F7970", Offset = "0x11F7970", Length = "0x38")]
	[Token(Token = "0x60024BF")]
	public virtual bool get_CanWrite() { }

	[Address(RVA = "0x11F79A8", Offset = "0x11F79A8", Length = "0x38")]
	[Token(Token = "0x60024C0")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F79E0", Offset = "0x11F79E0", Length = "0x38")]
	[Token(Token = "0x60024C1")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F7A18", Offset = "0x11F7A18", Length = "0x38")]
	[Token(Token = "0x60024C2")]
	public virtual Type get_PropertyType() { }

	[Address(RVA = "0x11F7A50", Offset = "0x11F7A50", Length = "0x38")]
	[Token(Token = "0x60024C3")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F7A88", Offset = "0x11F7A88", Length = "0x38")]
	[Token(Token = "0x60024C4")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F7AC0", Offset = "0x11F7AC0", Length = "0x38")]
	[Token(Token = "0x60024C5")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F7AF8", Offset = "0x11F7AF8", Length = "0x38")]
	[Token(Token = "0x60024C6")]
	public virtual MethodInfo GetGetMethod(bool nonPublic) { }

	[Address(RVA = "0x11F7B30", Offset = "0x11F7B30", Length = "0x38")]
	[Token(Token = "0x60024C7")]
	public virtual ParameterInfo[] GetIndexParameters() { }

	[Address(RVA = "0x11F7B68", Offset = "0x11F7B68", Length = "0x38")]
	[Token(Token = "0x60024C8")]
	public virtual MethodInfo GetSetMethod(bool nonPublic) { }

	[Address(RVA = "0x11F7BA0", Offset = "0x11F7BA0", Length = "0x38")]
	[Token(Token = "0x60024C9")]
	public virtual object GetValue(object obj, BindingFlags invokeAttr, Binder binder, Object[] index, CultureInfo culture) { }

	[Address(RVA = "0x11F7BD8", Offset = "0x11F7BD8", Length = "0x38")]
	[Token(Token = "0x60024CA")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F7C10", Offset = "0x11F7C10", Length = "0x38")]
	[Token(Token = "0x60024CB")]
	public virtual void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, Object[] index, CultureInfo culture) { }

}

