namespace System.Reflection.Emit;

[Token(Token = "0x2000502")]
public sealed class MethodBuilder : MethodInfo
{

	[Token(Token = "0x17000515")]
	public virtual MethodAttributes Attributes
	{
		[Address(RVA = "0x11F7698", Offset = "0x11F7698", Length = "0x38")]
		[Token(Token = "0x60024B2")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000516")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F76D0", Offset = "0x11F76D0", Length = "0x38")]
		[Token(Token = "0x60024B3")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000517")]
	public virtual RuntimeMethodHandle MethodHandle
	{
		[Address(RVA = "0x11F7708", Offset = "0x11F7708", Length = "0x38")]
		[Token(Token = "0x60024B4")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000518")]
	public virtual string Name
	{
		[Address(RVA = "0x11F7740", Offset = "0x11F7740", Length = "0x38")]
		[Token(Token = "0x60024B5")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000519")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F7778", Offset = "0x11F7778", Length = "0x38")]
		[Token(Token = "0x60024B6")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x11F7698", Offset = "0x11F7698", Length = "0x38")]
	[Token(Token = "0x60024B2")]
	public virtual MethodAttributes get_Attributes() { }

	[Address(RVA = "0x11F76D0", Offset = "0x11F76D0", Length = "0x38")]
	[Token(Token = "0x60024B3")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F7708", Offset = "0x11F7708", Length = "0x38")]
	[Token(Token = "0x60024B4")]
	public virtual RuntimeMethodHandle get_MethodHandle() { }

	[Address(RVA = "0x11F7740", Offset = "0x11F7740", Length = "0x38")]
	[Token(Token = "0x60024B5")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F7778", Offset = "0x11F7778", Length = "0x38")]
	[Token(Token = "0x60024B6")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F77B0", Offset = "0x11F77B0", Length = "0x38")]
	[Token(Token = "0x60024B7")]
	public virtual MethodInfo GetBaseDefinition() { }

	[Address(RVA = "0x11F77E8", Offset = "0x11F77E8", Length = "0x38")]
	[Token(Token = "0x60024B8")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F7820", Offset = "0x11F7820", Length = "0x38")]
	[Token(Token = "0x60024B9")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F7858", Offset = "0x11F7858", Length = "0x38")]
	[Token(Token = "0x60024BA")]
	public virtual MethodImplAttributes GetMethodImplementationFlags() { }

	[Address(RVA = "0x11F7890", Offset = "0x11F7890", Length = "0x38")]
	[Token(Token = "0x60024BB")]
	public virtual ParameterInfo[] GetParameters() { }

	[Address(RVA = "0x11F78C8", Offset = "0x11F78C8", Length = "0x38")]
	[Token(Token = "0x60024BC")]
	public virtual object Invoke(object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11F7900", Offset = "0x11F7900", Length = "0x38")]
	[Token(Token = "0x60024BD")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

}

