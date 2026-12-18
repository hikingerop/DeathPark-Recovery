namespace Unity.Properties;

[Extension]
[Token(Token = "0x2000066")]
public static class TypeUtility
{
	[CompilerGenerated]
	[Token(Token = "0x200006D")]
	private sealed class <>c
	{
		[Token(Token = "0x400015C")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1ABFC74", Offset = "0x1ABFC74", Length = "0x5C")]
		[Token(Token = "0x6000260")]
		private static <>c() { }

		[Address(RVA = "0x1ABFCD0", Offset = "0x1ABFCD0", Length = "0x8")]
		[Token(Token = "0x6000261")]
		public <>c() { }

		[Address(RVA = "0x1ABFCD8", Offset = "0x1ABFCD8", Length = "0x54")]
		[Token(Token = "0x6000262")]
		internal StringBuilder <.cctor>b__11_0() { }

		[Address(RVA = "0x1ABFD2C", Offset = "0x1ABFD2C", Length = "0x18")]
		[Token(Token = "0x6000263")]
		internal void <.cctor>b__11_1(StringBuilder sb) { }

		[Address(RVA = "0x1ABFD44", Offset = "0x1ABFD44", Length = "0x18")]
		[Token(Token = "0x6000264")]
		internal string <.cctor>b__11_2() { }

	}

	[Token(Token = "0x200006B")]
	private struct Cache
	{
		[Token(Token = "0x400015A")]
		public static ITypeConstructor<T> TypeConstructor; //Field offset: 0x0

	}

	[Token(Token = "0x2000067")]
	private interface ITypeConstructor
	{

		[Token(Token = "0x1700004D")]
		public bool CanBeInstantiated
		{
			[Token(Token = "0x600024E")]
			 get { } //Length: 0
		}

		[Token(Token = "0x600024E")]
		public bool get_CanBeInstantiated() { }

		[Token(Token = "0x600024F")]
		public object Instantiate() { }

	}

	[Token(Token = "0x2000068")]
	private interface ITypeConstructor : ITypeConstructor
	{

		[Token(Token = "0x6000250")]
		public T Instantiate() { }

		[Token(Token = "0x6000251")]
		public void SetExplicitConstructor(Func<T> constructor) { }

	}

	[Token(Token = "0x200006A")]
	private class NonConstructable : ITypeConstructor
	{

