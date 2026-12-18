namespace System.Runtime.CompilerServices;

[Token(Token = "0x200024C")]
public abstract class CallSiteBinder
{
	[Token(Token = "0x200024D")]
	private sealed class LambdaSignature
	{
		[Token(Token = "0x4000426")]
		private static LambdaSignature<T> s_instance; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000427")]
		internal readonly ReadOnlyCollection<ParameterExpression> Parameters; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000428")]
		internal readonly LabelTarget ReturnLabel; //Field offset: 0x0

		[Token(Token = "0x1700024A")]
		internal static LambdaSignature<T> Instance
		{
			[Address(RVA = "0x100BA84", Offset = "0x100BA84", Length = "0x144")]
			[Token(Token = "0x6000B3D")]
			internal get { } //Length: 324
		}

		[Address(RVA = "0x100BBC8", Offset = "0x100BBC8", Length = "0x394")]
		[Token(Token = "0x6000B3E")]
		private LambdaSignature`1() { }

		[Address(RVA = "0x100BA84", Offset = "0x100BA84", Length = "0x144")]
		[Token(Token = "0x6000B3D")]
		internal static LambdaSignature<T> get_Instance() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x4000425")]
	private static readonly LabelTarget <UpdateLabel>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000424")]
	internal Dictionary<Type, Object> Cache; //Field offset: 0x10

	[Token(Token = "0x17000249")]
	public static LabelTarget UpdateLabel
	{
		[Address(RVA = "0x1415BA0", Offset = "0x1415BA0", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000B35")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1415BF8", Offset = "0x1415BF8", Length = "0x8C")]
	[Token(Token = "0x6000B3C")]
	private static CallSiteBinder() { }

	[Address(RVA = "0x1415B98", Offset = "0x1415B98", Length = "0x8")]
	[Token(Token = "0x6000B34")]
	protected CallSiteBinder() { }

	[Token(Token = "0x6000B36")]
	public abstract Expression Bind(Object[] args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel) { }

	[Address(RVA = "0xF039CC", Offset = "0xF039CC", Length = "0x12C")]
	[Token(Token = "0x6000B38")]
	internal T BindCore(CallSite<T> site, Object[] args) { }

	[Address(RVA = "0xF03AF8", Offset = "0xF03AF8", Length = "0x8")]
	[Token(Token = "0x6000B37")]
	public override T BindDelegate(CallSite<T> site, Object[] args) { }

	[Address(RVA = "0xF03B00", Offset = "0xF03B00", Length = "0x54")]
	[Token(Token = "0x6000B39")]
	protected void CacheTarget(T target) { }

	[Address(RVA = "0x1415BA0", Offset = "0x1415BA0", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000B35")]
	public static LabelTarget get_UpdateLabel() { }

	[Address(RVA = "0xF03B54", Offset = "0xF03B54", Length = "0x288")]
	[Token(Token = "0x6000B3B")]
	internal RuleCache<T> GetRuleCache() { }

	[Address(RVA = "0xF03DDC", Offset = "0xF03DDC", Length = "0x310")]
	[Token(Token = "0x6000B3A")]
	private static Expression<T> Stitch(Expression binding, LambdaSignature<T> signature) { }

}

