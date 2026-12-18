namespace Unity.Properties.Internal;

[Token(Token = "0x20000A2")]
internal class ReflectedPropertyBagProvider
{
	[CompilerGenerated]
	[Token(Token = "0x20000A3")]
	private sealed class <>c
	{
		[Token(Token = "0x400016B")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400016C")]
		public static Func<MethodInfo, Boolean> <>9__10_0; //Field offset: 0x8
		[Token(Token = "0x400016D")]
		public static Func<MemberInfo, Int32> <>9__22_0; //Field offset: 0x10

		[Address(RVA = "0x1AC2E7C", Offset = "0x1AC2E7C", Length = "0x5C")]
		[Token(Token = "0x600033A")]
		private static <>c() { }

		[Address(RVA = "0x1AC2ED8", Offset = "0x1AC2ED8", Length = "0x8")]
		[Token(Token = "0x600033B")]
		public <>c() { }

		[Address(RVA = "0x1AC2EE0", Offset = "0x1AC2EE0", Length = "0x88")]
		[Token(Token = "0x600033C")]
		internal bool <.ctor>b__10_0(MethodInfo x) { }

		[Address(RVA = "0x1AC2F68", Offset = "0x1AC2F68", Length = "0x24")]
		[Token(Token = "0x600033D")]
		internal int <GetPropertyMembers>b__22_0(MemberInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000A4")]
	private sealed class <GetPropertyMembers>d__22 : IEnumerable<MemberInfo>, IEnumerable, IEnumerator<MemberInfo>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400016E")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400016F")]
		private MemberInfo <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000170")]
		private int <>l__initialThreadId; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000171")]
		private Type type; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000172")]
		public Type <>3__type; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000173")]
		private IOrderedEnumerable<MemberInfo> <members>5__1; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000174")]
		private IEnumerator<MemberInfo> <>s__2; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000175")]
		private MemberInfo <member>5__3; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000176")]
		private bool <hasDontCreatePropertyAttribute>5__4; //Field offset: 0x50
		[FieldOffset(Offset = "0x51")]
		[Token(Token = "0x4000177")]
		private bool <hasCreatePropertyAttribute>5__5; //Field offset: 0x51
		[FieldOffset(Offset = "0x52")]
		[Token(Token = "0x4000178")]
		private bool <hasNonSerializedAttribute>5__6; //Field offset: 0x52
		[FieldOffset(Offset = "0x53")]
		[Token(Token = "0x4000179")]
		private bool <hasSerializedFieldAttribute>5__7; //Field offset: 0x53
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400017A")]
		private bool <hasSerializeReferenceAttribute>5__8; //Field offset: 0x54
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400017B")]
		private FieldInfo <field>5__9; //Field offset: 0x58

		[Token(Token = "0x17000096")]
		private override MemberInfo System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.Current
		{
			[Address(RVA = "0x1AC376C", Offset = "0x1AC376C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000342")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000097")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1AC37AC", Offset = "0x1AC37AC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000344")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1AC2C10", Offset = "0x1AC2C10", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x600033E")]
		public <GetPropertyMembers>d__22(int <>1__state) { }

		[Address(RVA = "0x1AC36BC", Offset = "0x1AC36BC", Length = "0xB0")]
		[Token(Token = "0x6000341")]
		private void <>m__Finally1() { }

