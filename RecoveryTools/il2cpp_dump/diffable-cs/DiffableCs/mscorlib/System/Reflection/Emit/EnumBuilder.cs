namespace System.Reflection.Emit;

[Token(Token = "0x20004FC")]
public sealed class EnumBuilder : TypeInfo
{

	[Token(Token = "0x170004FF")]
	public virtual Assembly Assembly
	{
		[Address(RVA = "0x11F6810", Offset = "0x11F6810", Length = "0x38")]
		[Token(Token = "0x6002467")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000500")]
	public virtual string AssemblyQualifiedName
	{
		[Address(RVA = "0x11F6848", Offset = "0x11F6848", Length = "0x38")]
		[Token(Token = "0x6002468")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000501")]
	public virtual Type BaseType
	{
		[Address(RVA = "0x11F6880", Offset = "0x11F6880", Length = "0x38")]
		[Token(Token = "0x6002469")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000502")]
	public virtual string FullName
	{
		[Address(RVA = "0x11F68B8", Offset = "0x11F68B8", Length = "0x38")]
		[Token(Token = "0x600246A")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000503")]
	public virtual Module Module
	{
		[Address(RVA = "0x11F68F0", Offset = "0x11F68F0", Length = "0x38")]
		[Token(Token = "0x600246B")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000504")]
	public virtual string Name
	{
		[Address(RVA = "0x11F6928", Offset = "0x11F6928", Length = "0x38")]
		[Token(Token = "0x600246C")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000505")]
	public virtual string Namespace
	{
		[Address(RVA = "0x11F6960", Offset = "0x11F6960", Length = "0x38")]
		[Token(Token = "0x600246D")]
		 get { } //Length: 56
	}

	[Token(Token = "0x17000506")]
	public virtual Type UnderlyingSystemType
	{
		[Address(RVA = "0x11F6998", Offset = "0x11F6998", Length = "0x38")]
		[Token(Token = "0x600246E")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x11F6810", Offset = "0x11F6810", Length = "0x38")]
	[Token(Token = "0x6002467")]
	public virtual Assembly get_Assembly() { }

	[Address(RVA = "0x11F6848", Offset = "0x11F6848", Length = "0x38")]
	[Token(Token = "0x6002468")]
	public virtual string get_AssemblyQualifiedName() { }

	[Address(RVA = "0x11F6880", Offset = "0x11F6880", Length = "0x38")]
	[Token(Token = "0x6002469")]
	public virtual Type get_BaseType() { }

	[Address(RVA = "0x11F68B8", Offset = "0x11F68B8", Length = "0x38")]
	[Token(Token = "0x600246A")]
	public virtual string get_FullName() { }

	[Address(RVA = "0x11F68F0", Offset = "0x11F68F0", Length = "0x38")]
	[Token(Token = "0x600246B")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x11F6928", Offset = "0x11F6928", Length = "0x38")]
	[Token(Token = "0x600246C")]
	public virtual string get_Name() { }

	[Address(RVA = "0x11F6960", Offset = "0x11F6960", Length = "0x38")]
	[Token(Token = "0x600246D")]
	public virtual string get_Namespace() { }

	[Address(RVA = "0x11F6998", Offset = "0x11F6998", Length = "0x38")]
	[Token(Token = "0x600246E")]
	public virtual Type get_UnderlyingSystemType() { }

	[Address(RVA = "0x11F69D0", Offset = "0x11F69D0", Length = "0x38")]
	[Token(Token = "0x600246F")]
	protected virtual TypeAttributes GetAttributeFlagsImpl() { }

	[Address(RVA = "0x11F6A08", Offset = "0x11F6A08", Length = "0x38")]
	[Token(Token = "0x6002470")]
	protected virtual ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11F6A40", Offset = "0x11F6A40", Length = "0x38")]
	[ComVisible(True)]
	[Token(Token = "0x6002471")]
	public virtual ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F6A78", Offset = "0x11F6A78", Length = "0x38")]
	[Token(Token = "0x6002472")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11F6AB0", Offset = "0x11F6AB0", Length = "0x38")]
	[Token(Token = "0x6002473")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F6AE8", Offset = "0x11F6AE8", Length = "0x38")]
	[Token(Token = "0x6002474")]
	public virtual Type GetElementType() { }

	[Address(RVA = "0x11F6B20", Offset = "0x11F6B20", Length = "0x38")]
	[Token(Token = "0x6002475")]
	public virtual EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F6B58", Offset = "0x11F6B58", Length = "0x38")]
	[Token(Token = "0x6002476")]
	public virtual FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F6B90", Offset = "0x11F6B90", Length = "0x38")]
	[Token(Token = "0x6002477")]
	public virtual FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F6BC8", Offset = "0x11F6BC8", Length = "0x38")]
	[Token(Token = "0x6002478")]
	public virtual Type[] GetInterfaces() { }

	[Address(RVA = "0x11F6C00", Offset = "0x11F6C00", Length = "0x38")]
	[Token(Token = "0x6002479")]
	public virtual MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F6C38", Offset = "0x11F6C38", Length = "0x38")]
	[Token(Token = "0x600247A")]
	protected virtual MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11F6C70", Offset = "0x11F6C70", Length = "0x38")]
	[Token(Token = "0x600247B")]
	public virtual MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F6CA8", Offset = "0x11F6CA8", Length = "0x38")]
	[Token(Token = "0x600247C")]
	public virtual Type GetNestedType(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F6CE0", Offset = "0x11F6CE0", Length = "0x38")]
	[Token(Token = "0x600247D")]
	public virtual PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11F6D18", Offset = "0x11F6D18", Length = "0x38")]
	[Token(Token = "0x600247E")]
	protected virtual PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11F6D50", Offset = "0x11F6D50", Length = "0x38")]
	[Token(Token = "0x600247F")]
	protected virtual bool HasElementTypeImpl() { }

	[Address(RVA = "0x11F6D88", Offset = "0x11F6D88", Length = "0x38")]
	[Token(Token = "0x6002480")]
	public virtual object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, Object[] args, ParameterModifier[] modifiers, CultureInfo culture, String[] namedParameters) { }

	[Address(RVA = "0x11F6DC0", Offset = "0x11F6DC0", Length = "0x38")]
	[Token(Token = "0x6002481")]
	protected virtual bool IsArrayImpl() { }

	[Address(RVA = "0x11F6DF8", Offset = "0x11F6DF8", Length = "0x38")]
	[Token(Token = "0x6002482")]
	protected virtual bool IsByRefImpl() { }

	[Address(RVA = "0x11F6E30", Offset = "0x11F6E30", Length = "0x38")]
	[Token(Token = "0x6002483")]
	protected virtual bool IsCOMObjectImpl() { }

	[Address(RVA = "0x11F6E68", Offset = "0x11F6E68", Length = "0x38")]
	[Token(Token = "0x6002484")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11F6EA0", Offset = "0x11F6EA0", Length = "0x38")]
	[Token(Token = "0x6002485")]
	protected virtual bool IsPointerImpl() { }

	[Address(RVA = "0x11F6ED8", Offset = "0x11F6ED8", Length = "0x38")]
	[Token(Token = "0x6002486")]
	protected virtual bool IsPrimitiveImpl() { }

}

