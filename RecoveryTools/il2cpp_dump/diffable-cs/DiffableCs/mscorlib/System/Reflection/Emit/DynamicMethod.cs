namespace System.Reflection.Emit;

[Token(Token = "0x20004FB")]
public sealed class DynamicMethod : MethodInfo
{

	[Token(Token = "0x170004FA")]
	public virtual MethodAttributes Attributes
	{
		[Address(RVA = "0x11F6570", Offset = "0x11F6570", Length = "0x38")]
		[Token(Token = "0x600245B")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004FB")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F65A8", Offset = "0x11F65A8", Length = "0x38")]
		[Token(Token = "0x600245C")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004FD")]
	public virtual RuntimeMethodHandle MethodHandle
	{
		[Address(RVA = "0x11F6650", Offset = "0x11F6650", Length = "0x38")]
		[Token(Token = "0x600245F")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004FC")]
	public virtual string Name
	{
		[Address(RVA = "0x11F65E0", Offset = "0x11F65E0", Length = "0x38")]
		[Token(Token = "0x600245D")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004FE")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F6688", Offset = "0x11F6688", Length = "0x38")]
		[Token(Token = "0x6002460")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x11F6570", Offset = "0x11F6570", Length = "0x38")]
	[Token(Token = "0x600245B")]
	public virtual MethodAttributes get_Attributes() { }

	[Address(RVA = "0x11F65A8", Offset = "0x11F65A8", Length = "0x38")]
	[Token(Token = "0x600245C")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F6650", Offset = "0x11F6650", Length = "0x38")]
	[Token(Token = "0x600245F")]
	public virtual RuntimeMethodHandle get_MethodHandle() { }

	[Address(RVA = "0x11F65E0", Offset = "0x11F65E0", Length = "0x38")]
	[Token(Token = "0x600245D")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F6688", Offset = "0x11F6688", Length = "0x38")]
	[Token(Token = "0x6002460")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F6768", Offset = "0x11F6768", Length = "0x38")]
	[Token(Token = "0x6002464")]
	public virtual MethodInfo GetBaseDefinition() { }

	[Address(RVA = "0x11F66C0", Offset = "0x11F66C0", Length = "0x38")]
	[Token(Token = "0x6002461")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F66F8", Offset = "0x11F66F8", Length = "0x38")]
	[Token(Token = "0x6002462")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F6730", Offset = "0x11F6730", Length = "0x38")]
	[Token(Token = "0x6002463")]
	public virtual MethodImplAttributes GetMethodImplementationFlags() { }

	[Address(RVA = "0x11F6618", Offset = "0x11F6618", Length = "0x38")]
	[Token(Token = "0x600245E")]
	public virtual ParameterInfo[] GetParameters() { }

	[Address(RVA = "0x11F67A0", Offset = "0x11F67A0", Length = "0x38")]
	[Token(Token = "0x6002465")]
	public virtual object Invoke(object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11F67D8", Offset = "0x11F67D8", Length = "0x38")]
	[Token(Token = "0x6002466")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

}

