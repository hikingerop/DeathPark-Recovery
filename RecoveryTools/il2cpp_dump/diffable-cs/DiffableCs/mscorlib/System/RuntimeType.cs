namespace System;

[Token(Token = "0x2000165")]
internal class RuntimeType : TypeInfo, ISerializable, ICloneable
{
	[DefaultMember("Item")]
	[Token(Token = "0x2000167")]
	private struct ListBuilder
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000542")]
		private T[] _items; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000543")]
		private T _item; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000544")]
		private int _count; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000545")]
		private int _capacity; //Field offset: 0x0

		[Token(Token = "0x1700013D")]
		public int Count
		{
			[Address(RVA = "0x1011098", Offset = "0x1011098", Length = "0x8")]
			[Token(Token = "0x6000E54")]
			 get { } //Length: 8
		}

		[Token(Token = "0x1700013C")]
		public T Item
		{
			[Address(RVA = "0x1010EC4", Offset = "0x1010EC4", Length = "0x34")]
			[Token(Token = "0x6000E51")]
			 get { } //Length: 52
		}

		[Address(RVA = "0x1010EB8", Offset = "0x1010EB8", Length = "0xC")]
		[Token(Token = "0x6000E50")]
		public ListBuilder`1(int capacity) { }

		[Address(RVA = "0x10110A0", Offset = "0x10110A0", Length = "0x108")]
		[Token(Token = "0x6000E55")]
		public void Add(T item) { }

		[Address(RVA = "0x1011004", Offset = "0x1011004", Length = "0x94")]
		[Token(Token = "0x6000E53")]
		public void CopyTo(Object[] array, int index) { }

		[Address(RVA = "0x1011098", Offset = "0x1011098", Length = "0x8")]
		[Token(Token = "0x6000E54")]
		public int get_Count() { }

		[Address(RVA = "0x1010EC4", Offset = "0x1010EC4", Length = "0x34")]
		[Token(Token = "0x6000E51")]
		public T get_Item(int index) { }

		[Address(RVA = "0x1010EF8", Offset = "0x1010EF8", Length = "0x10C")]
		[Token(Token = "0x6000E52")]
		public T[] ToArray() { }

	}

	[Token(Token = "0x2000166")]
	public enum MemberListType
	{
		All = 0,
		CaseSensitive = 1,
		CaseInsensitive = 2,
		HandleToInfo = 3,
	}

	[Token(Token = "0x4000528")]
	internal static readonly RuntimeType ValueType; //Field offset: 0x0
	[Token(Token = "0x4000537")]
	private const BindingFlags ClassicBindingMask = 61696; //Field offset: 0x0
	[Token(Token = "0x4000536")]
	private const BindingFlags BinderNonFieldGetSet = 16773888; //Field offset: 0x0
	[Token(Token = "0x4000535")]
	private const BindingFlags BinderSetInvokeField = 2304; //Field offset: 0x0
	[Token(Token = "0x4000534")]
	private const BindingFlags BinderGetSetField = 3072; //Field offset: 0x0
	[Token(Token = "0x4000533")]
	private const BindingFlags BinderSetInvokeProperty = 8448; //Field offset: 0x0
	[Token(Token = "0x4000531")]
	private const BindingFlags BinderNonCreateInstance = 15616; //Field offset: 0x0
	[Token(Token = "0x4000530")]
	private const BindingFlags InvocationMask = 65280; //Field offset: 0x0
	[Token(Token = "0x4000532")]
	private const BindingFlags BinderGetSetProperty = 12288; //Field offset: 0x0
	[Token(Token = "0x400052F")]
	private const BindingFlags MemberBindingMask = 255; //Field offset: 0x0
	[Token(Token = "0x400053C")]
	private const int GenericParameterCountAny = -1; //Field offset: 0x0
	[Token(Token = "0x4000529")]
	internal static readonly RuntimeType EnumType; //Field offset: 0x8
	[Token(Token = "0x400052A")]
	private static readonly RuntimeType ObjectType; //Field offset: 0x10
	[Token(Token = "0x400052B")]
	private static readonly RuntimeType StringType; //Field offset: 0x18
	[Token(Token = "0x400052C")]
	private static readonly RuntimeType DelegateType; //Field offset: 0x20
	[Token(Token = "0x400052D")]
	private static Type[] s_SICtorParamTypes; //Field offset: 0x28
	[Token(Token = "0x400052E")]
	internal static Func<Type, Type[], Type> MakeTypeBuilderInstantiation; //Field offset: 0x30
	[Token(Token = "0x4000538")]
	private static RuntimeType s_typedRef; //Field offset: 0x38
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000539")]
	private MonoTypeInfo type_info; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400053A")]
	internal object GenericCache; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400053B")]
	private RuntimeConstructorInfo m_serializationCtor; //Field offset: 0x28

	[Token(Token = "0x17000125")]
	public virtual Assembly Assembly
	{
		[Address(RVA = "0x12D3518", Offset = "0x12D3518", Length = "0x8")]
		[Token(Token = "0x6000DE3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000136")]
	public virtual string AssemblyQualifiedName
	{
		[Address(RVA = "0x12D7C5C", Offset = "0x12D7C5C", Length = "0xC")]
		[Token(Token = "0x6000E44")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000127")]
	public virtual Type BaseType
	{
		[Address(RVA = "0x12D36D4", Offset = "0x12D36D4", Length = "0x4")]
		[Token(Token = "0x6000DE9")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000134")]
	public virtual bool ContainsGenericParameters
	{
		[Address(RVA = "0x12D78C4", Offset = "0x12D78C4", Length = "0x108")]
		[Token(Token = "0x6000E29")]
		 get { } //Length: 264
	}

	[Token(Token = "0x17000135")]
	public virtual MethodBase DeclaringMethod
	{
		[Address(RVA = "0x12D7C48", Offset = "0x12D7C48", Length = "0x4")]
		[Token(Token = "0x6000E38")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000137")]
	public virtual Type DeclaringType
	{
		[Address(RVA = "0x12D7C68", Offset = "0x12D7C68", Length = "0x4")]
		[Token(Token = "0x6000E45")]
		 get { } //Length: 4
	}

	[Token(Token = "0x1700013A")]
	public virtual string FullName
	{
		[Address(RVA = "0x12D7D1C", Offset = "0x12D7D1C", Length = "0xC8")]
		[Token(Token = "0x6000E49")]
		 get { } //Length: 200
	}

	[Token(Token = "0x1700012A")]
	public virtual GenericParameterAttributes GenericParameterAttributes
	{
		[Address(RVA = "0x12D3A3C", Offset = "0x12D3A3C", Length = "0x80")]
		[Token(Token = "0x6000DF5")]
		 get { } //Length: 128
	}

	[Token(Token = "0x1700012E")]
	public virtual int GenericParameterPosition
	{
		[Address(RVA = "0x12D4B6C", Offset = "0x12D4B6C", Length = "0x80")]
		[Token(Token = "0x6000E04")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000130")]
	public virtual bool IsConstructedGenericType
	{
		[Address(RVA = "0x12D4C7C", Offset = "0x12D4C7C", Length = "0x48")]
		[Token(Token = "0x6000E07")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000129")]
	public virtual bool IsEnum
	{
		[Address(RVA = "0x12D39C0", Offset = "0x12D39C0", Length = "0x74")]
		[Token(Token = "0x6000DF3")]
		 get { } //Length: 116
	}

	[Token(Token = "0x1700012D")]
	public virtual bool IsGenericParameter
	{
		[Address(RVA = "0x12D4B64", Offset = "0x12D4B64", Length = "0x8")]
		[Token(Token = "0x6000E03")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012F")]
	public virtual bool IsGenericType
	{
		[Address(RVA = "0x12D4C74", Offset = "0x12D4C74", Length = "0x8")]
		[Token(Token = "0x6000E06")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012C")]
	public virtual bool IsGenericTypeDefinition
	{
		[Address(RVA = "0x12D4B5C", Offset = "0x12D4B5C", Length = "0x8")]
		[Token(Token = "0x6000E02")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700012B")]
	internal virtual bool IsSzArray
	{
		[Address(RVA = "0x12D3B00", Offset = "0x12D3B00", Length = "0x8")]
		[Token(Token = "0x6000DF6")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700013B")]
	public virtual bool IsSZArray
	{
		[Address(RVA = "0x12D7DE4", Offset = "0x12D7DE4", Length = "0x58")]
		[Token(Token = "0x6000E4A")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000131")]
	public virtual MemberTypes MemberType
	{
		[Address(RVA = "0x12D6484", Offset = "0x12D6484", Length = "0x44")]
		[Token(Token = "0x6000E13")]
		 get { } //Length: 68
	}

	[Token(Token = "0x17000133")]
	public virtual int MetadataToken
	{
		[Address(RVA = "0x12D64D4", Offset = "0x12D64D4", Length = "0x8")]
		[Token(Token = "0x6000E15")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000124")]
	public virtual Module Module
	{
		[Address(RVA = "0x12D3508", Offset = "0x12D3508", Length = "0x8")]
		[Token(Token = "0x6000DE1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000138")]
	public virtual string Name
	{
		[Address(RVA = "0x12D7C6C", Offset = "0x12D7C6C", Length = "0x4")]
		[Token(Token = "0x6000E46")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000139")]
	public virtual string Namespace
	{
		[Address(RVA = "0x12D7C70", Offset = "0x12D7C70", Length = "0x4")]
		[Token(Token = "0x6000E47")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000132")]
	public virtual Type ReflectedType
	{
		[Address(RVA = "0x12D64C8", Offset = "0x12D64C8", Length = "0xC")]
		[Token(Token = "0x6000E14")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000126")]
	public virtual RuntimeTypeHandle TypeHandle
	{
		[Address(RVA = "0x12D3528", Offset = "0x12D3528", Length = "0x20")]
		[Token(Token = "0x6000DE5")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000128")]
	public virtual Type UnderlyingSystemType
	{
		[Address(RVA = "0x12D38B8", Offset = "0x12D38B8", Length = "0x4")]
		[Token(Token = "0x6000DEB")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x12D842C", Offset = "0x12D842C", Length = "0x34C")]
	[Token(Token = "0x6000E4F")]
	private static RuntimeType() { }

	[Address(RVA = "0x12D03A4", Offset = "0x12D03A4", Length = "0x40")]
	[Token(Token = "0x6000DCF")]
	internal RuntimeType() { }

	[Address(RVA = "0x12D6D34", Offset = "0x12D6D34", Length = "0x144")]
	[Token(Token = "0x6000E1E")]
	internal object CheckValue(object value, Binder binder, CultureInfo culture, BindingFlags invokeAttr) { }

	[Address(RVA = "0x12D5E94", Offset = "0x12D5E94", Length = "0x4")]
	[Token(Token = "0x6000E0C")]
	public override object Clone() { }

	[Address(RVA = "0x12D64DC", Offset = "0x12D64DC", Length = "0x1EC")]
	[Token(Token = "0x6000E16")]
	private void CreateInstanceCheckThis() { }

	[Address(RVA = "0x12C1E00", Offset = "0x12C1E00", Length = "0x118")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x6000E18")]
	internal object CreateInstanceDefaultCtor(bool publicOnly, bool skipCheckThis, bool fillCache, bool wrapExceptions, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x12D7AC0", Offset = "0x12D7AC0", Length = "0x114")]
	[Token(Token = "0x6000E2B")]
	internal static object CreateInstanceForAnotherGenericParameter(Type genericType, RuntimeType genericArgument) { }

	[Address(RVA = "0x12C1348", Offset = "0x12C1348", Length = "0x8FC")]
	[Token(Token = "0x6000E17")]
	internal object CreateInstanceImpl(BindingFlags bindingAttr, Binder binder, Object[] args, CultureInfo culture, Object[] activationAttributes, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x12D6D30", Offset = "0x12D6D30", Length = "0x4")]
	[Token(Token = "0x6000E37")]
	private static object CreateInstanceInternal(Type type) { }

	[Address(RVA = "0x12D6A70", Offset = "0x12D6A70", Length = "0x2C0")]
	[Token(Token = "0x6000E1D")]
	private object CreateInstanceMono(bool nonPublic, bool wrapExceptions) { }

	[Address(RVA = "0x12D66D0", Offset = "0x12D66D0", Length = "0x3C")]
	[Token(Token = "0x6000E1C")]
	internal object CreateInstanceSlow(bool publicOnly, bool wrapExceptions, bool skipCheckThis, bool fillCache) { }

	[Address(RVA = "0x12D5E88", Offset = "0x12D5E88", Length = "0xC")]
	[Token(Token = "0x6000E09")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12CFDA8", Offset = "0x12CFDA8", Length = "0x1F0")]
	[Token(Token = "0x6000DCA")]
	private static bool FilterApplyBase(MemberInfo memberInfo, BindingFlags bindingFlags, bool isPublic, bool isNonProtectedInternal, bool isStatic, string name, bool prefixLookup) { }

	[Address(RVA = "0x12D0324", Offset = "0x12D0324", Length = "0x80")]
	[Token(Token = "0x6000DCD")]
	private static bool FilterApplyConstructorInfo(RuntimeConstructorInfo constructor, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes) { }

	[Address(RVA = "0x12D0130", Offset = "0x12D0130", Length = "0x1F4")]
	[Token(Token = "0x6000DCE")]
	private static bool FilterApplyMethodBase(MethodBase methodBase, BindingFlags methodFlags, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes) { }

	[Address(RVA = "0x12D00B0", Offset = "0x12D00B0", Length = "0x80")]
	[Token(Token = "0x6000DCC")]
	private static bool FilterApplyMethodInfo(RuntimeMethodInfo method, BindingFlags bindingFlags, CallingConventions callConv, Type[] argumentTypes) { }

	[Address(RVA = "0x12CFD3C", Offset = "0x12CFD3C", Length = "0x6C")]
	[Token(Token = "0x6000DC9")]
	private static bool FilterApplyPrefixLookup(MemberInfo memberInfo, string name, bool ignoreCase) { }

	[Address(RVA = "0x12CFF98", Offset = "0x12CFF98", Length = "0x118")]
	[Token(Token = "0x6000DCB")]
	private static bool FilterApplyType(Type type, BindingFlags bindingFlags, string name, bool prefixLookup, string ns) { }

	[Address(RVA = "0x12CFB90", Offset = "0x12CFB90", Length = "0x120")]
	[Token(Token = "0x6000DC7")]
	private static void FilterHelper(BindingFlags bindingFlags, ref string name, bool allowPrefixLookup, out bool prefixLookup, out bool ignoreCase, out MemberListType listType) { }

	[Address(RVA = "0x12CFCB0", Offset = "0x12CFCB0", Length = "0x8C")]
	[Token(Token = "0x6000DC8")]
	private static void FilterHelper(BindingFlags bindingFlags, ref string name, out bool ignoreCase, out MemberListType listType) { }

	[Address(RVA = "0x12CFB54", Offset = "0x12CFB54", Length = "0x3C")]
	[Token(Token = "0x6000DC6")]
	internal static BindingFlags FilterPreCalculate(bool isPublic, bool isInherited, bool isStatic) { }

	[Address(RVA = "0x12D62CC", Offset = "0x12D62CC", Length = "0x16C")]
	[Token(Token = "0x6000E12")]
	internal virtual string FormatTypeName(bool serialization) { }

	[Address(RVA = "0x12D3518", Offset = "0x12D3518", Length = "0x8")]
	[Token(Token = "0x6000DE3")]
	public virtual Assembly get_Assembly() { }

	[Address(RVA = "0x12D7C5C", Offset = "0x12D7C5C", Length = "0xC")]
	[Token(Token = "0x6000E44")]
	public virtual string get_AssemblyQualifiedName() { }

	[Address(RVA = "0x12D36D4", Offset = "0x12D36D4", Length = "0x4")]
	[Token(Token = "0x6000DE9")]
	public virtual Type get_BaseType() { }

	[Address(RVA = "0x12D78C4", Offset = "0x12D78C4", Length = "0x108")]
	[Token(Token = "0x6000E29")]
	public virtual bool get_ContainsGenericParameters() { }

	[Address(RVA = "0x12D7C48", Offset = "0x12D7C48", Length = "0x4")]
	[Token(Token = "0x6000E38")]
	public virtual MethodBase get_DeclaringMethod() { }

	[Address(RVA = "0x12D7C68", Offset = "0x12D7C68", Length = "0x4")]
	[Token(Token = "0x6000E45")]
	public virtual Type get_DeclaringType() { }

	[Address(RVA = "0x12D7D1C", Offset = "0x12D7D1C", Length = "0xC8")]
	[Token(Token = "0x6000E49")]
	public virtual string get_FullName() { }

	[Address(RVA = "0x12D3A3C", Offset = "0x12D3A3C", Length = "0x80")]
	[Token(Token = "0x6000DF5")]
	public virtual GenericParameterAttributes get_GenericParameterAttributes() { }

	[Address(RVA = "0x12D4B6C", Offset = "0x12D4B6C", Length = "0x80")]
	[Token(Token = "0x6000E04")]
	public virtual int get_GenericParameterPosition() { }

	[Address(RVA = "0x12D4C7C", Offset = "0x12D4C7C", Length = "0x48")]
	[Token(Token = "0x6000E07")]
	public virtual bool get_IsConstructedGenericType() { }

	[Address(RVA = "0x12D39C0", Offset = "0x12D39C0", Length = "0x74")]
	[Token(Token = "0x6000DF3")]
	public virtual bool get_IsEnum() { }

	[Address(RVA = "0x12D4B64", Offset = "0x12D4B64", Length = "0x8")]
	[Token(Token = "0x6000E03")]
	public virtual bool get_IsGenericParameter() { }

	[Address(RVA = "0x12D4C74", Offset = "0x12D4C74", Length = "0x8")]
	[Token(Token = "0x6000E06")]
	public virtual bool get_IsGenericType() { }

	[Address(RVA = "0x12D4B5C", Offset = "0x12D4B5C", Length = "0x8")]
	[Token(Token = "0x6000E02")]
	public virtual bool get_IsGenericTypeDefinition() { }

	[Address(RVA = "0x12D3B00", Offset = "0x12D3B00", Length = "0x8")]
	[Token(Token = "0x6000DF6")]
	internal virtual bool get_IsSzArray() { }

	[Address(RVA = "0x12D7DE4", Offset = "0x12D7DE4", Length = "0x58")]
	[Token(Token = "0x6000E4A")]
	public virtual bool get_IsSZArray() { }

	[Address(RVA = "0x12D6484", Offset = "0x12D6484", Length = "0x44")]
	[Token(Token = "0x6000E13")]
	public virtual MemberTypes get_MemberType() { }

	[Address(RVA = "0x12D64D4", Offset = "0x12D64D4", Length = "0x8")]
	[Token(Token = "0x6000E15")]
	public virtual int get_MetadataToken() { }

	[Address(RVA = "0x12D3508", Offset = "0x12D3508", Length = "0x8")]
	[Token(Token = "0x6000DE1")]
	public virtual Module get_Module() { }

	[Address(RVA = "0x12D7C6C", Offset = "0x12D7C6C", Length = "0x4")]
	[Token(Token = "0x6000E46")]
	public virtual string get_Name() { }

	[Address(RVA = "0x12D7C70", Offset = "0x12D7C70", Length = "0x4")]
	[Token(Token = "0x6000E47")]
	public virtual string get_Namespace() { }

	[Address(RVA = "0x12D64C8", Offset = "0x12D64C8", Length = "0xC")]
	[Token(Token = "0x6000E14")]
	public virtual Type get_ReflectedType() { }

	[Address(RVA = "0x12D3528", Offset = "0x12D3528", Length = "0x20")]
	[Token(Token = "0x6000DE5")]
	public virtual RuntimeTypeHandle get_TypeHandle() { }

	[Address(RVA = "0x12D38B8", Offset = "0x12D38B8", Length = "0x4")]
	[Token(Token = "0x6000DEB")]
	public virtual Type get_UnderlyingSystemType() { }

	[Address(RVA = "0x12D3B10", Offset = "0x12D3B10", Length = "0x84")]
	[Token(Token = "0x6000DF8")]
	public virtual int GetArrayRank() { }

	[Address(RVA = "0x12D38BC", Offset = "0x12D38BC", Length = "0x8")]
	[Token(Token = "0x6000DEC")]
	protected virtual TypeAttributes GetAttributeFlagsImpl() { }

	[Address(RVA = "0x12D36D8", Offset = "0x12D36D8", Length = "0x1E0")]
	[Token(Token = "0x6000DEA")]
	private RuntimeType GetBaseType() { }

	[Address(RVA = "0x12D6438", Offset = "0x12D6438", Length = "0x4C")]
	[Token(Token = "0x6000E21")]
	private string GetCachedName(TypeNameKind kind) { }

	[Address(RVA = "0x12D0900", Offset = "0x12D0900", Length = "0x28C")]
	[Token(Token = "0x6000DD1")]
	private ListBuilder<ConstructorInfo> GetConstructorCandidates(string name, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, bool allowPrefixLookup) { }

	[Address(RVA = "0x12D254C", Offset = "0x12D254C", Length = "0x218")]
	[Token(Token = "0x6000DDB")]
	protected virtual ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12D20D0", Offset = "0x12D20D0", Length = "0x94")]
	[ComVisible(True)]
	[Token(Token = "0x6000DD7")]
	public virtual ConstructorInfo[] GetConstructors(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D0B8C", Offset = "0x12D0B8C", Length = "0x218")]
	[Token(Token = "0x6000E31")]
	private RuntimeConstructorInfo[] GetConstructors_internal(BindingFlags bindingAttr, RuntimeType reflectedType) { }

	[Address(RVA = "0x12D7BDC", Offset = "0x12D7BDC", Length = "0x4")]
	[Token(Token = "0x6000E30")]
	private IntPtr GetConstructors_native(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D5F9C", Offset = "0x12D5F9C", Length = "0x194")]
	[Token(Token = "0x6000E0F")]
	public virtual Object[] GetCustomAttributes(Type attributeType, bool inherit) { }

	[Address(RVA = "0x12D5EFC", Offset = "0x12D5EFC", Length = "0xA0")]
	[Token(Token = "0x6000E0E")]
	public virtual Object[] GetCustomAttributes(bool inherit) { }

	[Address(RVA = "0x12D62C4", Offset = "0x12D62C4", Length = "0x8")]
	[Token(Token = "0x6000E11")]
	public virtual IList<CustomAttributeData> GetCustomAttributesData() { }

	[Address(RVA = "0x12D670C", Offset = "0x12D670C", Length = "0x18C")]
	[Token(Token = "0x6000E19")]
	internal RuntimeConstructorInfo GetDefaultConstructor() { }

	[Address(RVA = "0x12D5DB0", Offset = "0x12D5DB0", Length = "0xD8")]
	[Token(Token = "0x6000E1A")]
	private string GetDefaultMemberName() { }

	[Address(RVA = "0x12D3B94", Offset = "0x12D3B94", Length = "0x8")]
	[Token(Token = "0x6000DF9")]
	public virtual Type GetElementType() { }

	[Address(RVA = "0x12D4398", Offset = "0x12D4398", Length = "0x1D4")]
	[Token(Token = "0x6000DFE")]
	public virtual string GetEnumName(object value) { }

	[Address(RVA = "0x12D3B9C", Offset = "0x12D3B9C", Length = "0x110")]
	[Token(Token = "0x6000DFA")]
	public virtual String[] GetEnumNames() { }

	[Address(RVA = "0x12D3DFC", Offset = "0x12D3DFC", Length = "0xAC")]
	[Token(Token = "0x6000DFC")]
	public virtual Type GetEnumUnderlyingType() { }

	[Address(RVA = "0x12D3CAC", Offset = "0x12D3CAC", Length = "0x150")]
	[Token(Token = "0x6000DFB")]
	public virtual Array GetEnumValues() { }

	[Address(RVA = "0x12D29F4", Offset = "0x12D29F4", Length = "0x1C8")]
	[Token(Token = "0x6000DDD")]
	public virtual EventInfo GetEvent(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D1274", Offset = "0x12D1274", Length = "0x1D0")]
	[Token(Token = "0x6000DD3")]
	private ListBuilder<EventInfo> GetEventCandidates(string name, BindingFlags bindingAttr, bool allowPrefixLookup) { }

	[Address(RVA = "0x12D1444", Offset = "0x12D1444", Length = "0x24C")]
	[Token(Token = "0x6000E40")]
	private RuntimeEventInfo[] GetEvents_internal(string name, BindingFlags bindingAttr, MemberListType listType, RuntimeType reflectedType) { }

	[Address(RVA = "0x12D7C4C", Offset = "0x12D7C4C", Length = "0x4")]
	[Token(Token = "0x6000E3D")]
	private IntPtr GetEvents_native(IntPtr name, MemberListType listType) { }

	[Address(RVA = "0x12D2BBC", Offset = "0x12D2BBC", Length = "0x2EC")]
	[Token(Token = "0x6000DDE")]
	public virtual FieldInfo GetField(string name, BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D1690", Offset = "0x12D1690", Length = "0x1D4")]
	[Token(Token = "0x6000DD4")]
	private ListBuilder<FieldInfo> GetFieldCandidates(string name, BindingFlags bindingAttr, bool allowPrefixLookup) { }

	[Address(RVA = "0x12D21E8", Offset = "0x12D21E8", Length = "0x80")]
	[Token(Token = "0x6000DD9")]
	public virtual FieldInfo[] GetFields(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D1864", Offset = "0x12D1864", Length = "0x2C4")]
	[Token(Token = "0x6000E3F")]
	private RuntimeFieldInfo[] GetFields_internal(string name, BindingFlags bindingAttr, MemberListType listType, RuntimeType reflectedType) { }

	[Address(RVA = "0x12D7C50", Offset = "0x12D7C50", Length = "0x4")]
	[Token(Token = "0x6000E3E")]
	private IntPtr GetFields_native(IntPtr name, BindingFlags bindingAttr, MemberListType listType) { }

	[Address(RVA = "0x12D7C44", Offset = "0x12D7C44", Length = "0x4")]
	[Token(Token = "0x6000E39")]
	internal string getFullName(bool full_name, bool assembly_qualified) { }

	[Address(RVA = "0x12D45E0", Offset = "0x12D45E0", Length = "0xA8")]
	[Token(Token = "0x6000E00")]
	public virtual Type[] GetGenericArguments() { }

	[Address(RVA = "0x12D456C", Offset = "0x12D456C", Length = "0x70")]
	[Token(Token = "0x6000DFF")]
	internal RuntimeType[] GetGenericArgumentsInternal() { }

	[Address(RVA = "0x12D45DC", Offset = "0x12D45DC", Length = "0x4")]
	[Token(Token = "0x6000E3A")]
	private Type[] GetGenericArgumentsInternal(bool runtimeArray) { }

	[Address(RVA = "0x12D3ABC", Offset = "0x12D3ABC", Length = "0x44")]
	[Token(Token = "0x6000E3B")]
	private GenericParameterAttributes GetGenericParameterAttributes() { }

	[Address(RVA = "0x12D79CC", Offset = "0x12D79CC", Length = "0xF4")]
	[Token(Token = "0x6000E2A")]
	public virtual Type[] GetGenericParameterConstraints() { }

	[Address(RVA = "0x12D4BEC", Offset = "0x12D4BEC", Length = "0x4")]
	[Token(Token = "0x6000E3C")]
	private int GetGenericParameterPosition() { }

	[Address(RVA = "0x12D4BF0", Offset = "0x12D4BF0", Length = "0x84")]
	[Token(Token = "0x6000E05")]
	public virtual Type GetGenericTypeDefinition() { }

	[Address(RVA = "0x12D7C74", Offset = "0x12D7C74", Length = "0xA8")]
	[Token(Token = "0x6000E48")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12D7C54", Offset = "0x12D7C54", Length = "0x4")]
	[Token(Token = "0x6000E41")]
	public virtual Type[] GetInterfaces() { }

	[Address(RVA = "0x12D3094", Offset = "0x12D3094", Length = "0x474")]
	[Token(Token = "0x6000DE0")]
	public virtual MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D2268", Offset = "0x12D2268", Length = "0x2E4")]
	[Token(Token = "0x6000DDA")]
	public virtual MemberInfo[] GetMembers(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D8220", Offset = "0x12D8220", Length = "0x20C")]
	[Token(Token = "0x6000E4E")]
	private ListBuilder<MethodInfo> GetMethodCandidates(string name, int genericParameterCount, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, bool allowPrefixLookup) { }

	[Address(RVA = "0x12D03E4", Offset = "0x12D03E4", Length = "0x258")]
	[Token(Token = "0x6000DD0")]
	private ListBuilder<MethodInfo> GetMethodCandidates(string name, BindingFlags bindingAttr, CallingConventions callConv, Type[] types, int genericParamCount, bool allowPrefixLookup) { }

	[Address(RVA = "0x12D7F30", Offset = "0x12D7F30", Length = "0x30")]
	[Token(Token = "0x6000E4C")]
	protected virtual MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConv, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12D7F60", Offset = "0x12D7F60", Length = "0x2C0")]
	[Token(Token = "0x6000E4D")]
	private MethodInfo GetMethodImplCommon(string name, int genericParameterCount, BindingFlags bindingAttr, Binder binder, CallingConventions callConv, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12D2044", Offset = "0x12D2044", Length = "0x8C")]
	[Token(Token = "0x6000DD6")]
	public virtual MethodInfo[] GetMethods(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D063C", Offset = "0x12D063C", Length = "0x2C4")]
	[Token(Token = "0x6000E2E")]
	internal RuntimeMethodInfo[] GetMethodsByName(string name, BindingFlags bindingAttr, MemberListType listType, RuntimeType reflectedType) { }

	[Address(RVA = "0x12D7BD4", Offset = "0x12D7BD4", Length = "0x4")]
	[Token(Token = "0x6000E2D")]
	internal IntPtr GetMethodsByName_native(IntPtr namePtr, BindingFlags bindingAttr, MemberListType listType) { }

	[Address(RVA = "0x12D2EA8", Offset = "0x12D2EA8", Length = "0x1EC")]
	[Token(Token = "0x6000DDF")]
	public virtual Type GetNestedType(string fullname, BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D1B28", Offset = "0x12D1B28", Length = "0x1B8")]
	[Token(Token = "0x6000DD5")]
	private ListBuilder<Type> GetNestedTypeCandidates(string fullname, BindingFlags bindingAttr, bool allowPrefixLookup) { }

	[Address(RVA = "0x12D1CE0", Offset = "0x12D1CE0", Length = "0x364")]
	[Token(Token = "0x6000E43")]
	private RuntimeType[] GetNestedTypes_internal(string displayName, BindingFlags bindingAttr, MemberListType listType) { }

	[Address(RVA = "0x12D7C58", Offset = "0x12D7C58", Length = "0x4")]
	[Token(Token = "0x6000E42")]
	private IntPtr GetNestedTypes_native(IntPtr name, BindingFlags bindingAttr, MemberListType listType) { }

	[Address(RVA = "0x12D5E98", Offset = "0x12D5E98", Length = "0x64")]
	[Token(Token = "0x6000E0D")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12D2164", Offset = "0x12D2164", Length = "0x84")]
	[Token(Token = "0x6000DD8")]
	public virtual PropertyInfo[] GetProperties(BindingFlags bindingAttr) { }

	[Address(RVA = "0x12D0FB0", Offset = "0x12D0FB0", Length = "0x2C4")]
	[Token(Token = "0x6000E32")]
	private RuntimePropertyInfo[] GetPropertiesByName(string name, BindingFlags bindingAttr, MemberListType listType, RuntimeType reflectedType) { }

	[Address(RVA = "0x12D7BD8", Offset = "0x12D7BD8", Length = "0x4")]
	[Token(Token = "0x6000E2F")]
	private IntPtr GetPropertiesByName_native(IntPtr name, BindingFlags bindingAttr, MemberListType listType) { }

	[Address(RVA = "0x12D0DA4", Offset = "0x12D0DA4", Length = "0x20C")]
	[Token(Token = "0x6000DD2")]
	private ListBuilder<PropertyInfo> GetPropertyCandidates(string name, BindingFlags bindingAttr, Type[] types, bool allowPrefixLookup) { }

	[Address(RVA = "0x12D2764", Offset = "0x12D2764", Length = "0x290")]
	[Token(Token = "0x6000DDC")]
	protected virtual PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers) { }

	[Address(RVA = "0x12D3520", Offset = "0x12D3520", Length = "0x8")]
	[Token(Token = "0x6000DE4")]
	internal RuntimeAssembly GetRuntimeAssembly() { }

	[Address(RVA = "0x12D3510", Offset = "0x12D3510", Length = "0x8")]
	[Token(Token = "0x6000DE2")]
	internal RuntimeModule GetRuntimeModule() { }

	[Address(RVA = "0x12D6898", Offset = "0x12D6898", Length = "0x1D8")]
	[Token(Token = "0x6000E1B")]
	internal RuntimeConstructorInfo GetSerializationCtor() { }

	[Address(RVA = "0x12CF6E0", Offset = "0x12CF6E0", Length = "0x68")]
	[Token(Token = "0x6000DC2")]
	internal static RuntimeType GetType(string typeName, bool throwOnError, bool ignoreCase, bool reflectionOnly, ref StackCrawlMark stackMark) { }

	[Address(RVA = "0x12D7BE0", Offset = "0x12D7BE0", Length = "0x54")]
	[Token(Token = "0x6000E33")]
	protected virtual TypeCode GetTypeCodeImpl() { }

	[Address(RVA = "0x12D7C34", Offset = "0x12D7C34", Length = "0x4")]
	[Token(Token = "0x6000E34")]
	private static TypeCode GetTypeCodeImplInternal(Type type) { }

	[Address(RVA = "0x12D3A34", Offset = "0x12D3A34", Length = "0x8")]
	[Token(Token = "0x6000DF4")]
	protected virtual bool HasElementTypeImpl() { }

	[Address(RVA = "0x12D4CC4", Offset = "0x12D4CC4", Length = "0x10EC")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x6000E08")]
	public virtual object InvokeMember(string name, BindingFlags bindingFlags, Binder binder, object target, Object[] providedArgs, ParameterModifier[] modifiers, CultureInfo culture, String[] namedParams) { }

	[Address(RVA = "0x12D3B08", Offset = "0x12D3B08", Length = "0x8")]
	[Token(Token = "0x6000DF7")]
	protected virtual bool IsArrayImpl() { }

	[Address(RVA = "0x12D3550", Offset = "0x12D3550", Length = "0xD8")]
	[Token(Token = "0x6000DE7")]
	public virtual bool IsAssignableFrom(Type c) { }

	[Address(RVA = "0x12D38CC", Offset = "0x12D38CC", Length = "0x8")]
	[Token(Token = "0x6000DEE")]
	protected virtual bool IsByRefImpl() { }

	[Address(RVA = "0x12D38E4", Offset = "0x12D38E4", Length = "0xC")]
	[Token(Token = "0x6000DF1")]
	protected virtual bool IsCOMObjectImpl() { }

	[Address(RVA = "0x12D38C4", Offset = "0x12D38C4", Length = "0x8")]
	[Token(Token = "0x6000DED")]
	protected virtual bool IsContextfulImpl() { }

	[Address(RVA = "0x12D708C", Offset = "0x12D708C", Length = "0x690")]
	[Token(Token = "0x6000E20")]
	private static object IsConvertibleToPrimitiveType(object value, Type targetType) { }

	[Address(RVA = "0x12D6130", Offset = "0x12D6130", Length = "0x194")]
	[Token(Token = "0x6000E10")]
	public virtual bool IsDefined(Type attributeType, bool inherit) { }

	[Address(RVA = "0x12D3EA8", Offset = "0x12D3EA8", Length = "0x4F0")]
	[Token(Token = "0x6000DFD")]
	public virtual bool IsEnumDefined(object value) { }

	[Address(RVA = "0x12D3628", Offset = "0x12D3628", Length = "0xAC")]
	[Token(Token = "0x6000DE8")]
	public virtual bool IsEquivalentTo(Type other) { }

	[Address(RVA = "0x12D66C8", Offset = "0x12D66C8", Length = "0x8")]
	[Token(Token = "0x6000E36")]
	private bool IsGenericCOMObjectImpl() { }

	[Address(RVA = "0x12D3548", Offset = "0x12D3548", Length = "0x8")]
	[Token(Token = "0x6000DE6")]
	public virtual bool IsInstanceOfType(object o) { }

	[Address(RVA = "0x12D38DC", Offset = "0x12D38DC", Length = "0x8")]
	[Token(Token = "0x6000DF0")]
	protected virtual bool IsPointerImpl() { }

	[Address(RVA = "0x12D38D4", Offset = "0x12D38D4", Length = "0x8")]
	[Token(Token = "0x6000DEF")]
	protected virtual bool IsPrimitiveImpl() { }

	[Address(RVA = "0x12D7E3C", Offset = "0x12D7E3C", Length = "0xF4")]
	[ComVisible(True)]
	[Token(Token = "0x6000E4B")]
	public virtual bool IsSubclassOf(Type type) { }

	[Address(RVA = "0x12D38F0", Offset = "0x12D38F0", Length = "0xD0")]
	[Token(Token = "0x6000DF2")]
	protected virtual bool IsValueTypeImpl() { }

	[Address(RVA = "0x12D771C", Offset = "0x12D771C", Length = "0x4")]
	[Token(Token = "0x6000E22")]
	private Type make_array_type(int rank) { }

	[Address(RVA = "0x12D7770", Offset = "0x12D7770", Length = "0x4")]
	[Token(Token = "0x6000E25")]
	private Type make_byref_type() { }

	[Address(RVA = "0x12D7720", Offset = "0x12D7720", Length = "0x8")]
	[Token(Token = "0x6000E23")]
	public virtual Type MakeArrayType() { }

	[Address(RVA = "0x12D7728", Offset = "0x12D7728", Length = "0x48")]
	[Token(Token = "0x6000E24")]
	public virtual Type MakeArrayType(int rank) { }

	[Address(RVA = "0x12D7774", Offset = "0x12D7774", Length = "0x68")]
	[Token(Token = "0x6000E26")]
	public virtual Type MakeByRefType() { }

	[Address(RVA = "0x12D4688", Offset = "0x12D4688", Length = "0x4D0")]
	[Token(Token = "0x6000E01")]
	public virtual Type MakeGenericType(Type[] instantiation) { }

	[Address(RVA = "0x12D4B58", Offset = "0x12D4B58", Length = "0x4")]
	[Token(Token = "0x6000E2C")]
	private static Type MakeGenericType(Type gt, Type[] types) { }

	[Address(RVA = "0x12D77DC", Offset = "0x12D77DC", Length = "0x4")]
	[Token(Token = "0x6000E27")]
	private static Type MakePointerType(Type type) { }

	[Address(RVA = "0x12D77E0", Offset = "0x12D77E0", Length = "0xE4")]
	[Token(Token = "0x6000E28")]
	public virtual Type MakePointerType() { }

	[Address(RVA = "0x12C133C", Offset = "0x12C133C", Length = "0xC")]
	[Token(Token = "0x6000E0A")]
	public static bool op_Equality(RuntimeType left, RuntimeType right) { }

	[Address(RVA = "0x12C3C48", Offset = "0x12C3C48", Length = "0xC")]
	[Token(Token = "0x6000E0B")]
	public static bool op_Inequality(RuntimeType left, RuntimeType right) { }

	[Address(RVA = "0x12CF86C", Offset = "0x12CF86C", Length = "0x204")]
	[Token(Token = "0x6000DC4")]
	internal static void SanityCheckGenericArguments(RuntimeType[] genericArguments, RuntimeType[] genericParamters) { }

	[Address(RVA = "0x12CFA70", Offset = "0x12CFA70", Length = "0xE4")]
	[Token(Token = "0x6000DC5")]
	private static void SplitName(string fullname, out string name, out string ns) { }

	[Address(RVA = "0x12CF748", Offset = "0x12CF748", Length = "0x124")]
	[Token(Token = "0x6000DC3")]
	private static void ThrowIfTypeNeverValidGenericArgument(RuntimeType type) { }

	[Address(RVA = "0x12D7C38", Offset = "0x12D7C38", Length = "0xC")]
	[Token(Token = "0x6000E35")]
	public virtual string ToString() { }

	[Address(RVA = "0x12D6E78", Offset = "0x12D6E78", Length = "0x214")]
	[Token(Token = "0x6000E1F")]
	private object TryConvertToType(object value, ref bool failed) { }

}

