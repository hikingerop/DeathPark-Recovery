namespace System.Reflection;

[Token(Token = "0x20004BF")]
public abstract class MethodBase : MemberInfo
{

	[Token(Token = "0x1700042E")]
	public abstract MethodAttributes Attributes
	{
		[Token(Token = "0x6002197")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700042F")]
	public override CallingConventions CallingConvention
	{
		[Address(RVA = "0x11E5614", Offset = "0x11E5614", Length = "0x8")]
		[Token(Token = "0x6002199")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000438")]
	public override bool ContainsGenericParameters
	{
		[Address(RVA = "0x11E57A4", Offset = "0x11E57A4", Length = "0x8")]
		[Token(Token = "0x60021A3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000430")]
	public override bool IsAbstract
	{
		[Address(RVA = "0x11E561C", Offset = "0x11E561C", Length = "0x20")]
		[Token(Token = "0x600219A")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000431")]
	public override bool IsConstructor
	{
		[Address(RVA = "0x11E563C", Offset = "0x11E563C", Length = "0xA4")]
		[Token(Token = "0x600219B")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000436")]
	public override bool IsGenericMethod
	{
		[Address(RVA = "0x11E5748", Offset = "0x11E5748", Length = "0x8")]
		[Token(Token = "0x60021A0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000437")]
	public override bool IsGenericMethodDefinition
	{
		[Address(RVA = "0x11E5750", Offset = "0x11E5750", Length = "0x8")]
		[Token(Token = "0x60021A1")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000435")]
	public override bool IsPublic
	{
		[Address(RVA = "0x11E5720", Offset = "0x11E5720", Length = "0x28")]
		[Token(Token = "0x600219F")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700043A")]
	public override bool IsSecurityCritical
	{
		[Address(RVA = "0x11E57AC", Offset = "0x11E57AC", Length = "0x28")]
		[Token(Token = "0x60021A7")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000432")]
	public override bool IsSpecialName
	{
		[Address(RVA = "0x11E56E0", Offset = "0x11E56E0", Length = "0x20")]
		[Token(Token = "0x600219C")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000433")]
	public override bool IsStatic
	{
		[Address(RVA = "0x11E3FE4", Offset = "0x11E3FE4", Length = "0x20")]
		[Token(Token = "0x600219D")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000434")]
	public override bool IsVirtual
	{
		[Address(RVA = "0x11E5700", Offset = "0x11E5700", Length = "0x20")]
		[Token(Token = "0x600219E")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000439")]
	public abstract RuntimeMethodHandle MethodHandle
	{
		[Token(Token = "0x60021A6")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x11E38D8", Offset = "0x11E38D8", Length = "0x8")]
	[Token(Token = "0x6002195")]
	protected MethodBase() { }

	[Address(RVA = "0x11E596C", Offset = "0x11E596C", Length = "0x1F8")]
	[Token(Token = "0x60021B2")]
	internal static string ConstructParameters(Type[] parameterTypes, CallingConventions callingConvention, bool serialization) { }

	[Address(RVA = "0x11E3910", Offset = "0x11E3910", Length = "0x8")]
	[Token(Token = "0x60021A8")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11E5848", Offset = "0x11E5848", Length = "0x124")]
	[Token(Token = "0x60021AE")]
	internal override string FormatNameAndSig(bool serialization) { }

	[Token(Token = "0x6002197")]
	public abstract MethodAttributes get_Attributes() { }

	[Address(RVA = "0x11E5614", Offset = "0x11E5614", Length = "0x8")]
	[Token(Token = "0x6002199")]
	public override CallingConventions get_CallingConvention() { }

	[Address(RVA = "0x11E57A4", Offset = "0x11E57A4", Length = "0x8")]
	[Token(Token = "0x60021A3")]
	public override bool get_ContainsGenericParameters() { }

	[Address(RVA = "0x11E561C", Offset = "0x11E561C", Length = "0x20")]
	[Token(Token = "0x600219A")]
	public override bool get_IsAbstract() { }

	[Address(RVA = "0x11E563C", Offset = "0x11E563C", Length = "0xA4")]
	[Token(Token = "0x600219B")]
	public override bool get_IsConstructor() { }

	[Address(RVA = "0x11E5748", Offset = "0x11E5748", Length = "0x8")]
	[Token(Token = "0x60021A0")]
	public override bool get_IsGenericMethod() { }

	[Address(RVA = "0x11E5750", Offset = "0x11E5750", Length = "0x8")]
	[Token(Token = "0x60021A1")]
	public override bool get_IsGenericMethodDefinition() { }

	[Address(RVA = "0x11E5720", Offset = "0x11E5720", Length = "0x28")]
	[Token(Token = "0x600219F")]
	public override bool get_IsPublic() { }

	[Address(RVA = "0x11E57AC", Offset = "0x11E57AC", Length = "0x28")]
	[Token(Token = "0x60021A7")]
	public override bool get_IsSecurityCritical() { }

	[Address(RVA = "0x11E56E0", Offset = "0x11E56E0", Length = "0x20")]
	[Token(Token = "0x600219C")]
	public override bool get_IsSpecialName() { }

	[Address(RVA = "0x11E3FE4", Offset = "0x11E3FE4", Length = "0x20")]
	[Token(Token = "0x600219D")]
	public override bool get_IsStatic() { }

	[Address(RVA = "0x11E5700", Offset = "0x11E5700", Length = "0x20")]
	[Token(Token = "0x600219E")]
	public override bool get_IsVirtual() { }

	[Token(Token = "0x60021A6")]
	public abstract RuntimeMethodHandle get_MethodHandle() { }

	[Address(RVA = "0x11E5758", Offset = "0x11E5758", Length = "0x4C")]
	[Token(Token = "0x60021A2")]
	public override Type[] GetGenericArguments() { }

	[Address(RVA = "0x11E3920", Offset = "0x11E3920", Length = "0x8")]
	[Token(Token = "0x60021A9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11E5C74", Offset = "0x11E5C74", Length = "0x1C0")]
	[Token(Token = "0x60021B1")]
	public static MethodBase GetMethodFromHandle(RuntimeMethodHandle handle) { }

	[Token(Token = "0x6002198")]
	public abstract MethodImplAttributes GetMethodImplementationFlags() { }

	[Token(Token = "0x6002196")]
	public abstract ParameterInfo[] GetParameters() { }

	[Address(RVA = "0x11E5820", Offset = "0x11E5820", Length = "0x28")]
	[Token(Token = "0x60021AD")]
	internal override int GetParametersCount() { }

	[Address(RVA = "0x11E5810", Offset = "0x11E5810", Length = "0x10")]
	[Token(Token = "0x60021AC")]
	internal override ParameterInfo[] GetParametersInternal() { }

	[Address(RVA = "0x11E5C64", Offset = "0x11E5C64", Length = "0x10")]
	[Token(Token = "0x60021B0")]
	internal override ParameterInfo[] GetParametersNoCopy() { }

	[Address(RVA = "0x11E5B64", Offset = "0x11E5B64", Length = "0x100")]
	[Token(Token = "0x60021AF")]
	internal override Type[] GetParameterTypes() { }

	[Token(Token = "0x60021A5")]
	public abstract object Invoke(object obj, BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11E3DC8", Offset = "0x11E3DC8", Length = "0x20")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x60021A4")]
	public override object Invoke(object obj, Object[] parameters) { }

	[Address(RVA = "0x11E540C", Offset = "0x11E540C", Length = "0x1A0")]
	[Token(Token = "0x60021AA")]
	public static bool op_Equality(MethodBase left, MethodBase right) { }

	[Address(RVA = "0x11E53F4", Offset = "0x11E53F4", Length = "0x18")]
	[Token(Token = "0x60021AB")]
	public static bool op_Inequality(MethodBase left, MethodBase right) { }

}

