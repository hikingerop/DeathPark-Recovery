namespace System.Dynamic;

[Token(Token = "0x2000266")]
public sealed class ExpandoObject : IDynamicMetaObjectProvider, IDictionary<String, Object>, ICollection<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable, INotifyPropertyChanged
{
	[CompilerGenerated]
	[Token(Token = "0x2000271")]
	private sealed class <GetExpandoEnumerator>d__51 : IEnumerator<KeyValuePair`2<String, Object>>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000475")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000476")]
		private KeyValuePair<String, Object> <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000477")]
		public ExpandoObject <>4__this; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000478")]
		public int version; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000479")]
		public ExpandoData data; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400047A")]
		private int <i>5__2; //Field offset: 0x40

		[Token(Token = "0x17000279")]
		private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
		{
			[Address(RVA = "0x141CD48", Offset = "0x141CD48", Length = "0xC")]
			[DebuggerHidden]
			[Token(Token = "0x6000C37")]
			private get { } //Length: 12
		}

		[Token(Token = "0x1700027A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x141CD8C", Offset = "0x141CD8C", Length = "0x5C")]
			[DebuggerHidden]
			[Token(Token = "0x6000C39")]
			private get { } //Length: 92
		}

		[Address(RVA = "0x141CB78", Offset = "0x141CB78", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000C34")]
		public <GetExpandoEnumerator>d__51(int <>1__state) { }

		[Address(RVA = "0x141CBA4", Offset = "0x141CBA4", Length = "0x1A4")]
		[Token(Token = "0x6000C36")]
		private override bool MoveNext() { }

		[Address(RVA = "0x141CD48", Offset = "0x141CD48", Length = "0xC")]
		[DebuggerHidden]
		[Token(Token = "0x6000C37")]
		private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

		[Address(RVA = "0x141CD8C", Offset = "0x141CD8C", Length = "0x5C")]
		[DebuggerHidden]
		[Token(Token = "0x6000C39")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x141CD54", Offset = "0x141CD54", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000C38")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x141CBA0", Offset = "0x141CBA0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000C35")]
		private override void System.IDisposable.Dispose() { }

	}

	[DefaultMember("Item")]
	[Token(Token = "0x2000270")]
	private class ExpandoData
	{
		[Token(Token = "0x4000471")]
		internal static ExpandoData Empty; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000472")]
		internal readonly ExpandoClass Class; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000473")]
		private readonly Object[] _dataArray; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000474")]
		private int _version; //Field offset: 0x20

		[Token(Token = "0x17000276")]
		internal object Item
		{
			[Address(RVA = "0x141A868", Offset = "0x141A868", Length = "0x30")]
			[Token(Token = "0x6000C2B")]
			internal get { } //Length: 48
			[Address(RVA = "0x141C7CC", Offset = "0x141C7CC", Length = "0x70")]
			[Token(Token = "0x6000C2C")]
			internal set { } //Length: 112
		}

		[Token(Token = "0x17000278")]
		internal int Length
		{
			[Address(RVA = "0x141C844", Offset = "0x141C844", Length = "0x18")]
			[Token(Token = "0x6000C2E")]
			internal get { } //Length: 24
		}

		[Token(Token = "0x17000277")]
		internal int Version
		{
			[Address(RVA = "0x141C83C", Offset = "0x141C83C", Length = "0x8")]
			[Token(Token = "0x6000C2D")]
			internal get { } //Length: 8
		}

		[Address(RVA = "0x141CB20", Offset = "0x141CB20", Length = "0x58")]
		[Token(Token = "0x6000C33")]
		private static ExpandoData() { }

		[Address(RVA = "0x141C85C", Offset = "0x141C85C", Length = "0xDC")]
		[Token(Token = "0x6000C2F")]
		private ExpandoData() { }

		[Address(RVA = "0x141C938", Offset = "0x141C938", Length = "0x3C")]
		[Token(Token = "0x6000C30")]
		internal ExpandoData(ExpandoClass klass, Object[] data, int version) { }

		[Address(RVA = "0x141A868", Offset = "0x141A868", Length = "0x30")]
		[Token(Token = "0x6000C2B")]
		internal object get_Item(int index) { }

		[Address(RVA = "0x141C844", Offset = "0x141C844", Length = "0x18")]
		[Token(Token = "0x6000C2E")]
		internal int get_Length() { }

		[Address(RVA = "0x141C83C", Offset = "0x141C83C", Length = "0x8")]
		[Token(Token = "0x6000C2D")]
		internal int get_Version() { }

		[Address(RVA = "0x141CB14", Offset = "0x141CB14", Length = "0xC")]
		[Token(Token = "0x6000C32")]
		private static int GetAlignedSize(int len) { }

		[Address(RVA = "0x141C7CC", Offset = "0x141C7CC", Length = "0x70")]
		[Token(Token = "0x6000C2C")]
		internal void set_Item(int index, object value) { }

		[Address(RVA = "0x141C974", Offset = "0x141C974", Length = "0x1A0")]
		[Token(Token = "0x6000C31")]
		internal ExpandoData UpdateClass(ExpandoClass newClass) { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(KeyCollectionDebugView))]
	[Token(Token = "0x2000268")]
	private class KeyCollection : ICollection<String>, IEnumerable<String>, IEnumerable
	{
		[CompilerGenerated]
		[Token(Token = "0x2000269")]
		private sealed class <GetEnumerator>d__15 : IEnumerator<String>, IDisposable, IEnumerator
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400045A")]
			private int <>1__state; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400045B")]
			private string <>2__current; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400045C")]
			public KeyCollection <>4__this; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x400045D")]
			private int <i>5__2; //Field offset: 0x28
			[FieldOffset(Offset = "0x2C")]
			[Token(Token = "0x400045E")]
			private int <n>5__3; //Field offset: 0x2C

			[Token(Token = "0x1700026D")]
			private override string System.Collections.Generic.IEnumerator<System.String>.Current
			{
				[Address(RVA = "0x141A898", Offset = "0x141A898", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x6000C01")]
				private get { } //Length: 8
			}

			[Token(Token = "0x1700026E")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0x141A8D8", Offset = "0x141A8D8", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x6000C03")]
				private get { } //Length: 8
			}

			[Address(RVA = "0x141A6F0", Offset = "0x141A6F0", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x6000BFE")]
			public <GetEnumerator>d__15(int <>1__state) { }

			[Address(RVA = "0x141A71C", Offset = "0x141A71C", Length = "0x14C")]
			[Token(Token = "0x6000C00")]
			private override bool MoveNext() { }

			[Address(RVA = "0x141A898", Offset = "0x141A898", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000C01")]
			private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

			[Address(RVA = "0x141A8D8", Offset = "0x141A8D8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000C03")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0x141A8A0", Offset = "0x141A8A0", Length = "0x38")]
			[DebuggerHidden]
			[Token(Token = "0x6000C02")]
			private override void System.Collections.IEnumerator.Reset() { }

			[Address(RVA = "0x141A718", Offset = "0x141A718", Length = "0x4")]
			[DebuggerHidden]
			[Token(Token = "0x6000BFF")]
			private override void System.IDisposable.Dispose() { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000456")]
		private readonly ExpandoObject _expando; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000457")]
		private readonly int _expandoVersion; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000458")]
		private readonly int _expandoCount; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000459")]
		private readonly ExpandoData _expandoData; //Field offset: 0x20

		[Token(Token = "0x1700026B")]
		public override int Count
		{
			[Address(RVA = "0x141A63C", Offset = "0x141A63C", Length = "0x18")]
			[Token(Token = "0x6000BF9")]
			 get { } //Length: 24
		}

		[Token(Token = "0x1700026C")]
		public override bool IsReadOnly
		{
			[Address(RVA = "0x141A654", Offset = "0x141A654", Length = "0x8")]
			[Token(Token = "0x6000BFA")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1419064", Offset = "0x1419064", Length = "0xF4")]
		[Token(Token = "0x6000BF3")]
		internal KeyCollection(ExpandoObject expando) { }

		[Address(RVA = "0x141A26C", Offset = "0x141A26C", Length = "0x28")]
		[Token(Token = "0x6000BF5")]
		public override void Add(string item) { }

		[Address(RVA = "0x141A20C", Offset = "0x141A20C", Length = "0x60")]
		[Token(Token = "0x6000BF4")]
		private void CheckVersion() { }

		[Address(RVA = "0x141A294", Offset = "0x141A294", Length = "0x28")]
		[Token(Token = "0x6000BF6")]
		public override void Clear() { }

		[Address(RVA = "0x141A2BC", Offset = "0x141A2BC", Length = "0xF8")]
		[Token(Token = "0x6000BF7")]
		public override bool Contains(string item) { }

		[Address(RVA = "0x141A3B4", Offset = "0x141A3B4", Length = "0x288")]
		[Token(Token = "0x6000BF8")]
		public override void CopyTo(String[] array, int arrayIndex) { }

		[Address(RVA = "0x141A63C", Offset = "0x141A63C", Length = "0x18")]
		[Token(Token = "0x6000BF9")]
		public override int get_Count() { }

		[Address(RVA = "0x141A654", Offset = "0x141A654", Length = "0x8")]
		[Token(Token = "0x6000BFA")]
		public override bool get_IsReadOnly() { }

		[Address(RVA = "0x141A684", Offset = "0x141A684", Length = "0x68")]
		[IteratorStateMachine(typeof(<GetEnumerator>d__15))]
		[Token(Token = "0x6000BFC")]
		public override IEnumerator<String> GetEnumerator() { }

		[Address(RVA = "0x141A65C", Offset = "0x141A65C", Length = "0x28")]
		[Token(Token = "0x6000BFB")]
		public override bool Remove(string item) { }

		[Address(RVA = "0x141A6EC", Offset = "0x141A6EC", Length = "0x4")]
		[Token(Token = "0x6000BFD")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[Token(Token = "0x2000267")]
	private sealed class KeyCollectionDebugView
	{

	}

	[Token(Token = "0x200026D")]
	private class MetaExpando : DynamicMetaObject
	{
		[CompilerGenerated]
		[Token(Token = "0x200026E")]
		private sealed class <>c__DisplayClass3_0
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000468")]
			public InvokeMemberBinder binder; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000469")]
			public DynamicMetaObject[] args; //Field offset: 0x18

			[Address(RVA = "0x141BCF0", Offset = "0x141BCF0", Length = "0x8")]
			[Token(Token = "0x6000C21")]
			public <>c__DisplayClass3_0() { }

			[Address(RVA = "0x141C580", Offset = "0x141C580", Length = "0x28")]
			[Token(Token = "0x6000C22")]
			internal DynamicMetaObject <BindInvokeMember>b__0(DynamicMetaObject value) { }

		}

		[CompilerGenerated]
		[Token(Token = "0x200026F")]
		private sealed class <GetDynamicMemberNames>d__6 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IDisposable, IEnumerator
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400046A")]
			private int <>1__state; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400046B")]
			private string <>2__current; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x400046C")]
			private int <>l__initialThreadId; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x400046D")]
			public MetaExpando <>4__this; //Field offset: 0x28
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x400046E")]
			private ExpandoData <expandoData>5__2; //Field offset: 0x30
			[FieldOffset(Offset = "0x38")]
			[Token(Token = "0x400046F")]
			private ExpandoClass <klass>5__3; //Field offset: 0x38
			[FieldOffset(Offset = "0x40")]
			[Token(Token = "0x4000470")]
			private int <i>5__4; //Field offset: 0x40

			[Token(Token = "0x17000274")]
			private override string System.Collections.Generic.IEnumerator<System.String>.Current
			{
				[Address(RVA = "0x141C6E4", Offset = "0x141C6E4", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x6000C26")]
				private get { } //Length: 8
			}

			[Token(Token = "0x17000275")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0x141C724", Offset = "0x141C724", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x6000C28")]
				private get { } //Length: 8
			}

			[Address(RVA = "0x141C47C", Offset = "0x141C47C", Length = "0x34")]
			[DebuggerHidden]
			[Token(Token = "0x6000C23")]
			public <GetDynamicMemberNames>d__6(int <>1__state) { }

			[Address(RVA = "0x141C5AC", Offset = "0x141C5AC", Length = "0x138")]
			[Token(Token = "0x6000C25")]
			private override bool MoveNext() { }

			[Address(RVA = "0x141C72C", Offset = "0x141C72C", Length = "0x9C")]
			[DebuggerHidden]
			[Token(Token = "0x6000C29")]
			private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

			[Address(RVA = "0x141C6E4", Offset = "0x141C6E4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000C26")]
			private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

			[Address(RVA = "0x141C7C8", Offset = "0x141C7C8", Length = "0x4")]
			[DebuggerHidden]
			[Token(Token = "0x6000C2A")]
			private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[Address(RVA = "0x141C724", Offset = "0x141C724", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000C28")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0x141C6EC", Offset = "0x141C6EC", Length = "0x38")]
			[DebuggerHidden]
			[Token(Token = "0x6000C27")]
			private override void System.Collections.IEnumerator.Reset() { }

			[Address(RVA = "0x141C5A8", Offset = "0x141C5A8", Length = "0x4")]
			[DebuggerHidden]
			[Token(Token = "0x6000C24")]
			private override void System.IDisposable.Dispose() { }

		}


		[Token(Token = "0x17000273")]
		public ExpandoObject Value
		{
			[Address(RVA = "0x141B748", Offset = "0x141B748", Length = "0x64")]
			[Token(Token = "0x6000C20")]
			 get { } //Length: 100
		}

		[Address(RVA = "0x141B0F8", Offset = "0x141B0F8", Length = "0xA8")]
		[Token(Token = "0x6000C15")]
		public MetaExpando(Expression expression, ExpandoObject value) { }

		[Address(RVA = "0x141B894", Offset = "0x141B894", Length = "0x28C")]
		[Token(Token = "0x6000C1C")]
		private DynamicMetaObject AddDynamicTestAndDefer(DynamicMetaObjectBinder binder, ExpandoClass klass, ExpandoClass originalClass, DynamicMetaObject succeeds) { }

		[Address(RVA = "0x141C174", Offset = "0x141C174", Length = "0x294")]
		[Token(Token = "0x6000C1A")]
		public virtual DynamicMetaObject BindDeleteMember(DeleteMemberBinder binder) { }

		[Address(RVA = "0x141BB20", Offset = "0x141BB20", Length = "0x98")]
		[Token(Token = "0x6000C17")]
		public virtual DynamicMetaObject BindGetMember(GetMemberBinder binder) { }

		[Address(RVA = "0x141B1A0", Offset = "0x141B1A0", Length = "0x5A8")]
		[Token(Token = "0x6000C16")]
		private DynamicMetaObject BindGetOrInvokeMember(DynamicMetaObjectBinder binder, string name, bool ignoreCase, DynamicMetaObject fallback, Func<DynamicMetaObject, DynamicMetaObject> fallbackInvoke) { }

		[Address(RVA = "0x141BBC8", Offset = "0x141BBC8", Length = "0x128")]
		[Token(Token = "0x6000C18")]
		public virtual DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args) { }

		[Address(RVA = "0x141BD08", Offset = "0x141BD08", Length = "0x3BC")]
		[Token(Token = "0x6000C19")]
		public virtual DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value) { }

		[Address(RVA = "0x141B748", Offset = "0x141B748", Length = "0x64")]
		[Token(Token = "0x6000C20")]
		public ExpandoObject get_Value() { }

		[Address(RVA = "0x141C0C4", Offset = "0x141C0C4", Length = "0xB0")]
		[Token(Token = "0x6000C1D")]
		private ExpandoClass GetClassEnsureIndex(string name, bool caseInsensitive, ExpandoObject obj, out ExpandoClass klass, out int index) { }

		[Address(RVA = "0x141C408", Offset = "0x141C408", Length = "0x74")]
		[IteratorStateMachine(typeof(<GetDynamicMemberNames>d__6))]
		[Token(Token = "0x6000C1B")]
		public virtual IEnumerable<String> GetDynamicMemberNames() { }

		[Address(RVA = "0x141B7AC", Offset = "0x141B7AC", Length = "0xE8")]
		[Token(Token = "0x6000C1E")]
		private Expression GetLimitedSelf() { }

		[Address(RVA = "0x141C4B0", Offset = "0x141C4B0", Length = "0x58")]
		[Token(Token = "0x6000C1F")]
		private BindingRestrictions GetRestrictions() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ValueCollectionDebugView))]
	[Token(Token = "0x200026B")]
	private class ValueCollection : ICollection<Object>, IEnumerable<Object>, IEnumerable
	{
		[CompilerGenerated]
		[Token(Token = "0x200026C")]
		private sealed class <GetEnumerator>d__15 : IEnumerator<Object>, IDisposable, IEnumerator
		{
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000463")]
			private int <>1__state; //Field offset: 0x10
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x4000464")]
			private object <>2__current; //Field offset: 0x18
			[FieldOffset(Offset = "0x20")]
			[Token(Token = "0x4000465")]
			public ValueCollection <>4__this; //Field offset: 0x20
			[FieldOffset(Offset = "0x28")]
			[Token(Token = "0x4000466")]
			private ExpandoData <data>5__2; //Field offset: 0x28
			[FieldOffset(Offset = "0x30")]
			[Token(Token = "0x4000467")]
			private int <i>5__3; //Field offset: 0x30

			[Token(Token = "0x17000271")]
			private override object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[Address(RVA = "0x141B0B0", Offset = "0x141B0B0", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x6000C12")]
				private get { } //Length: 8
			}

			[Token(Token = "0x17000272")]
			private override object System.Collections.IEnumerator.Current
			{
				[Address(RVA = "0x141B0F0", Offset = "0x141B0F0", Length = "0x8")]
				[DebuggerHidden]
				[Token(Token = "0x6000C14")]
				private get { } //Length: 8
			}

			[Address(RVA = "0x141AF60", Offset = "0x141AF60", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x6000C0F")]
			public <GetEnumerator>d__15(int <>1__state) { }

			[Address(RVA = "0x141AF90", Offset = "0x141AF90", Length = "0x120")]
			[Token(Token = "0x6000C11")]
			private override bool MoveNext() { }

			[Address(RVA = "0x141B0B0", Offset = "0x141B0B0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000C12")]
			private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

			[Address(RVA = "0x141B0F0", Offset = "0x141B0F0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000C14")]
			private override object System.Collections.IEnumerator.get_Current() { }

			[Address(RVA = "0x141B0B8", Offset = "0x141B0B8", Length = "0x38")]
			[DebuggerHidden]
			[Token(Token = "0x6000C13")]
			private override void System.Collections.IEnumerator.Reset() { }

			[Address(RVA = "0x141AF8C", Offset = "0x141AF8C", Length = "0x4")]
			[DebuggerHidden]
			[Token(Token = "0x6000C10")]
			private override void System.IDisposable.Dispose() { }

		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400045F")]
		private readonly ExpandoObject _expando; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000460")]
		private readonly int _expandoVersion; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000461")]
		private readonly int _expandoCount; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000462")]
		private readonly ExpandoData _expandoData; //Field offset: 0x20

		[Token(Token = "0x1700026F")]
		public override int Count
		{
			[Address(RVA = "0x141AEB8", Offset = "0x141AEB8", Length = "0x18")]
			[Token(Token = "0x6000C0A")]
			 get { } //Length: 24
		}

		[Token(Token = "0x17000270")]
		public override bool IsReadOnly
		{
			[Address(RVA = "0x141AED0", Offset = "0x141AED0", Length = "0x8")]
			[Token(Token = "0x6000C0B")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x141A8E0", Offset = "0x141A8E0", Length = "0xF4")]
		[Token(Token = "0x6000C04")]
		internal ValueCollection(ExpandoObject expando) { }

		[Address(RVA = "0x141AA34", Offset = "0x141AA34", Length = "0x28")]
		[Token(Token = "0x6000C06")]
		public override void Add(object item) { }

		[Address(RVA = "0x141A9D4", Offset = "0x141A9D4", Length = "0x60")]
		[Token(Token = "0x6000C05")]
		private void CheckVersion() { }

		[Address(RVA = "0x141AA5C", Offset = "0x141AA5C", Length = "0x28")]
		[Token(Token = "0x6000C07")]
		public override void Clear() { }

		[Address(RVA = "0x141AA84", Offset = "0x141AA84", Length = "0x164")]
		[Token(Token = "0x6000C08")]
		public override bool Contains(object item) { }

		[Address(RVA = "0x141ABE8", Offset = "0x141ABE8", Length = "0x284")]
		[Token(Token = "0x6000C09")]
		public override void CopyTo(Object[] array, int arrayIndex) { }

		[Address(RVA = "0x141AEB8", Offset = "0x141AEB8", Length = "0x18")]
		[Token(Token = "0x6000C0A")]
		public override int get_Count() { }

		[Address(RVA = "0x141AED0", Offset = "0x141AED0", Length = "0x8")]
		[Token(Token = "0x6000C0B")]
		public override bool get_IsReadOnly() { }

		[Address(RVA = "0x141AF00", Offset = "0x141AF00", Length = "0x60")]
		[IteratorStateMachine(typeof(<GetEnumerator>d__15))]
		[Token(Token = "0x6000C0D")]
		public override IEnumerator<Object> GetEnumerator() { }

		[Address(RVA = "0x141AED8", Offset = "0x141AED8", Length = "0x28")]
		[Token(Token = "0x6000C0C")]
		public override bool Remove(object item) { }

		[Address(RVA = "0x141AF88", Offset = "0x141AF88", Length = "0x4")]
		[Token(Token = "0x6000C0E")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	[Token(Token = "0x200026A")]
	private sealed class ValueCollectionDebugView
	{

	}

	[Token(Token = "0x400044C")]
	private static readonly MethodInfo s_expandoTryGetValue; //Field offset: 0x0
	[Token(Token = "0x400044D")]
	private static readonly MethodInfo s_expandoTrySetValue; //Field offset: 0x8
	[Token(Token = "0x400044E")]
	private static readonly MethodInfo s_expandoTryDeleteValue; //Field offset: 0x10
	[Token(Token = "0x400044F")]
	private static readonly MethodInfo s_expandoPromoteClass; //Field offset: 0x18
	[Token(Token = "0x4000450")]
	private static readonly MethodInfo s_expandoCheckVersion; //Field offset: 0x20
	[Token(Token = "0x4000454")]
	internal static readonly object Uninitialized; //Field offset: 0x28
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000451")]
	internal readonly object LockObject; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000452")]
	private ExpandoData _data; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000453")]
	private int _count; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000455")]
	private PropertyChangedEventHandler _propertyChanged; //Field offset: 0x28

	[Token(Token = "0x14000001")]
	private override event PropertyChangedEventHandler System.ComponentModel.INotifyPropertyChanged.PropertyChanged
	{
		[Address(RVA = "0x1419F2C", Offset = "0x1419F2C", Length = "0x80")]
		[Token(Token = "0x6000BF0")]
		private add { } //Length: 128
		[Address(RVA = "0x1419FAC", Offset = "0x1419FAC", Length = "0x80")]
		[Token(Token = "0x6000BF1")]
		private remove { } //Length: 128
	}

	[Token(Token = "0x17000265")]
	internal ExpandoClass Class
	{
		[Address(RVA = "0x14159D4", Offset = "0x14159D4", Length = "0x18")]
		[Token(Token = "0x6000BD7")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000269")]
	private override int System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Count
	{
		[Address(RVA = "0x1419424", Offset = "0x1419424", Length = "0x8")]
		[Token(Token = "0x6000BE6")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700026A")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.IsReadOnly
	{
		[Address(RVA = "0x141942C", Offset = "0x141942C", Length = "0x8")]
		[Token(Token = "0x6000BE7")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000268")]
	private override object System.Collections.Generic.IDictionary<System.String,System.Object>.Item
	{
		[Address(RVA = "0x14191B4", Offset = "0x14191B4", Length = "0x64")]
		[Token(Token = "0x6000BE0")]
		private get { } //Length: 100
		[Address(RVA = "0x1419218", Offset = "0x1419218", Length = "0x7C")]
		[Token(Token = "0x6000BE1")]
		private set { } //Length: 124
	}

	[Token(Token = "0x17000266")]
	private override ICollection<String> System.Collections.Generic.IDictionary<System.String,System.Object>.Keys
	{
		[Address(RVA = "0x141900C", Offset = "0x141900C", Length = "0x58")]
		[Token(Token = "0x6000BDE")]
		private get { } //Length: 88
	}

	[Token(Token = "0x17000267")]
	private override ICollection<Object> System.Collections.Generic.IDictionary<System.String,System.Object>.Values
	{
		[Address(RVA = "0x1419158", Offset = "0x1419158", Length = "0x5C")]
		[Token(Token = "0x6000BDF")]
		private get { } //Length: 92
	}

	[Address(RVA = "0x141A02C", Offset = "0x141A02C", Length = "0x1E0")]
	[Token(Token = "0x6000BF2")]
	private static ExpandoObject() { }

	[Address(RVA = "0x1418E10", Offset = "0x1418E10", Length = "0x98")]
	[Token(Token = "0x6000BD2")]
	public ExpandoObject() { }

	[Address(RVA = "0x1418FE0", Offset = "0x1418FE0", Length = "0x2C")]
	[Token(Token = "0x6000BDD")]
	private bool ExpandoContainsKey(string key) { }

	[Address(RVA = "0x14159D4", Offset = "0x14159D4", Length = "0x18")]
	[Token(Token = "0x6000BD7")]
	internal ExpandoClass get_Class() { }

	[Address(RVA = "0x1419E94", Offset = "0x1419E94", Length = "0x80")]
	[IteratorStateMachine(typeof(<GetExpandoEnumerator>d__51))]
	[Token(Token = "0x6000BEF")]
	private IEnumerator<KeyValuePair`2<String, Object>> GetExpandoEnumerator(ExpandoData data, int version) { }