		[Token(Token = "0x1700004F")]
		private override bool Unity.Properties.TypeUtility.ITypeConstructor.CanBeInstantiated
		{
			[Address(RVA = "0x1ABFC20", Offset = "0x1ABFC20", Length = "0x8")]
			[Token(Token = "0x600025B")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1ABF824", Offset = "0x1ABF824", Length = "0x8")]
		[Token(Token = "0x600025D")]
		public NonConstructable() { }

		[Address(RVA = "0x1ABFC28", Offset = "0x1ABFC28", Length = "0x4C")]
		[Token(Token = "0x600025C")]
		public override object Instantiate() { }

		[Address(RVA = "0x1ABFC20", Offset = "0x1ABFC20", Length = "0x8")]
		[Token(Token = "0x600025B")]
		private override bool Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated() { }

	}

	[Token(Token = "0x2000069")]
	private class TypeConstructor : ITypeConstructor<T>, ITypeConstructor
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000157")]
		private Func<T> m_ExplicitConstructor; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000158")]
		private Func<T> m_ImplicitConstructor; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000159")]
		private IConstructor<T> m_OverrideConstructor; //Field offset: 0x0

		[Token(Token = "0x1700004E")]
		private override bool Unity.Properties.TypeUtility.ITypeConstructor.CanBeInstantiated
		{
			[Address(RVA = "0x107A2F8", Offset = "0x107A2F8", Length = "0x138")]
			[Token(Token = "0x6000252")]
			private get { } //Length: 312
		}

		[Address(RVA = "0x107A430", Offset = "0x107A430", Length = "0xE8")]
		[Token(Token = "0x6000253")]
		public TypeConstructor`1() { }

		[Address(RVA = "0x107A8F8", Offset = "0x107A8F8", Length = "0xCC")]
		[Token(Token = "0x6000257")]
		private static T CreateClassInstance() { }

		[Address(RVA = "0x107A7A4", Offset = "0x107A7A4", Length = "0x154")]
		[Token(Token = "0x6000256")]
		private static T CreateScriptableObjectInstance() { }

		[Address(RVA = "0x107A764", Offset = "0x107A764", Length = "0x40")]
		[Token(Token = "0x6000255")]
		private static T CreateValueTypeInstance() { }

		[Address(RVA = "0x107A9C4", Offset = "0x107A9C4", Length = "0x8")]
		[Token(Token = "0x6000258")]
		public override void SetExplicitConstructor(Func<T> constructor) { }

		[Address(RVA = "0x107A518", Offset = "0x107A518", Length = "0x24C")]
		[Token(Token = "0x6000254")]
		private void SetImplicitConstructor() { }

		[Address(RVA = "0x107A2F8", Offset = "0x107A2F8", Length = "0x138")]
		[Token(Token = "0x6000252")]
		private override bool Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated() { }

		[Address(RVA = "0x107AD20", Offset = "0x107AD20", Length = "0x120")]
		[Token(Token = "0x600025A")]
		private override object Unity.Properties.TypeUtility.ITypeConstructor.Instantiate() { }

		[Address(RVA = "0x107A9CC", Offset = "0x107A9CC", Length = "0x354")]
		[Token(Token = "0x6000259")]
		private override T Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate() { }

	}

	[Token(Token = "0x200006C")]
	private class TypeConstructorVisitor : ITypeVisitor
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400015B")]
		public ITypeConstructor TypeConstructor; //Field offset: 0x10

		[Address(RVA = "0x1ABF81C", Offset = "0x1ABF81C", Length = "0x8")]
		[Token(Token = "0x600025F")]
		public TypeConstructorVisitor() { }

		[Address(RVA = "0xF628B8", Offset = "0xF628B8", Length = "0x68")]
		[Token(Token = "0x600025E")]
		public override void Visit() { }

	}

	[Token(Token = "0x4000152")]
	private static readonly ConcurrentDictionary<Type, ITypeConstructor> s_TypeConstructors; //Field offset: 0x0
	[Token(Token = "0x4000153")]
	private static readonly MethodInfo s_CreateTypeConstructor; //Field offset: 0x8
	[Token(Token = "0x4000154")]
	private static readonly ConcurrentDictionary<Type, String> s_CachedResolvedName; //Field offset: 0x10
	[Token(Token = "0x4000155")]
	private static readonly ObjectPool<StringBuilder> s_Builders; //Field offset: 0x18
	[Token(Token = "0x4000156")]
	private static readonly object syncedPoolObject; //Field offset: 0x20

	[Address(RVA = "0x1ABE7B4", Offset = "0x1ABE7B4", Length = "0x40C")]
	[Token(Token = "0x6000239")]
	private static TypeUtility() { }

	[Address(RVA = "0xF5A4BC", Offset = "0xF5A4BC", Length = "0xCC")]
	[Token(Token = "0x6000242")]
	public static bool CanBeInstantiated() { }

	[Address(RVA = "0x1ABF8E4", Offset = "0x1ABF8E4", Length = "0xCC")]
	[Token(Token = "0x6000241")]
	public static bool CanBeInstantiated(Type type) { }

	[Address(RVA = "0xF5A588", Offset = "0xF5A588", Length = "0x14C")]
	[Token(Token = "0x600024C")]
	private static void CheckCanBeInstantiated(ITypeConstructor<T> constructor) { }

	[Address(RVA = "0x1ABFAF0", Offset = "0x1ABFAF0", Length = "0x130")]
	[Token(Token = "0x600024D")]
	private static void CheckCanBeInstantiated(ITypeConstructor constructor, Type type) { }

	[Address(RVA = "0x1ABF9B0", Offset = "0x1ABF9B0", Length = "0x140")]
	[Token(Token = "0x600024B")]
	private static void CheckIsAssignableFrom(Type type, Type derivedType) { }

	[Address(RVA = "0xF5A6D4", Offset = "0xF5A6D4", Length = "0x128")]
	[Token(Token = "0x600023E")]
	private static ITypeConstructor<T> CreateTypeConstructor() { }

	[Address(RVA = "0x1ABF5A4", Offset = "0x1ABF5A4", Length = "0x278")]
	[Preserve]
	[Token(Token = "0x600023D")]
	private static ITypeConstructor CreateTypeConstructor(Type type) { }

	[Address(RVA = "0x1ABF4BC", Offset = "0x1ABF4BC", Length = "0xE8")]
	[Extension]
	[Token(Token = "0x600023C")]
	public static Type GetRootType(Type type) { }

	[Address(RVA = "0x1ABF82C", Offset = "0x1ABF82C", Length = "0xB8")]
	[Token(Token = "0x600023F")]
	private static ITypeConstructor GetTypeConstructor(Type type) { }

	[Address(RVA = "0xF5A7FC", Offset = "0xF5A7FC", Length = "0xA0")]
	[Token(Token = "0x6000240")]
	private static ITypeConstructor<T> GetTypeConstructor() { }

	[Address(RVA = "0x1ABECE0", Offset = "0x1ABECE0", Length = "0x7DC")]
	[Token(Token = "0x600023B")]
	private static string GetTypeDisplayName(Type type, IReadOnlyList<Type> args, ref int argIndex) { }

	[Address(RVA = "0x1ABEBC0", Offset = "0x1ABEBC0", Length = "0x120")]
	[Token(Token = "0x600023A")]
	public static string GetTypeDisplayName(Type type) { }

	[Address(RVA = "0xF5A89C", Offset = "0xF5A89C", Length = "0x17C")]
	[Token(Token = "0x6000244")]
	public static T Instantiate() { }

	[Address(RVA = "0xF5AA18", Offset = "0xF5AA18", Length = "0x1F4")]
	[Token(Token = "0x6000246")]
	public static T Instantiate(Type derivedType) { }

	[Address(RVA = "0xF5AC0C", Offset = "0xF5AC0C", Length = "0x45C")]
	[Token(Token = "0x6000248")]
	public static TArray InstantiateArray(int count = 0) { }

	[Address(RVA = "0xF5B068", Offset = "0xF5B068", Length = "0x460")]
	[Token(Token = "0x600024A")]
	public static TArray InstantiateArray(Type derivedType, int count = 0) { }

	[Address(RVA = "0xF5B4C8", Offset = "0xF5B4C8", Length = "0xE8")]
	[Token(Token = "0x6000243")]
	public static void SetExplicitInstantiationMethod(Func<T> constructor) { }

	[Address(RVA = "0xF5B5B0", Offset = "0xF5B5B0", Length = "0x21C")]
	[Token(Token = "0x6000245")]
	public static bool TryInstantiate(out T instance) { }

	[Address(RVA = "0xF5B7CC", Offset = "0xF5B7CC", Length = "0x280")]
	[Token(Token = "0x6000247")]
	public static bool TryInstantiate(Type derivedType, out T value) { }

	[Address(RVA = "0xF5BA4C", Offset = "0xF5BA4C", Length = "0x384")]
	[Token(Token = "0x6000249")]
	public static bool TryInstantiateArray(int count, out TArray instance) { }

}

