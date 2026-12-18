namespace System.Reflection;

[Token(Token = "0x20004CA")]
public abstract class PropertyInfo : MemberInfo
{

	[Token(Token = "0x1700044D")]
	public abstract bool CanRead
	{
		[Token(Token = "0x60021EC")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700044E")]
	public abstract bool CanWrite
	{
		[Token(Token = "0x60021ED")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700044F")]
	public override MethodInfo GetMethod
	{
		[Address(RVA = "0x11E6E58", Offset = "0x11E6E58", Length = "0x14")]
		[Token(Token = "0x60021EE")]
		 get { } //Length: 20
	}

	[Token(Token = "0x1700044B")]
	public virtual MemberTypes MemberType
	{
		[Address(RVA = "0x11E6E50", Offset = "0x11E6E50", Length = "0x8")]
		[Token(Token = "0x60021E9")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700044C")]
	public abstract Type PropertyType
	{
		[Token(Token = "0x60021EA")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x11E6E48", Offset = "0x11E6E48", Length = "0x8")]
	[Token(Token = "0x60021E8")]
	protected PropertyInfo() { }

	[Address(RVA = "0x11E6EFC", Offset = "0x11E6EFC", Length = "0x8")]
	[Token(Token = "0x60021F9")]
	public virtual bool Equals(object obj) { }

	[Token(Token = "0x60021EC")]
	public abstract bool get_CanRead() { }

	[Token(Token = "0x60021ED")]
	public abstract bool get_CanWrite() { }

	[Address(RVA = "0x11E6E58", Offset = "0x11E6E58", Length = "0x14")]
	[Token(Token = "0x60021EE")]
	public override MethodInfo get_GetMethod() { }

	[Address(RVA = "0x11E6E50", Offset = "0x11E6E50", Length = "0x8")]
	[Token(Token = "0x60021E9")]
	public virtual MemberTypes get_MemberType() { }

	[Token(Token = "0x60021EA")]
	public abstract Type get_PropertyType() { }

	[Address(RVA = "0x11E6E6C", Offset = "0x11E6E6C", Length = "0x14")]
	[Token(Token = "0x60021EF")]
	public override MethodInfo GetGetMethod() { }

	[Token(Token = "0x60021F0")]
	public abstract MethodInfo GetGetMethod(bool nonPublic) { }

	[Address(RVA = "0x11E6F04", Offset = "0x11E6F04", Length = "0x8")]
	[Token(Token = "0x60021FA")]
	public virtual int GetHashCode() { }

	[Token(Token = "0x60021EB")]
	public abstract ParameterInfo[] GetIndexParameters() { }

	[Token(Token = "0x60021F2")]
	public abstract MethodInfo GetSetMethod(bool nonPublic) { }

	[Address(RVA = "0x11E6E80", Offset = "0x11E6E80", Length = "0x14")]
	[Token(Token = "0x60021F1")]
	public override MethodInfo GetSetMethod() { }

	[Address(RVA = "0x11E6EA8", Offset = "0x11E6EA8", Length = "0x20")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x60021F4")]
	public override object GetValue(object obj, Object[] index) { }

	[Token(Token = "0x60021F5")]
	public abstract object GetValue(object obj, BindingFlags invokeAttr, Binder binder, Object[] index, CultureInfo culture) { }

	[Address(RVA = "0x11E6E94", Offset = "0x11E6E94", Length = "0x14")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x60021F3")]
	public object GetValue(object obj) { }

	[Address(RVA = "0x11E55E8", Offset = "0x11E55E8", Length = "0x2C")]
	[Token(Token = "0x60021FB")]
	public static bool op_Equality(PropertyInfo left, PropertyInfo right) { }

	[Address(RVA = "0x11E55AC", Offset = "0x11E55AC", Length = "0x3C")]
	[Token(Token = "0x60021FC")]
	public static bool op_Inequality(PropertyInfo left, PropertyInfo right) { }

	[Address(RVA = "0x11E6EC8", Offset = "0x11E6EC8", Length = "0x14")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x60021F6")]
	public void SetValue(object obj, object value) { }

	[Address(RVA = "0x11E6EDC", Offset = "0x11E6EDC", Length = "0x20")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x60021F7")]
	public override void SetValue(object obj, object value, Object[] index) { }

	[Token(Token = "0x60021F8")]
	public abstract void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, Object[] index, CultureInfo culture) { }

}

