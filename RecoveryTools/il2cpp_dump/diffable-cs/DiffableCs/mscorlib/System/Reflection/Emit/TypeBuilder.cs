namespace System.Reflection.Emit;

[Token(Token = "0x2000507")]
public sealed class TypeBuilder : TypeInfo
{
	[Token(Token = "0x40013FC")]
	public const int UnspecifiedTypeSize = 0; //Field offset: 0x0

	[Token(Token = "0x17000520")]
	public virtual Assembly Assembly
	{
		[Address(RVA = "0x11F7C48", Offset = "0x11F7C48", Length = "0x38")]
		[Token(Token = "0x60024CC")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000521")]
	public virtual string AssemblyQualifiedName
	{
		[Address(RVA = "0x11F7C80", Offset = "0x11F7C80", Length = "0x38")]
		[Token(Token = "0x60024CD")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000522")]
	public virtual Type BaseType
	{
		[Address(RVA = "0x11F7CB8", Offset = "0x11F7CB8", Length = "0x38")]
		[Token(Token = "0x60024CE")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000523")]
	public virtual string FullName
	{
		[Address(RVA = "0x11F7CF0", Offset = "0x11F7CF0", Length = "0x38")]
		[Token(Token = "0x60024CF")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000524")]
	public virtual Module Module
	{
		[Address(RVA = "0x11F7D28", Offset = "0x11F7D28", Length = "0x38")]
		[Token(Token = "0x60024D0")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000525")]
	public virtual string Name
	{
		[Address(RVA = "0x11F7D60", Offset = "0x11F7D60", Length = "0x38")]
		[Token(Token = "0x60024D1")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000526")]
	public virtual string Namespace
	{
		[Address(RVA = "0x11F7D98", Offset = "0x11F7D98", Length = "0x38")]
		[Token(Token = "0x60024D2")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000527")]
	public virtual Type UnderlyingSystemType
	{
		[Address(RVA = "0x11F7DD0", Offset = "0x11F7DD0", Length = "0x38")]
		[Token(Token = "0x60024D3")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x11F7C48", Offset = "0x11F7C48", Length = "0x38")]
	[Token(Token = "0x60024CC")]
	public virtual Assembly get_Assembly() { }

	[Address(RVA = "0x11F7C80", Offset = "0x11F7C80", Length = "0x38")]
	[Token(Token = "0x60024CD")]
	public virtual string get_AssemblyQualifiedName() { }

	[Address(RVA = "0x11F7CB8", Offset = "0x11F7CB8", Length = "0x38")]
	[Token(Token = "0x60024CE")]
	public virtual Type get_BaseType() { }

	[Address(RVA = "0x11F7CF0", Offset = "0x11F7CF0", Length = "0x38")]
	[Token(Token = "0x60024CF")]
	public virtual string get_FullName() { }

	[Address(RVA = "0x11F7D28", Offset = "0x11F7D28", Length = "0x38")]
	[Token(Token = "0x60024D0")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11F7D60", Offset = "0x11F7D60", Length = "0x38")]
	[Token(Token = "0x60024D1")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F7D98", Offset = "0x11F7D98", Length = "0x38")]
	[Token(Token = "0x60024D2")]
	public virtual string get_Namespace() { }

	[Address(RVA = "0x11F7DD0", Offset = "0x11F7DD0", Length = "0x38")]
	[Token(Token = "0x60024D3")]
	public virtual Type get_UnderlyingSystemType() { }

	[Address(RVA = "0x11F7E08", Offset = "0x11F7E08", Length = "0x38")]
	[Token(Token = "0x60024D4")]
	protected virtual TypeAttributes GetAttributeFlagsImpl() { }

	[Address(RVA = "0x11F7E40", Offset = "0x11F7E40", Length = "0x38")]
	[Token(Token = "0x60024D5")]
	protected virtual ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11F7E78", Offset = "0x11F7E78", Length = "0x38")]
	[ComVisible(True)]
	[Token(Token = "0x60024D6")]
	public virtual ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F7EB0", Offset = "0x11F7EB0", Length = "0x38")]
	[Token(Token = "0x60024D7")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F7EE8", Offset = "0x11F7EE8", Length = "0x38")]
	[Token(Token = "0x60024D8")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F7F20", Offset = "0x11F7F20", Length = "0x38")]
	[Token(Token = "0x60024D9")]
	public virtual Type GetElementType() { }

	[Address(RVA = "0x11F7F58", Offset = "0x11F7F58", Length = "0x38")]
	[Token(Token = "0x60024DA")]
	public virtual EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F7F90", Offset = "0x11F7F90", Length = "0x38")]
	[Token(Token = "0x60024DB")]
	public virtual FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F7FC8", Offset = "0x11F7FC8", Length = "0x38")]
	[Token(Token = "0x60024DC")]
	public virtual FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F8000", Offset = "0x11F8000", Length = "0x38")]
	[Token(Token = "0x60024DD")]
	public virtual Type[] GetInterfaces() { }

	[Address(RVA = "0x11F8038", Offset = "0x11F8038", Length = "0x38")]
	[Token(Token = "0x60024DE")]
	public virtual MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F8070", Offset = "0x11F8070", Length = "0x38")]
	[Token(Token = "0x60024DF")]
	protected virtual MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11F80A8", Offset = "0x11F80A8", Length = "0x38")]
	[Token(Token = "0x60024E0")]
	public virtual MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F80E0", Offset = "0x11F80E0", Length = "0x38")]
	[Token(Token = "0x60024E1")]
	public virtual Type GetNestedType(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F8118", Offset = "0x11F8118", Length = "0x38")]
	[Token(Token = "0x60024E2")]
	public virtual PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F8150", Offset = "0x11F8150", Length = "0x38")]
	[Token(Token = "0x60024E3")]
	protected virtual PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11F8188", Offset = "0x11F8188", Length = "0x38")]
	[Token(Token = "0x60024E4")]
	protected virtual bool HasElementTypeImpl() { }

	[Address(RVA = "0x11F81C0", Offset = "0x11F81C0", Length = "0x38")]
	[Token(Token = "0x60024E5")]
	public virtual object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, Object[] args, ParameterModifier[] modifiers, CultureInfo culture, String[] namedParameters) { }

	[Address(RVA = "0x11F81F8", Offset = "0x11F81F8", Length = "0x38")]
	[Token(Token = "0x60024E6")]
	protected virtual bool IsArrayImpl() { }

	[Address(RVA = "0x11F8230", Offset = "0x11F8230", Length = "0x38")]
	[Token(Token = "0x60024E7")]
	protected virtual bool IsByRefImpl() { }

	[Address(RVA = "0x11F8268", Offset = "0x11F8268", Length = "0x38")]
	[Token(Token = "0x60024E8")]
	protected virtual bool IsCOMObjectImpl() { }

	[Address(RVA = "0x11F82A0", Offset = "0x11F82A0", Length = "0x38")]
	[Token(Token = "0x60024E9")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F82D8", Offset = "0x11F82D8", Length = "0x38")]
	[Token(Token = "0x60024EA")]
	protected virtual bool IsPointerImpl() { }

	[Address(RVA = "0x11F8310", Offset = "0x11F8310", Length = "0x38")]
	[Token(Token = "0x60024EB")]
	protected virtual bool IsPrimitiveImpl() { }

}

