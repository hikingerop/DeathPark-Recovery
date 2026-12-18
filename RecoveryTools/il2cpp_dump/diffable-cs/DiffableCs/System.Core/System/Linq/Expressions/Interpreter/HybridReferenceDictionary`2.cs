namespace System.Linq.Expressions.Interpreter;

[DefaultMember("Item")]
[Token(Token = "0x2000246")]
internal class HybridReferenceDictionary
{
	[CompilerGenerated]
	[Token(Token = "0x2000247")]
	private sealed class <GetEnumeratorWorker>d__7 : IEnumerator<KeyValuePair`2<TKey, TValue>>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000416")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000417")]
		private KeyValuePair<TKey, TValue> <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000418")]
		public HybridReferenceDictionary<TKey, TValue> <>4__this; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000419")]
		private int <i>5__2; //Field offset: 0x0

		[Token(Token = "0x17000245")]
		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.Current
		{
			[Address(RVA = "0xF78EF8", Offset = "0xF78EF8", Length = "0x44")]
			[DebuggerHidden]
			[Token(Token = "0x6000B18")]
			private get { } //Length: 68
		}

		[Token(Token = "0x17000246")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF78F70", Offset = "0xF78F70", Length = "0xA4")]
			[DebuggerHidden]
			[Token(Token = "0x6000B1A")]
			private get { } //Length: 164
		}

		[Address(RVA = "0xF78B40", Offset = "0xF78B40", Length = "0x54")]
		[DebuggerHidden]
		[Token(Token = "0x6000B15")]
		public <GetEnumeratorWorker>d__7(int <>1__state) { }

		[Address(RVA = "0xF78B98", Offset = "0xF78B98", Length = "0x360")]
		[Token(Token = "0x6000B17")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF78EF8", Offset = "0xF78EF8", Length = "0x44")]
		[DebuggerHidden]
		[Token(Token = "0x6000B18")]
		private override KeyValuePair<TKey, TValue> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<TKey,TValue>>.get_Current() { }

		[Address(RVA = "0xF78F70", Offset = "0xF78F70", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B1A")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF78F3C", Offset = "0xF78F3C", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x6000B19")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF78B94", Offset = "0xF78B94", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B16")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000414")]
	private KeyValuePair<TKey, TValue>[] _keysAndValues; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000415")]
	private Dictionary<TKey, TValue> _dict; //Field offset: 0x0

	[Token(Token = "0x17000244")]
	public TValue Item
	{
		[Address(RVA = "0xFFA0E8", Offset = "0xFFA0E8", Length = "0x138")]
		[Token(Token = "0x6000B12")]
		 get { } //Length: 312
		[Address(RVA = "0xFFA220", Offset = "0xFFA220", Length = "0x6E8")]
		[Token(Token = "0x6000B13")]
		 set { } //Length: 1768
	}

	[Address(RVA = "0xFFA908", Offset = "0xFFA908", Length = "0x8")]
	[Token(Token = "0x6000B14")]
	public HybridReferenceDictionary`2() { }

	[Address(RVA = "0xFF9E48", Offset = "0xFF9E48", Length = "0x140")]
	[Token(Token = "0x6000B0F")]
	public bool ContainsKey(TKey key) { }

	[Address(RVA = "0xFFA0E8", Offset = "0xFFA0E8", Length = "0x138")]
	[Token(Token = "0x6000B12")]
	public TValue get_Item(TKey key) { }

	[Address(RVA = "0xFF9F88", Offset = "0xFF9F88", Length = "0xC4")]
	[Token(Token = "0x6000B10")]
	public IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	[Address(RVA = "0xFFA04C", Offset = "0xFFA04C", Length = "0x9C")]
	[IteratorStateMachine(typeof(<GetEnumeratorWorker>d__7))]
	[Token(Token = "0x6000B11")]
	private IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumeratorWorker() { }

	[Address(RVA = "0xFF9CC8", Offset = "0xFF9CC8", Length = "0x180")]
	[Token(Token = "0x6000B0E")]
	public void Remove(TKey key) { }

	[Address(RVA = "0xFFA220", Offset = "0xFFA220", Length = "0x6E8")]
	[Token(Token = "0x6000B13")]
	public void set_Item(TKey key, TValue value) { }

	[Address(RVA = "0xFF9A20", Offset = "0xFF9A20", Length = "0x2A8")]
	[Token(Token = "0x6000B0D")]
	public bool TryGetValue(TKey key, out TValue value) { }

}