	[Address(RVA = "0x1418D08", Offset = "0x1418D08", Length = "0xA8")]
	[Token(Token = "0x6000BD6")]
	internal bool IsDeletedMember(int index) { }

	[Address(RVA = "0x14159FC", Offset = "0x14159FC", Length = "0x16C")]
	[Token(Token = "0x6000BD9")]
	internal void PromoteClass(object oldClass, object newClass) { }

	[Address(RVA = "0x1418EA8", Offset = "0x1418EA8", Length = "0x38")]
	[Token(Token = "0x6000BD8")]
	private ExpandoData PromoteClassCore(ExpandoClass oldClass, ExpandoClass newClass) { }

	[Address(RVA = "0x1419434", Offset = "0x1419434", Length = "0x158")]
	[Token(Token = "0x6000BE8")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Add(KeyValuePair<String, Object> item) { }

	[Address(RVA = "0x141958C", Offset = "0x141958C", Length = "0x228")]
	[Token(Token = "0x6000BE9")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Clear() { }

	[Address(RVA = "0x14197B4", Offset = "0x14197B4", Length = "0x188")]
	[Token(Token = "0x6000BEA")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Contains(KeyValuePair<String, Object> item) { }

	[Address(RVA = "0x141993C", Offset = "0x141993C", Length = "0x3D8")]
	[Token(Token = "0x6000BEB")]
	private override void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.CopyTo(KeyValuePair<String, Object>[] array, int arrayIndex) { }

	[Address(RVA = "0x1419424", Offset = "0x1419424", Length = "0x8")]
	[Token(Token = "0x6000BE6")]
	private override int System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Count() { }

	[Address(RVA = "0x141942C", Offset = "0x141942C", Length = "0x8")]
	[Token(Token = "0x6000BE7")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_IsReadOnly() { }

	[Address(RVA = "0x1419D14", Offset = "0x1419D14", Length = "0x168")]
	[Token(Token = "0x6000BEC")]
	private override bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Remove(KeyValuePair<String, Object> item) { }

	[Address(RVA = "0x1419294", Offset = "0x1419294", Length = "0x4")]
	[Token(Token = "0x6000BE2")]
	private override void System.Collections.Generic.IDictionary<System.String,System.Object>.Add(string key, object value) { }

	[Address(RVA = "0x1419298", Offset = "0x1419298", Length = "0xD4")]
	[Token(Token = "0x6000BE3")]
	private override bool System.Collections.Generic.IDictionary<System.String,System.Object>.ContainsKey(string key) { }

	[Address(RVA = "0x14191B4", Offset = "0x14191B4", Length = "0x64")]
	[Token(Token = "0x6000BE0")]
	private override object System.Collections.Generic.IDictionary<System.String,System.Object>.get_Item(string key) { }

	[Address(RVA = "0x141900C", Offset = "0x141900C", Length = "0x58")]
	[Token(Token = "0x6000BDE")]
	private override ICollection<String> System.Collections.Generic.IDictionary<System.String,System.Object>.get_Keys() { }

	[Address(RVA = "0x1419158", Offset = "0x1419158", Length = "0x5C")]
	[Token(Token = "0x6000BDF")]
	private override ICollection<Object> System.Collections.Generic.IDictionary<System.String,System.Object>.get_Values() { }

	[Address(RVA = "0x141936C", Offset = "0x141936C", Length = "0xA0")]
	[Token(Token = "0x6000BE4")]
	private override bool System.Collections.Generic.IDictionary<System.String,System.Object>.Remove(string key) { }

	[Address(RVA = "0x1419218", Offset = "0x1419218", Length = "0x7C")]
	[Token(Token = "0x6000BE1")]
	private override void System.Collections.Generic.IDictionary<System.String,System.Object>.set_Item(string key, object value) { }

	[Address(RVA = "0x141940C", Offset = "0x141940C", Length = "0x18")]
	[Token(Token = "0x6000BE5")]
	private override bool System.Collections.Generic.IDictionary<System.String,System.Object>.TryGetValue(string key, out object value) { }

	[Address(RVA = "0x1419E7C", Offset = "0x1419E7C", Length = "0x18")]
	[Token(Token = "0x6000BED")]
	private override IEnumerator<KeyValuePair`2<String, Object>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.GetEnumerator() { }

	[Address(RVA = "0x1419F14", Offset = "0x1419F14", Length = "0x18")]
	[Token(Token = "0x6000BEE")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0x1419F2C", Offset = "0x1419F2C", Length = "0x80")]
	[Token(Token = "0x6000BF0")]
	private override void System.ComponentModel.INotifyPropertyChanged.add_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x1419FAC", Offset = "0x1419FAC", Length = "0x80")]
	[Token(Token = "0x6000BF1")]
	private override void System.ComponentModel.INotifyPropertyChanged.remove_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x1418EE0", Offset = "0x1418EE0", Length = "0x6C")]
	[Token(Token = "0x6000BDA")]
	private override DynamicMetaObject System.Dynamic.IDynamicMetaObjectProvider.GetMetaObject(Expression parameter) { }

	[Address(RVA = "0x1418F4C", Offset = "0x1418F4C", Length = "0x7C")]
	[Token(Token = "0x6000BDB")]
	private void TryAddMember(string key, object value) { }

	[Address(RVA = "0x14156B4", Offset = "0x14156B4", Length = "0x2F8")]
	[Token(Token = "0x6000BD5")]
	internal bool TryDeleteValue(object indexClass, int index, string name, bool ignoreCase, object deleteValue) { }

	[Address(RVA = "0x1415130", Offset = "0x1415130", Length = "0x128")]
	[Token(Token = "0x6000BD3")]
	internal bool TryGetValue(object indexClass, int index, string name, bool ignoreCase, out object value) { }

	[Address(RVA = "0x1418FC8", Offset = "0x1418FC8", Length = "0x18")]
	[Token(Token = "0x6000BDC")]
	private bool TryGetValueForKey(string key, out object value) { }

	[Address(RVA = "0x1415280", Offset = "0x1415280", Length = "0x39C")]
	[Token(Token = "0x6000BD4")]
	internal void TrySetValue(object indexClass, int index, object value, string name, bool ignoreCase, bool add) { }

}

