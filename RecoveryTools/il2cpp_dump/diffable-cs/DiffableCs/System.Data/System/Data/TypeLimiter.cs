namespace System.Data;

[Token(Token = "0x200001F")]
internal sealed class TypeLimiter
{
	[CompilerGenerated]
	[Token(Token = "0x2000022")]
	private sealed class <>c
	{
		[Token(Token = "0x40000D8")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40000D9")]
		public static Func<DataColumn, Type> <>9__10_0; //Field offset: 0x8
		[Token(Token = "0x40000DA")]
		public static Func<DataTable, IEnumerable`1<Type>> <>9__11_0; //Field offset: 0x10

		[Address(RVA = "0x146D944", Offset = "0x146D944", Length = "0x5C")]
		[Token(Token = "0x600030B")]
		private static <>c() { }

		[Address(RVA = "0x146D9A0", Offset = "0x146D9A0", Length = "0x8")]
		[Token(Token = "0x600030C")]
		public <>c() { }

		[Address(RVA = "0x146D9A8", Offset = "0x146D9A8", Length = "0x14")]
		[Token(Token = "0x600030D")]
		internal Type <GetPreviouslyDeclaredDataTypes>b__10_0(DataColumn column) { }

		[Address(RVA = "0x146D9BC", Offset = "0x146D9BC", Length = "0x8")]
		[Token(Token = "0x600030E")]
		internal IEnumerable<Type> <GetPreviouslyDeclaredDataTypes>b__11_0(DataTable table) { }

	}

	[Token(Token = "0x2000020")]
	private sealed class Scope : IDisposable
	{
		[CompilerGenerated]
		[Token(Token = "0x2000021")]
		private sealed class <>c
		{
			[Token(Token = "0x40000D6")]
			public static readonly <>c <>9; //Field offset: 0x0
			[Token(Token = "0x40000D7")]
			public static Func<Type, Boolean> <>9__3_0; //Field offset: 0x8

			[Address(RVA = "0x146D8AC", Offset = "0x146D8AC", Length = "0x5C")]
			[Token(Token = "0x6000308")]
			private static <>c() { }

			[Address(RVA = "0x146D908", Offset = "0x146D908", Length = "0x8")]
			[Token(Token = "0x6000309")]
			public <>c() { }

			[Address(RVA = "0x146D910", Offset = "0x146D910", Length = "0x34")]
			[Token(Token = "0x600030A")]
			internal bool <.ctor>b__3_0(Type type) { }

		}

		[Token(Token = "0x40000D3")]
		private static readonly HashSet<Type> s_allowedTypes; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000D4")]
		private HashSet<Type> m_allowedTypes; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Nullable(2)]
		[Token(Token = "0x40000D5")]
		private readonly Scope m_previousScope; //Field offset: 0x18

		[Address(RVA = "0x146D084", Offset = "0x146D084", Length = "0x828")]
		[Token(Token = "0x6000307")]
		private static Scope() { }

		[Address(RVA = "0x146CA44", Offset = "0x146CA44", Length = "0x168")]
		[Token(Token = "0x6000303")]
		internal Scope(Scope previousScope, IEnumerable<Type> allowedTypes) { }

		[Address(RVA = "0x146CE00", Offset = "0x146CE00", Length = "0xCC")]
		[Token(Token = "0x6000304")]
		public override void Dispose() { }

		[Address(RVA = "0x146C664", Offset = "0x146C664", Length = "0x18C")]
		[Token(Token = "0x6000305")]
		public bool IsAllowedType(Type type) { }

		[Address(RVA = "0x146CECC", Offset = "0x146CECC", Length = "0x1B8")]
		[Token(Token = "0x6000306")]
		private static bool IsTypeUnconditionallyAllowed(Type type) { }

	}

	[Nullable(2)]
	[ThreadStatic]
	[Token(Token = "0x40000D1")]
	private static Scope s_activeScope; //Field offset: 0x80000000
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D2")]
	private Scope m_instanceScope; //Field offset: 0x10

	[Token(Token = "0x17000070")]
	private static bool IsTypeLimitingDisabled
	{
		[Address(RVA = "0x146C4E4", Offset = "0x146C4E4", Length = "0x78")]
		[Token(Token = "0x60002FC")]
		private get { } //Length: 120
	}

	[Address(RVA = "0x146C4BC", Offset = "0x146C4BC", Length = "0x28")]
	[Token(Token = "0x60002FB")]
	private TypeLimiter(Scope scope) { }

	[Address(RVA = "0x146C55C", Offset = "0x146C55C", Length = "0x70")]
	[NullableContext(2)]
	[Token(Token = "0x60002FD")]
	public static TypeLimiter Capture() { }

	[Address(RVA = "0x146C5CC", Offset = "0x146C5CC", Length = "0x98")]
	[NullableContext(2)]
	[Token(Token = "0x60002FE")]
	public static void EnsureTypeIsAllowed(Type type, TypeLimiter capturedLimiter = null) { }

	[Address(RVA = "0x146C7F0", Offset = "0x146C7F0", Length = "0xB8")]
	[Token(Token = "0x60002FF")]
	public static IDisposable EnterRestrictedScope(DataSet dataSet) { }

	[Address(RVA = "0x146CBAC", Offset = "0x146CBAC", Length = "0xB8")]
	[Token(Token = "0x6000300")]
	public static IDisposable EnterRestrictedScope(DataTable dataTable) { }

	[Address(RVA = "0x146C4E4", Offset = "0x146C4E4", Length = "0x78")]
	[Token(Token = "0x60002FC")]
	private static bool get_IsTypeLimitingDisabled() { }

	[Address(RVA = "0x146CC64", Offset = "0x146CC64", Length = "0x19C")]
	[Token(Token = "0x6000301")]
	private static IEnumerable<Type> GetPreviouslyDeclaredDataTypes(DataTable dataTable) { }

	[Address(RVA = "0x146C8A8", Offset = "0x146C8A8", Length = "0x19C")]
	[Token(Token = "0x6000302")]
	private static IEnumerable<Type> GetPreviouslyDeclaredDataTypes(DataSet dataSet) { }

}

