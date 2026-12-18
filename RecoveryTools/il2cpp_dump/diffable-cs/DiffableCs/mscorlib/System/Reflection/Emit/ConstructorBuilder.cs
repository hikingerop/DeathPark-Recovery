namespace System.Reflection.Emit;

[Token(Token = "0x20004FA")]
public class ConstructorBuilder : ConstructorInfo
{

	[Token(Token = "0x170004F5")]
	public virtual MethodAttributes Attributes
	{
		[Address(RVA = "0x11F62D0", Offset = "0x11F62D0", Length = "0x38")]
		[Token(Token = "0x600244F")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004F6")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11F6308", Offset = "0x11F6308", Length = "0x38")]
		[Token(Token = "0x6002450")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004F8")]
	public virtual RuntimeMethodHandle MethodHandle
	{
		[Address(RVA = "0x11F63E8", Offset = "0x11F63E8", Length = "0x38")]
		[Token(Token = "0x6002454")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004F7")]
	public virtual string Name
	{
		[Address(RVA = "0x11F6340", Offset = "0x11F6340", Length = "0x38")]
		[Token(Token = "0x6002451")]
		 get { } //Length: 56
	}

	[Token(Token = "0x170004F9")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11F6500", Offset = "0x11F6500", Length = "0x38")]
		[Token(Token = "0x6002459")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x11F62D0", Offset = "0x11F62D0", Length = "0x38")]
	[Token(Token = "0x600244F")]
	public virtual MethodAttributes get_Attributes() { }

	[Address(RVA = "0x11F6308", Offset = "0x11F6308", Length = "0x38")]
	[Token(Token = "0x6002450")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x11F63E8", Offset = "0x11F63E8", Length = "0x38")]
	[Token(Token = "0x6002454")]
	public virtual RuntimeMethodHandle get_MethodHandle() { }

	[Address(RVA = "0x11F6340", Offset = "0x11F6340", Length = "0x38")]
	[Token(Token = "0x6002451")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F6500", Offset = "0x11F6500", Length = "0x38")]
	[Token(Token = "0x6002459")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11F6490", Offset = "0x11F6490", Length = "0x38")]
	[Token(Token = "0x6002457")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F64C8", Offset = "0x11F64C8", Length = "0x38")]
	[Token(Token = "0x6002458")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F63B0", Offset = "0x11F63B0", Length = "0x38")]
	[Token(Token = "0x6002453")]
	public virtual MethodImplAttributes GetMethodImplementationFlags() { }

	[Address(RVA = "0x11F6378", Offset = "0x11F6378", Length = "0x38")]
	[Token(Token = "0x6002452")]
	public virtual ParameterInfo[] GetParameters() { }

	[Address(RVA = "0x11F6420", Offset = "0x11F6420", Length = "0x38")]
	[Token(Token = "0x6002455")]
	public virtual object Invoke(BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11F6538", Offset = "0x11F6538", Length = "0x38")]
	[Token(Token = "0x600245A")]
	public virtual object Invoke(object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11F6458", Offset = "0x11F6458", Length = "0x38")]
	[Token(Token = "0x6002456")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

}

