namespace System.Runtime.CompilerServices;

[Token(Token = "0x200024A")]
public class CallSite : CallSite
{
	[CompilerGenerated]
	[Token(Token = "0x200024B")]
	private sealed class <>c
	{
		[Token(Token = "0x4000420")]
		public static readonly <>c<T> <>9; //Field offset: 0x0
		[Token(Token = "0x4000421")]
		public static Converter<ParameterInfo, ParameterExpression> <>9__20_0; //Field offset: 0x0
		[Token(Token = "0x4000422")]
		public static Converter<ParameterExpression, Expression> <>9__20_1; //Field offset: 0x0
		[Token(Token = "0x4000423")]
		public static Converter<ParameterInfo, ParameterExpression> <>9__21_0; //Field offset: 0x0

		[Address(RVA = "0xF66434", Offset = "0xF66434", Length = "0xD8")]
		[Token(Token = "0x6000B2F")]
		private static <>c() { }

		[Address(RVA = "0xF6650C", Offset = "0xF6650C", Length = "0x8")]
		[Token(Token = "0x6000B30")]
		public <>c() { }

		[Address(RVA = "0xF665FC", Offset = "0xF665FC", Length = "0x90")]
		[Token(Token = "0x6000B33")]
		internal ParameterExpression <CreateCustomNoMatchDelegate>b__21_0(ParameterInfo p) { }

		[Address(RVA = "0xF66514", Offset = "0xF66514", Length = "0x90")]
		[Token(Token = "0x6000B31")]
		internal ParameterExpression <CreateCustomUpdateDelegate>b__20_0(ParameterInfo p) { }

		[Address(RVA = "0xF665A4", Offset = "0xF665A4", Length = "0x58")]
		[Token(Token = "0x6000B32")]
		internal Expression <CreateCustomUpdateDelegate>b__20_1(ParameterExpression p) { }

	}

	[Token(Token = "0x400041E")]
	private static T s_cachedUpdate; //Field offset: 0x0
	[Token(Token = "0x400041F")]
	private static T s_cachedNoMatch; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400041C")]
	public T Target; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400041D")]
	internal T[] Rules; //Field offset: 0x0

	[Token(Token = "0x17000248")]
	public T Update
	{
		[Address(RVA = "0xFA1D84", Offset = "0xFA1D84", Length = "0x58")]
		[Token(Token = "0x6000B22")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xFA1DDC", Offset = "0xFA1DDC", Length = "0x3C")]
	[Token(Token = "0x6000B23")]
	private CallSite`1(CallSiteBinder binder) { }

	[Address(RVA = "0xFA1E18", Offset = "0xFA1E18", Length = "0xC")]
	[Token(Token = "0x6000B24")]
	private CallSite`1() { }

	[Address(RVA = "0xFA208C", Offset = "0xFA208C", Length = "0xF8")]
	[Token(Token = "0x6000B29")]
	internal void AddRule(T newRule) { }

	[Address(RVA = "0xFA3998", Offset = "0xFA3998", Length = "0xC8")]
	[Token(Token = "0x6000B2E")]
	private static Expression Convert(Expression arg, Type type) { }

	[Address(RVA = "0xFA1E64", Offset = "0xFA1E64", Length = "0x184")]
	[Token(Token = "0x6000B26")]
	public static CallSite<T> Create(CallSiteBinder binder) { }

	[Address(RVA = "0xFA366C", Offset = "0xFA366C", Length = "0x32C")]
	[Token(Token = "0x6000B2D")]
	private T CreateCustomNoMatchDelegate(MethodInfo invoke) { }

	[Address(RVA = "0xFA22F0", Offset = "0xFA22F0", Length = "0x137C")]
	[Token(Token = "0x6000B2C")]
	private T CreateCustomUpdateDelegate(MethodInfo invoke) { }

	[Address(RVA = "0xFA1E24", Offset = "0xFA1E24", Length = "0x40")]
	[Token(Token = "0x6000B25")]
	internal CallSite<T> CreateMatchMaker() { }

	[Address(RVA = "0xFA1D84", Offset = "0xFA1D84", Length = "0x58")]
	[Token(Token = "0x6000B22")]
	public T get_Update() { }

	[Address(RVA = "0xFA1FE8", Offset = "0xFA1FE8", Length = "0x70")]
	[Token(Token = "0x6000B27")]
	private T GetUpdateDelegate() { }

	[Address(RVA = "0xFA2058", Offset = "0xFA2058", Length = "0x34")]
	[Token(Token = "0x6000B28")]
	private T GetUpdateDelegate(ref T addr) { }

	[Address(RVA = "0xFA21EC", Offset = "0xFA21EC", Length = "0x104")]
	[Token(Token = "0x6000B2B")]
	internal T MakeUpdateDelegate() { }

	[Address(RVA = "0xFA2184", Offset = "0xFA2184", Length = "0x68")]
	[Token(Token = "0x6000B2A")]
	internal void MoveRule(int i) { }

}

