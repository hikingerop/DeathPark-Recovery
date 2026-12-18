namespace System.Reflection;

[Token(Token = "0x20004D7")]
public class TypeDelegator : TypeInfo
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001327")]
	protected Type typeImpl; //Field offset: 0x18

	[Token(Token = "0x17000494")]
	public virtual Assembly Assembly
	{
		[Address(RVA = "0x11E9C30", Offset = "0x11E9C30", Length = "0x20")]
		[Token(Token = "0x60022AF")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000499")]
	public virtual string AssemblyQualifiedName
	{
		[Address(RVA = "0x11E9CCC", Offset = "0x11E9CCC", Length = "0x20")]
		[Token(Token = "0x60022B4")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700049A")]
	public virtual Type BaseType
	{
		[Address(RVA = "0x11E9CEC", Offset = "0x11E9CEC", Length = "0x20")]
		[Token(Token = "0x60022B5")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000497")]
	public virtual string FullName
	{
		[Address(RVA = "0x11E9C8C", Offset = "0x11E9C8C", Length = "0x20")]
		[Token(Token = "0x60022B2")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700049E")]
	public virtual bool IsCollectible
	{
		[Address(RVA = "0x11EA064", Offset = "0x11EA064", Length = "0x20")]
		[Token(Token = "0x60022CD")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700049D")]
	public virtual bool IsConstructedGenericType
	{
		[Address(RVA = "0x11EA044", Offset = "0x11EA044", Length = "0x20")]
		[Token(Token = "0x60022CC")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700049C")]
	public virtual bool IsGenericMethodParameter
	{
		[Address(RVA = "0x11E9FDC", Offset = "0x11E9FDC", Length = "0x20")]
		[Token(Token = "0x60022C8")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700049B")]
	public virtual bool IsSZArray
	{
		[Address(RVA = "0x11E9F74", Offset = "0x11E9F74", Length = "0x20")]
		[Token(Token = "0x60022C4")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000492")]
	public virtual int MetadataToken
	{
		[Address(RVA = "0x11E9BC4", Offset = "0x11E9BC4", Length = "0x20")]
		[Token(Token = "0x60022AC")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000493")]
	public virtual Module Module
	{
		[Address(RVA = "0x11E9C10", Offset = "0x11E9C10", Length = "0x20")]
		[Token(Token = "0x60022AE")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000496")]
	public virtual string Name
	{
		[Address(RVA = "0x11E9C70", Offset = "0x11E9C70", Length = "0x1C")]
		[Token(Token = "0x60022B1")]
		 get { } //Length: 28
	}

	[Token(Token = "0x17000498")]
	public virtual string Namespace
	{
		[Address(RVA = "0x11E9CAC", Offset = "0x11E9CAC", Length = "0x20")]
		[Token(Token = "0x60022B3")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000495")]
	public virtual RuntimeTypeHandle TypeHandle
	{
		[Address(RVA = "0x11E9C50", Offset = "0x11E9C50", Length = "0x20")]
		[Token(Token = "0x60022B0")]
		 get { } //Length: 32
	}

	[Token(Token = "0x1700049F")]
	public virtual Type UnderlyingSystemType
	{
		[Address(RVA = "0x11EA0BC", Offset = "0x11EA0BC", Length = "0x20")]
		[Token(Token = "0x60022D0")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x11E5074", Offset = "0x11E5074", Length = "0x98")]
	[Token(Token = "0x60022AB")]
	public TypeDelegator(Type delegatingType) { }

	[Address(RVA = "0x11E9C30", Offset = "0x11E9C30", Length = "0x20")]
	[Token(Token = "0x60022AF")]
	public virtual Assembly get_Assembly() { }

	[Address(RVA = "0x11E9CCC", Offset = "0x11E9CCC", Length = "0x20")]
	[Token(Token = "0x60022B4")]
	public virtual string get_AssemblyQualifiedName() { }

	[Address(RVA = "0x11E9CEC", Offset = "0x11E9CEC", Length = "0x20")]
	[Token(Token = "0x60022B5")]
	public virtual Type get_BaseType() { }

	[Address(RVA = "0x11E9C8C", Offset = "0x11E9C8C", Length = "0x20")]
	[Token(Token = "0x60022B2")]
	public virtual string get_FullName() { }

	[Address(RVA = "0x11EA064", Offset = "0x11EA064", Length = "0x20")]
	[Token(Token = "0x60022CD")]
	public virtual bool get_IsCollectible() { }

	[Address(RVA = "0x11EA044", Offset = "0x11EA044", Length = "0x20")]
	[Token(Token = "0x60022CC")]
	public virtual bool get_IsConstructedGenericType() { }

	[Address(RVA = "0x11E9FDC", Offset = "0x11E9FDC", Length = "0x20")]
	[Token(Token = "0x60022C8")]
	public virtual bool get_IsGenericMethodParameter() { }

	[Address(RVA = "0x11E9F74", Offset = "0x11E9F74", Length = "0x20")]
	[Token(Token = "0x60022C4")]
	public virtual bool get_IsSZArray() { }

	[Address(RVA = "0x11E9BC4", Offset = "0x11E9BC4", Length = "0x20")]
	[Token(Token = "0x60022AC")]
	public virtual int get_MetadataToken() { }

	[Address(RVA = "0x11E9C10", Offset = "0x11E9C10", Length = "0x20")]
	[Token(Token = "0x60022AE")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11E9C70", Offset = "0x11E9C70", Length = "0x1C")]
	[Token(Token = "0x60022B1")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11E9CAC", Offset = "0x11E9CAC", Length = "0x20")]
	[Token(Token = "0x60022B3")]
	public virtual string get_Namespace() { }

	[Address(RVA = "0x11E9C50", Offset = "0x11E9C50", Length = "0x20")]
	[Token(Token = "0x60022B0")]
	public virtual RuntimeTypeHandle get_TypeHandle() { }

	[Address(RVA = "0x11EA0BC", Offset = "0x11EA0BC", Length = "0x20")]
	[Token(Token = "0x60022D0")]
	public virtual Type get_UnderlyingSystemType() { }

	[Address(RVA = "0x11E9F5C", Offset = "0x11E9F5C", Length = "0x18")]
	[Token(Token = "0x60022C3")]
	protected virtual TypeAttributes GetAttributeFlagsImpl() { }

	[Address(RVA = "0x11E9D0C", Offset = "0x11E9D0C", Length = "0x18")]
	[Token(Token = "0x60022B6")]
	protected virtual ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11E9D24", Offset = "0x11E9D24", Length = "0x20")]
	[ComVisible(True)]
	[Token(Token = "0x60022B7")]
	public virtual ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11EA0DC", Offset = "0x11EA0DC", Length = "0x24")]
	[Token(Token = "0x60022D1")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11EA100", Offset = "0x11EA100", Length = "0x24")]
	[Token(Token = "0x60022D2")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11EA084", Offset = "0x11EA084", Length = "0x20")]
	[Token(Token = "0x60022CE")]
	public virtual Type GetElementType() { }

	[Address(RVA = "0x11E9DF4", Offset = "0x11E9DF4", Length = "0x20")]
	[Token(Token = "0x60022BD")]
	public virtual EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E9D94", Offset = "0x11E9D94", Length = "0x20")]
	[Token(Token = "0x60022BA")]
	public virtual FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E9DB4", Offset = "0x11E9DB4", Length = "0x20")]
	[Token(Token = "0x60022BB")]
	public virtual FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E9DD4", Offset = "0x11E9DD4", Length = "0x20")]
	[Token(Token = "0x60022BC")]
	public virtual Type[] GetInterfaces() { }

	[Address(RVA = "0x11E9F1C", Offset = "0x11E9F1C", Length = "0x20")]
	[Token(Token = "0x60022C1")]
	public virtual MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E9F3C", Offset = "0x11E9F3C", Length = "0x20")]
	[Token(Token = "0x60022C2")]
	public virtual MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E9D44", Offset = "0x11E9D44", Length = "0x30")]
	[Token(Token = "0x60022B8")]
	protected virtual MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11E9D74", Offset = "0x11E9D74", Length = "0x20")]
	[Token(Token = "0x60022B9")]
	public virtual MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E9EFC", Offset = "0x11E9EFC", Length = "0x20")]
	[Token(Token = "0x60022C0")]
	public virtual Type GetNestedType(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E9EDC", Offset = "0x11E9EDC", Length = "0x20")]
	[Token(Token = "0x60022BF")]
	public virtual PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E9E14", Offset = "0x11E9E14", Length = "0xC8")]
	[Token(Token = "0x60022BE")]
	protected virtual PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11EA0A4", Offset = "0x11EA0A4", Length = "0x18")]
	[Token(Token = "0x60022CF")]
	protected virtual bool HasElementTypeImpl() { }

	[Address(RVA = "0x11E9BE4", Offset = "0x11E9BE4", Length = "0x2C")]
	[Token(Token = "0x60022AD")]
	public virtual object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, Object[] args, ParameterModifier[] modifiers, CultureInfo culture, String[] namedParameters) { }

	[Address(RVA = "0x11E9F94", Offset = "0x11E9F94", Length = "0x18")]
	[Token(Token = "0x60022C5")]
	protected virtual bool IsArrayImpl() { }

	[Address(RVA = "0x11E9FC4", Offset = "0x11E9FC4", Length = "0x18")]
	[Token(Token = "0x60022C7")]
	protected virtual bool IsByRefImpl() { }

	[Address(RVA = "0x11EA02C", Offset = "0x11EA02C", Length = "0x18")]
	[Token(Token = "0x60022CB")]
	protected virtual bool IsCOMObjectImpl() { }

	[Address(RVA = "0x11EA124", Offset = "0x11EA124", Length = "0x20")]
	[Token(Token = "0x60022D3")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11E9FFC", Offset = "0x11E9FFC", Length = "0x18")]
	[Token(Token = "0x60022C9")]
	protected virtual bool IsPointerImpl() { }

	[Address(RVA = "0x11E9FAC", Offset = "0x11E9FAC", Length = "0x18")]
	[Token(Token = "0x60022C6")]
	protected virtual bool IsPrimitiveImpl() { }

	[Address(RVA = "0x11EA014", Offset = "0x11EA014", Length = "0x18")]
	[Token(Token = "0x60022CA")]
	protected virtual bool IsValueTypeImpl() { }

}

