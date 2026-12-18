namespace System.Reflection;

[Token(Token = "0x20004D1")]
internal abstract class SignatureType : Type
{

	[Token(Token = "0x17000486")]
	public virtual Assembly Assembly
	{
		[Address(RVA = "0x11E807C", Offset = "0x11E807C", Length = "0x4C")]
		[Token(Token = "0x6002267")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000485")]
	public virtual string AssemblyQualifiedName
	{
		[Address(RVA = "0x11E8074", Offset = "0x11E8074", Length = "0x8")]
		[Token(Token = "0x6002265")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000489")]
	public virtual Type BaseType
	{
		[Address(RVA = "0x11E8160", Offset = "0x11E8160", Length = "0x4C")]
		[Token(Token = "0x600226A")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700047C")]
	public abstract bool ContainsGenericParameters
	{
		[Token(Token = "0x6002253")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700048E")]
	public virtual IEnumerable<CustomAttributeData> CustomAttributes
	{
		[Address(RVA = "0x11E8BC4", Offset = "0x11E8BC4", Length = "0x4C")]
		[Token(Token = "0x600228D")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700048C")]
	public virtual MethodBase DeclaringMethod
	{
		[Address(RVA = "0x11E82DC", Offset = "0x11E82DC", Length = "0x4C")]
		[Token(Token = "0x600226F")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700048B")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x11E8290", Offset = "0x11E8290", Length = "0x4C")]
		[Token(Token = "0x600226E")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000480")]
	internal abstract SignatureType ElementType
	{
		[Token(Token = "0x6002260")]
		internal get { } //Length: 0
	}

	[Token(Token = "0x17000484")]
	public virtual string FullName
	{
		[Address(RVA = "0x11E806C", Offset = "0x11E806C", Length = "0x8")]
		[Token(Token = "0x6002264")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700048D")]
	public virtual GenericParameterAttributes GenericParameterAttributes
	{
		[Address(RVA = "0x11E8374", Offset = "0x11E8374", Length = "0x4C")]
		[Token(Token = "0x6002271")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700047F")]
	public abstract int GenericParameterPosition
	{
		[Token(Token = "0x600225F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700047E")]
	public abstract Type[] GenericTypeArguments
	{
		[Token(Token = "0x600225D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000479")]
	public abstract bool IsConstructedGenericType
	{
		[Token(Token = "0x6002250")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700048F")]
	public virtual bool IsEnum
	{
		[Address(RVA = "0x11E8C5C", Offset = "0x11E8C5C", Length = "0x4C")]
		[Token(Token = "0x600228F")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700047B")]
	public abstract bool IsGenericMethodParameter
	{
		[Token(Token = "0x6002252")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700047A")]
	public abstract bool IsGenericParameter
	{
		[Token(Token = "0x6002251")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000477")]
	public virtual bool IsGenericType
	{
		[Address(RVA = "0x11E7E0C", Offset = "0x11E7E0C", Length = "0x40")]
		[Token(Token = "0x600224E")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000478")]
	public abstract bool IsGenericTypeDefinition
	{
		[Token(Token = "0x600224F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000490")]
	public virtual bool IsSerializable
	{
		[Address(RVA = "0x11E8D8C", Offset = "0x11E8D8C", Length = "0x4C")]
		[Token(Token = "0x6002293")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000474")]
	public virtual bool IsSignatureType
	{
		[Address(RVA = "0x11E7E04", Offset = "0x11E7E04", Length = "0x8")]
		[Token(Token = "0x6002247")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000475")]
	public abstract bool IsSZArray
	{
		[Token(Token = "0x600224A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000476")]
	public abstract bool IsVariableBoundArray
	{
		[Token(Token = "0x600224B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700047D")]
	public virtual MemberTypes MemberType
	{
		[Address(RVA = "0x11E7E4C", Offset = "0x11E7E4C", Length = "0x8")]
		[Token(Token = "0x6002254")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700048A")]
	public virtual int MetadataToken
	{
		[Address(RVA = "0x11E8244", Offset = "0x11E8244", Length = "0x4C")]
		[Token(Token = "0x600226D")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000487")]
	public virtual Module Module
	{
		[Address(RVA = "0x11E80C8", Offset = "0x11E80C8", Length = "0x4C")]
		[Token(Token = "0x6002268")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000482")]
	public abstract string Name
	{
		[Token(Token = "0x6002262")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000483")]
	public abstract string Namespace
	{
		[Token(Token = "0x6002263")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000488")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x11E8114", Offset = "0x11E8114", Length = "0x4C")]
		[Token(Token = "0x6002269")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000491")]
	public virtual RuntimeTypeHandle TypeHandle
	{
		[Address(RVA = "0x11E8E70", Offset = "0x11E8E70", Length = "0x4C")]
		[Token(Token = "0x6002296")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000481")]
	public virtual Type UnderlyingSystemType
	{
		[Address(RVA = "0x11E8068", Offset = "0x11E8068", Length = "0x4")]
		[Token(Token = "0x6002261")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x11E76CC", Offset = "0x11E76CC", Length = "0x34")]
	[Token(Token = "0x6002297")]
	protected SignatureType() { }

	[Address(RVA = "0x11E807C", Offset = "0x11E807C", Length = "0x4C")]
	[Token(Token = "0x6002267")]
	public virtual Assembly get_Assembly() { }

	[Address(RVA = "0x11E8074", Offset = "0x11E8074", Length = "0x8")]
	[Token(Token = "0x6002265")]
	public virtual string get_AssemblyQualifiedName() { }

	[Address(RVA = "0x11E8160", Offset = "0x11E8160", Length = "0x4C")]
	[Token(Token = "0x600226A")]
	public virtual Type get_BaseType() { }

	[Token(Token = "0x6002253")]
	public abstract bool get_ContainsGenericParameters() { }

	[Address(RVA = "0x11E8BC4", Offset = "0x11E8BC4", Length = "0x4C")]
	[Token(Token = "0x600228D")]
	public virtual IEnumerable<CustomAttributeData> get_CustomAttributes() { }

	[Address(RVA = "0x11E82DC", Offset = "0x11E82DC", Length = "0x4C")]
	[Token(Token = "0x600226F")]
	public virtual MethodBase get_DeclaringMethod() { }

	[Address(RVA = "0x11E8290", Offset = "0x11E8290", Length = "0x4C")]
	[Token(Token = "0x600226E")]
	public virtual Type get_DeclaringType() { }

	[Token(Token = "0x6002260")]
	internal abstract SignatureType get_ElementType() { }

	[Address(RVA = "0x11E806C", Offset = "0x11E806C", Length = "0x8")]
	[Token(Token = "0x6002264")]
	public virtual string get_FullName() { }

	[Address(RVA = "0x11E8374", Offset = "0x11E8374", Length = "0x4C")]
	[Token(Token = "0x6002271")]
	public virtual GenericParameterAttributes get_GenericParameterAttributes() { }

	[Token(Token = "0x600225F")]
	public abstract int get_GenericParameterPosition() { }

	[Token(Token = "0x600225D")]
	public abstract Type[] get_GenericTypeArguments() { }

	[Token(Token = "0x6002250")]
	public abstract bool get_IsConstructedGenericType() { }

	[Address(RVA = "0x11E8C5C", Offset = "0x11E8C5C", Length = "0x4C")]
	[Token(Token = "0x600228F")]
	public virtual bool get_IsEnum() { }

	[Token(Token = "0x6002252")]
	public abstract bool get_IsGenericMethodParameter() { }

	[Token(Token = "0x6002251")]
	public abstract bool get_IsGenericParameter() { }

	[Address(RVA = "0x11E7E0C", Offset = "0x11E7E0C", Length = "0x40")]
	[Token(Token = "0x600224E")]
	public virtual bool get_IsGenericType() { }

	[Token(Token = "0x600224F")]
	public abstract bool get_IsGenericTypeDefinition() { }

	[Address(RVA = "0x11E8D8C", Offset = "0x11E8D8C", Length = "0x4C")]
	[Token(Token = "0x6002293")]
	public virtual bool get_IsSerializable() { }

	[Address(RVA = "0x11E7E04", Offset = "0x11E7E04", Length = "0x8")]
	[Token(Token = "0x6002247")]
	public virtual bool get_IsSignatureType() { }

	[Token(Token = "0x600224A")]
	public abstract bool get_IsSZArray() { }

	[Token(Token = "0x600224B")]
	public abstract bool get_IsVariableBoundArray() { }

	[Address(RVA = "0x11E7E4C", Offset = "0x11E7E4C", Length = "0x8")]
	[Token(Token = "0x6002254")]
	public virtual MemberTypes get_MemberType() { }

	[Address(RVA = "0x11E8244", Offset = "0x11E8244", Length = "0x4C")]
	[Token(Token = "0x600226D")]
	public virtual int get_MetadataToken() { }

	[Address(RVA = "0x11E80C8", Offset = "0x11E80C8", Length = "0x4C")]
	[Token(Token = "0x6002268")]
	public virtual Module get_Module() { }

	[Token(Token = "0x6002262")]
	public abstract string get_Name() { }

	[Token(Token = "0x6002263")]
	public abstract string get_Namespace() { }

	[Address(RVA = "0x11E8114", Offset = "0x11E8114", Length = "0x4C")]
	[Token(Token = "0x6002269")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x11E8E70", Offset = "0x11E8E70", Length = "0x4C")]
	[Token(Token = "0x6002296")]
	public virtual RuntimeTypeHandle get_TypeHandle() { }

	[Address(RVA = "0x11E8068", Offset = "0x11E8068", Length = "0x4")]
	[Token(Token = "0x6002261")]
	public virtual Type get_UnderlyingSystemType() { }

	[Token(Token = "0x600225B")]
	public abstract int GetArrayRank() { }

	[Address(RVA = "0x11E8588", Offset = "0x11E8588", Length = "0x4C")]
	[Token(Token = "0x6002278")]
	protected virtual TypeAttributes GetAttributeFlagsImpl() { }

	[Address(RVA = "0x11E8AE0", Offset = "0x11E8AE0", Length = "0x4C")]
	[Token(Token = "0x600228A")]
	protected virtual ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11E85D4", Offset = "0x11E85D4", Length = "0x4C")]
	[Token(Token = "0x6002279")]
	public virtual ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E89B0", Offset = "0x11E89B0", Length = "0x4C")]
	[Token(Token = "0x6002286")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x11E89FC", Offset = "0x11E89FC", Length = "0x4C")]
	[Token(Token = "0x6002287")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11E8A94", Offset = "0x11E8A94", Length = "0x4C")]
	[Token(Token = "0x6002289")]
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	[Address(RVA = "0x11E8058", Offset = "0x11E8058", Length = "0x10")]
	[Token(Token = "0x600225A")]
	public virtual Type GetElementType() { }

	[Address(RVA = "0x11E840C", Offset = "0x11E840C", Length = "0x4C")]
	[Token(Token = "0x6002273")]
	public virtual string GetEnumName(object value) { }

	[Address(RVA = "0x11E8458", Offset = "0x11E8458", Length = "0x4C")]
	[Token(Token = "0x6002274")]
	public virtual String[] GetEnumNames() { }

	[Address(RVA = "0x11E84A4", Offset = "0x11E84A4", Length = "0x4C")]
	[Token(Token = "0x6002275")]
	public virtual Type GetEnumUnderlyingType() { }

	[Address(RVA = "0x11E84F0", Offset = "0x11E84F0", Length = "0x4C")]
	[Token(Token = "0x6002276")]
	public virtual Array GetEnumValues() { }

	[Address(RVA = "0x11E8620", Offset = "0x11E8620", Length = "0x4C")]
	[Token(Token = "0x600227A")]
	public virtual EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E866C", Offset = "0x11E866C", Length = "0x4C")]
	[Token(Token = "0x600227B")]
	public virtual FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E86B8", Offset = "0x11E86B8", Length = "0x4C")]
	[Token(Token = "0x600227C")]
	public virtual FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	[Token(Token = "0x600225E")]
	public abstract Type[] GetGenericArguments() { }

	[Address(RVA = "0x11E8328", Offset = "0x11E8328", Length = "0x4C")]
	[Token(Token = "0x6002270")]
	public virtual Type[] GetGenericParameterConstraints() { }

	[Token(Token = "0x600225C")]
	public abstract Type GetGenericTypeDefinition() { }

	[Address(RVA = "0x11E81AC", Offset = "0x11E81AC", Length = "0x4C")]
	[Token(Token = "0x600226B")]
	public virtual Type[] GetInterfaces() { }

	[Address(RVA = "0x11E8964", Offset = "0x11E8964", Length = "0x4C")]
	[Token(Token = "0x6002285")]
	public virtual MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E8918", Offset = "0x11E8918", Length = "0x4C")]
	[Token(Token = "0x6002284")]
	public virtual MemberInfo[] GetMember(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E8704", Offset = "0x11E8704", Length = "0x4C")]
	[Token(Token = "0x600227D")]
	public virtual MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E8880", Offset = "0x11E8880", Length = "0x4C")]
	[Token(Token = "0x6002282")]
	protected virtual MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11E8750", Offset = "0x11E8750", Length = "0x4C")]
	[Token(Token = "0x600227E")]
	public virtual MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E879C", Offset = "0x11E879C", Length = "0x4C")]
	[Token(Token = "0x600227F")]
	public virtual Type GetNestedType(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E87E8", Offset = "0x11E87E8", Length = "0x4C")]
	[Token(Token = "0x6002280")]
	public virtual PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	[Address(RVA = "0x11E88CC", Offset = "0x11E88CC", Length = "0x4C")]
	[Token(Token = "0x6002283")]
	protected virtual PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x11E853C", Offset = "0x11E853C", Length = "0x4C")]
	[Token(Token = "0x6002277")]
	protected virtual TypeCode GetTypeCodeImpl() { }

	[Token(Token = "0x6002248")]
	protected abstract bool HasElementTypeImpl() { }

	[Address(RVA = "0x11E8834", Offset = "0x11E8834", Length = "0x4C")]
	[Token(Token = "0x6002281")]
	public virtual object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, Object[] args, ParameterModifier[] modifiers, CultureInfo culture, String[] namedParameters) { }

	[Token(Token = "0x6002249")]
	protected abstract bool IsArrayImpl() { }

	[Address(RVA = "0x11E81F8", Offset = "0x11E81F8", Length = "0x4C")]
	[Token(Token = "0x600226C")]
	public virtual bool IsAssignableFrom(Type c) { }

	[Token(Token = "0x600224C")]
	protected abstract bool IsByRefImpl() { }

	[Address(RVA = "0x11E8B2C", Offset = "0x11E8B2C", Length = "0x4C")]
	[Token(Token = "0x600228B")]
	protected virtual bool IsCOMObjectImpl() { }

	[Address(RVA = "0x11E8C10", Offset = "0x11E8C10", Length = "0x4C")]
	[Token(Token = "0x600228E")]
	protected virtual bool IsContextfulImpl() { }

	[Address(RVA = "0x11E8A48", Offset = "0x11E8A48", Length = "0x4C")]
	[Token(Token = "0x6002288")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x11E83C0", Offset = "0x11E83C0", Length = "0x4C")]
	[Token(Token = "0x6002272")]
	public virtual bool IsEnumDefined(object value) { }

	[Address(RVA = "0x11E8CA8", Offset = "0x11E8CA8", Length = "0x4C")]
	[Token(Token = "0x6002290")]
	public virtual bool IsEquivalentTo(Type other) { }

	[Address(RVA = "0x11E8CF4", Offset = "0x11E8CF4", Length = "0x4C")]
	[Token(Token = "0x6002291")]
	public virtual bool IsInstanceOfType(object o) { }

	[Address(RVA = "0x11E8D40", Offset = "0x11E8D40", Length = "0x4C")]
	[Token(Token = "0x6002292")]
	protected virtual bool IsMarshalByRefImpl() { }

	[Token(Token = "0x600224D")]
	protected abstract bool IsPointerImpl() { }

	[Address(RVA = "0x11E8B78", Offset = "0x11E8B78", Length = "0x4C")]
	[Token(Token = "0x600228C")]
	protected virtual bool IsPrimitiveImpl() { }

	[Address(RVA = "0x11E8DD8", Offset = "0x11E8DD8", Length = "0x4C")]
	[Token(Token = "0x6002294")]
	public virtual bool IsSubclassOf(Type c) { }

	[Address(RVA = "0x11E8E24", Offset = "0x11E8E24", Length = "0x4C")]
	[Token(Token = "0x6002295")]
	protected virtual bool IsValueTypeImpl() { }

	[Address(RVA = "0x11E7EB8", Offset = "0x11E7EB8", Length = "0xA4")]
	[Token(Token = "0x6002256")]
	public virtual Type MakeArrayType(int rank) { }

	[Address(RVA = "0x11E7E54", Offset = "0x11E7E54", Length = "0x64")]
	[Token(Token = "0x6002255")]
	public virtual Type MakeArrayType() { }

	[Address(RVA = "0x11E7F5C", Offset = "0x11E7F5C", Length = "0x58")]
	[Token(Token = "0x6002257")]
	public virtual Type MakeByRefType() { }

	[Address(RVA = "0x11E800C", Offset = "0x11E800C", Length = "0x4C")]
	[Token(Token = "0x6002259")]
	public virtual Type MakeGenericType(Type[] typeArguments) { }

	[Address(RVA = "0x11E7FB4", Offset = "0x11E7FB4", Length = "0x58")]
	[Token(Token = "0x6002258")]
	public virtual Type MakePointerType() { }

	[Token(Token = "0x6002266")]
	public abstract string ToString() { }

}