		[Address(RVA = "0x1AC2FA8", Offset = "0x1AC2FA8", Length = "0x714")]
		[Token(Token = "0x6000340")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1AC37B4", Offset = "0x1AC37B4", Length = "0x9C")]
		[DebuggerHidden]
		[Token(Token = "0x6000345")]
		private override IEnumerator<MemberInfo> System.Collections.Generic.IEnumerable<System.Reflection.MemberInfo>.GetEnumerator() { }

		[Address(RVA = "0x1AC376C", Offset = "0x1AC376C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000342")]
		private override MemberInfo System.Collections.Generic.IEnumerator<System.Reflection.MemberInfo>.get_Current() { }

		[Address(RVA = "0x1AC3850", Offset = "0x1AC3850", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000346")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x1AC37AC", Offset = "0x1AC37AC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000344")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1AC3774", Offset = "0x1AC3774", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000343")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1AC2F8C", Offset = "0x1AC2F8C", Length = "0x1C")]
		[DebuggerHidden]
		[Token(Token = "0x600033F")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000161")]
	private readonly MethodInfo m_CreatePropertyMethod; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000162")]
	private readonly MethodInfo m_CreatePropertyBagMethod; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000163")]
	private readonly MethodInfo m_CreateIndexedCollectionPropertyBagMethod; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000164")]
	private readonly MethodInfo m_CreateSetPropertyBagMethod; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000165")]
	private readonly MethodInfo m_CreateKeyValueCollectionPropertyBagMethod; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000166")]
	private readonly MethodInfo m_CreateKeyValuePairPropertyBagMethod; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000167")]
	private readonly MethodInfo m_CreateArrayPropertyBagMethod; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000168")]
	private readonly MethodInfo m_CreateListPropertyBagMethod; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000169")]
	private readonly MethodInfo m_CreateHashSetPropertyBagMethod; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400016A")]
	private readonly MethodInfo m_CreateDictionaryPropertyBagMethod; //Field offset: 0x58

	[Address(RVA = "0x1AC25E8", Offset = "0x1AC25E8", Length = "0x3AC")]
	[Token(Token = "0x600032B")]
	public ReflectedPropertyBagProvider() { }

	[Address(RVA = "0xF4BB20", Offset = "0xF4BB20", Length = "0x50")]
	[Preserve]
	[Token(Token = "0x6000333")]
	private IPropertyBag<TElement[]> CreateArrayPropertyBag() { }

	[Address(RVA = "0xF4BB70", Offset = "0xF4BB70", Length = "0x50")]
	[Preserve]
	[Token(Token = "0x6000336")]
	private IPropertyBag<Dictionary`2<TKey, TValue>> CreateDictionaryPropertyBag() { }

	[Address(RVA = "0xF4BBC0", Offset = "0xF4BBC0", Length = "0x50")]
	[Preserve]
	[Token(Token = "0x6000335")]
	private IPropertyBag<HashSet`1<TElement>> CreateHashSetPropertyBag() { }

	[Address(RVA = "0xF4BC10", Offset = "0xF4BC10", Length = "0x50")]
	[Preserve]
	[Token(Token = "0x600032F")]
	private IPropertyBag<TList> CreateIndexedCollectionPropertyBag() { }

	[Address(RVA = "0xF4BC60", Offset = "0xF4BC60", Length = "0x50")]
	[Preserve]
	[Token(Token = "0x6000331")]
	private IPropertyBag<TDictionary> CreateKeyValueCollectionPropertyBag() { }

	[Address(RVA = "0xF4BCB0", Offset = "0xF4BCB0", Length = "0x50")]
	[Preserve]
	[Token(Token = "0x6000332")]
	private IPropertyBag<KeyValuePair`2<TKey, TValue>> CreateKeyValuePairPropertyBag() { }

	[Address(RVA = "0xF4BD00", Offset = "0xF4BD00", Length = "0x50")]
	[Preserve]
	[Token(Token = "0x6000334")]
	private IPropertyBag<List`1<TElement>> CreateListPropertyBag() { }

	[Address(RVA = "0xF4BD50", Offset = "0xF4BD50", Length = "0x158")]
	[Preserve]
	[Token(Token = "0x600032E")]
	private void CreateProperty(IMemberInfo member, ReflectedPropertyBag<TContainer> propertyBag) { }

	[Address(RVA = "0x1AC2994", Offset = "0x1AC2994", Length = "0x124")]
	[Token(Token = "0x600032C")]
	public IPropertyBag CreatePropertyBag(Type type) { }

	[Address(RVA = "0xF4BEA8", Offset = "0xF4BEA8", Length = "0x1274")]
	[Token(Token = "0x600032D")]
	public IPropertyBag<TContainer> CreatePropertyBag() { }

	[Address(RVA = "0xF4D11C", Offset = "0xF4D11C", Length = "0x50")]
	[Preserve]
	[Token(Token = "0x6000330")]
	private IPropertyBag<TSet> CreateSetPropertyBag() { }

	[Address(RVA = "0x1AC2B9C", Offset = "0x1AC2B9C", Length = "0x74")]
	[IteratorStateMachine(typeof(<GetPropertyMembers>d__22))]
	[Token(Token = "0x6000337")]
	private static IEnumerable<MemberInfo> GetPropertyMembers(Type type) { }

	[Address(RVA = "0x1AC2C44", Offset = "0x1AC2C44", Length = "0x144")]
	[Token(Token = "0x6000338")]
	private static bool IsValidMember(MemberInfo memberInfo) { }

	[Address(RVA = "0x1AC2D88", Offset = "0x1AC2D88", Length = "0xF4")]
	[Token(Token = "0x6000339")]
	private static bool IsValidPropertyType(Type type) { }

}

