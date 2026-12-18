namespace System.Reflection.Emit;

[Token(Token = "0x20004FF")]
public sealed class GenericTypeParameterBuilder : TypeInfo
{

	[Token(Token = "0x1700050D")]
	public virtual Assembly Assembly
	{
		[Address(RVA = "0x11F6F98", Offset = "0x11F6F98", Length = "0x38")]
		[Token(Token = "0x6002492")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700050E")]
	public virtual string AssemblyQualifiedName
	{
		[Address(RVA = "0x11F6FD0", Offset = "0x11F6FD0", Length = "0x38")]
		[Token(Token = "0x6002493")]
		 get { } //Length: 56
	}

	[Token(Token = "0x1700050F")]
	public virtual Type BaseType
	{
		[Address(RVA = "0x11F7008", Offset = "0x11F7008", Length = "0x38")]
		[Token(Token = "0x6002494")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000510")]
	public virtual string FullName
	{
		[Address(RVA = "0x11F7040", Offset = "0x11F7040", Length = "0x38")]
		[Token(Token = "0x6002495")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000511")]
	public virtual Module Module
	{
		[Address(RVA = "0x11F7078", Offset = "0x11F7078", Length = "0x38")]
		[Token(Token = "0x6002496")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000512")]
	public virtual string Name
	{
		[Address(RVA = "0x11F70B0", Offset = "0x11F70B0", Length = "0x38")]
		[Token(Token = "0x6002497")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000513")]
	public virtual string Namespace
	{
		[Address(RVA = "0x11F70E8", Offset = "0x11F70E8", Length = "0x38")]
		[Token(Token = "0x6002498")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000514")]
	public virtual Type UnderlyingSystemType
	{
		[Address(RVA = "0x11F7120", Offset = "0x11F7120", Length = "0x38")]
		[Token(Token = "0x6002499")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x11F6F98", Offset = "0x11F6F98", Length = "0x38")]
	[Token(Token = "0x6002492")]
	public virtual Assembly get_Assembly() { }

	[Address(RVA = "0x11F6FD0", Offset = "0x11F6FD0", Length = "0x38")]
	[Token(Token = "0x6002493")]
	public virtual string get_AssemblyQualifiedName() { }

	[Address(RVA = "0x11F7008", Offset = "0x11F7008", Length = "0x38")]
	[Token(Token = "0x6002494")]
	public virtual Type get_BaseType() { }

	[Address(RVA = "0x11F7040", Offset = "0x11F7040", Length = "0x38")]
	[Token(Token = "0x6002495")]
	public virtual string get_FullName() { }

	[Address(RVA = "0x11F7078", Offset = "0x11F7078", Length = "0x38")]
	[Token(Token = "0x6002496")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11F70B0", Offset = "0x11F70B0", Length = "0x38")]
	[Token(Token = "0x6002497")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F70E8", Offset = "0x11F70E8", Length = "0x38")]
	[Token(Token = "0x6002498")]
	public virtual string get_Namespace() { }

	[Address(RVA = "0x11F7120", Offset = "0x11F7120", Length = "0x38")]
	[Token(Token = "0x6002499")]
	public virtual Type get_UnderlyingSystemType() { }

	[Address(RVA = "0x11F7158", Offset = "0x11F7158", Length = "0x38")]
	[Token(Token = "0x600249A")]
	protected virtual TypeAttributes GetAttributeFlagsImpl() { }

	[Address(RVA = "0x11F7190", Offset = "0x11F7190", Length = "0x38")]
	[Token(Token = "0x600249B")]
	protected virtual ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11F71C8", Offset = "0x11F71C8", Length = "0x38")]
	[ComVisible(True)]
	[Token(Token = "0x600249C")]
	public virtual ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F7200", Offset = "0x11F7200", Length = "0x38")]
	[Token(Token = "0x600249D")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F7238", Offset = "0x11F7238", Length = "0x38")]
	[Token(Token = "0x600249E")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F7270", Offset = "0x11F7270", Length = "0x38")]
	[Token(Token = "0x600249F")]
	public virtual Type GetElementType() { }

	[Address(RVA = "0x11F72A8", Offset = "0x11F72A8", Length = "0x38")]
	[Token(Token = "0x60024A0")]
	public virtual EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F72E0", Offset = "0x11F72E0", Length = "0x38")]
	[Token(Token = "0x60024A1")]
	public virtual FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F7318", Offset = "0x11F7318", Length = "0x38")]
	[Token(Token = "0x60024A2")]
	public virtual FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F7350", Offset = "0x11F7350", Length = "0x38")]
	[Token(Token = "0x60024A3")]
	public virtual Type[] GetInterfaces() { }

	[Address(RVA = "0x11F7388", Offset = "0x11F7388", Length = "0x38")]
	[Token(Token = "0x60024A4")]
	public virtual MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F73C0", Offset = "0x11F73C0", Length = "0x38")]
	[Token(Token = "0x60024A5")]
	protected virtual MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11F73F8", Offset = "0x11F73F8", Length = "0x38")]
	[Token(Token = "0x60024A6")]
	public virtual MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F7430", Offset = "0x11F7430", Length = "0x38")]
	[Token(Token = "0x60024A7")]
	public virtual Type GetNestedType(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F7468", Offset = "0x11F7468", Length = "0x38")]
	[Token(Token = "0x60024A8")]
	public virtual PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F74A0", Offset = "0x11F74A0", Length = "0x38")]
	[Token(Token = "0x60024A9")]
	protected virtual PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11F74D8", Offset = "0x11F74D8", Length = "0x38")]
	[Token(Token = "0x60024AA")]
	protected virtual bool HasElementTypeImpl() { }

	[Address(RVA = "0x11F7510", Offset = "0x11F7510", Length = "0x38")]
	[Token(Token = "0x60024AB")]
	public virtual object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, Object[] args, ParameterModifier[] modifiers, CultureInfo culture, String[] namedParameters) { }

	[Address(RVA = "0x11F7548", Offset = "0x11F7548", Length = "0x38")]
	[Token(Token = "0x60024AC")]
	protected virtual bool IsArrayImpl() { }

	[Address(RVA = "0x11F7580", Offset = "0x11F7580", Length = "0x38")]
	[Token(Token = "0x60024AD")]
	protected virtual bool IsByRefImpl() { }

	[Address(RVA = "0x11F75B8", Offset = "0x11F75B8", Length = "0x38")]
	[Token(Token = "0x60024AE")]
	protected virtual bool IsCOMObjectImpl() { }

	[Address(RVA = "0x11F75F0", Offset = "0x11F75F0", Length = "0x38")]
	[Token(Token = "0x60024AF")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F7628", Offset = "0x11F7628", Length = "0x38")]
	[Token(Token = "0x60024B0")]
	protected virtual bool IsPointerImpl() { }

	[Address(RVA = "0x11F7660", Offset = "0x11F7660", Length = "0x38")]
	[Token(Token = "0x60024B1")]
	protected virtual bool IsPrimitiveImpl() { }

}

