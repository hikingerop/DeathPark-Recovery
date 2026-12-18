namespace System.Reflection;

[Token(Token = "0x20004AD")]
public abstract class ConstructorInfo : MethodBase
{
	[Token(Token = "0x4001275")]
	public static readonly string ConstructorName; //Field offset: 0x0
	[Token(Token = "0x4001276")]
	public static readonly string TypeConstructorName; //Field offset: 0x8

	[Token(Token = "0x17000419")]
	public virtual MemberTypes MemberType
	{
		[Address(RVA = "0x11E38E0", Offset = "0x11E38E0", Length = "0x8")]
		[Token(Token = "0x6002140")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11E39E8", Offset = "0x11E39E8", Length = "0x8C")]
	[Token(Token = "0x6002147")]
	private static ConstructorInfo() { }

	[Address(RVA = "0x11E38D0", Offset = "0x11E38D0", Length = "0x8")]
	[Token(Token = "0x600213F")]
	protected ConstructorInfo() { }

	[Address(RVA = "0x11E3908", Offset = "0x11E3908", Length = "0x8")]
	[Token(Token = "0x6002143")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x11E38E0", Offset = "0x11E38E0", Length = "0x8")]
	[Token(Token = "0x6002140")]
	public virtual MemberTypes get_MemberType() { }

	[Address(RVA = "0x11E3918", Offset = "0x11E3918", Length = "0x8")]
	[Token(Token = "0x6002144")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11E38E8", Offset = "0x11E38E8", Length = "0x20")]
	[DebuggerHidden]
	[DebuggerStepThrough]
	[Token(Token = "0x6002141")]
	public object Invoke(Object[] parameters) { }

	[Token(Token = "0x6002142")]
	public abstract object Invoke(BindingFlags invokeAttr, Binder binder, Object[] parameters, CultureInfo culture) { }

	[Address(RVA = "0x11E3928", Offset = "0x11E3928", Length = "0x2C")]
	[Token(Token = "0x6002145")]
	public static bool op_Equality(ConstructorInfo left, ConstructorInfo right) { }

	[Address(RVA = "0x11E3954", Offset = "0x11E3954", Length = "0x94")]
	[Token(Token = "0x6002146")]
	public static bool op_Inequality(ConstructorInfo left, ConstructorInfo right) { }

}

