namespace System.Runtime.CompilerServices;

[Token(Token = "0x2000483")]
public sealed class ConditionalWeakTable : IEnumerable<KeyValuePair`2<TKey, TValue>>, IEnumerable
{
	[Token(Token = "0x2000484")]
	internal sealed class CreateValueCallback : MulticastDelegate
	{

		[Address(RVA = "0xFB780C", Offset = "0xFB780C", Length = "0x100")]
		[Token(Token = "0x60020A2")]
		public CreateValueCallback(object object, IntPtr method) { }

		[Address(RVA = "0xFB790C", Offset = "0xFB790C", Length = "0x14")]
		[Token(Token = "0x60020A3")]
		public override TValue Invoke(TKey key) { }

	}

	[Token(Token = "0x2000485")]
	private sealed class Enumerator : IEnumerator<KeyValuePair`2<TKey, TValue>>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011F1")]
		private ConditionalWeakTable<TKey, TValue> _table; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011F2")]
		private int _currentIndex; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40011F3")]
		private KeyValuePair<TKey, TValue> _current; //Field offset: 0x0

		[Token(Token = "0x1700040D")]
		public override KeyValuePair<TKey, TValue> Current
		{
			[Address(RVA = "0xFDDFC4", Offset = "0xFDDFC4", Length = "0x24")]
			[Token(Token = "0x60020A8")]
			 get { } //Length: 36
		}

		[Token(Token = "0x1700040E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFDDFE8", Offset = "0xFDDFE8", Length = "0x50")]
			[Token(Token = "0x60020A9")]
			private get { } //Length: 80
		}

		[Address(RVA = "0xFDDC24", Offset = "0xFDDC24", Length = "0x34")]
		[Token(Token = "0x60020A4")]
		public Enumerator(ConditionalWeakTable<TKey, TValue> table) { }

		[Address(RVA = "0xFDDCE8", Offset = "0xFDDCE8", Length = "0x78")]
		[Token(Token = "0x60020A6")]
		public override void Dispose() { }

		[Address(RVA = "0xFDDC58", Offset = "0xFDDC58", Length = "0x90")]
		[Token(Token = "0x60020A5")]
		protected virtual void Finalize() { }

		[Address(RVA = "0xFDDFC4", Offset = "0xFDDFC4", Length = "0x24")]
		[Token(Token = "0x60020A8")]
		public override KeyValuePair<TKey, TValue> get_Current() { }

		[Address(RVA = "0xFDDD60", Offset = "0xFDDD60", Length = "0x264")]
		[Token(Token = "0x60020A7")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFDE038", Offset = "0xFDE038", Length = "0x4")]
		[Token(Token = "0x60020AA")]
		public override void Reset() { }

		[Address(RVA = "0xFDDFE8", Offset = "0xFDDFE8", Length = "0x50")]
		[Token(Token = "0x60020A9")]
		private override object System.Collections.IEnumerator.get_Current() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011EE")]
	private Ephemeron[] data; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011EF")]
	private object _lock; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40011F0")]
	private int size; //Field offset: 0x0

	[Address(RVA = "0xFB5004", Offset = "0xFB5004", Length = "0xC4")]
	[Token(Token = "0x6002097")]
	public ConditionalWeakTable`2() { }

	[Address(RVA = "0xFB5544", Offset = "0xFB5544", Length = "0x304")]
	[Token(Token = "0x600209C")]
	public void Add(TKey key, TValue value) { }

	[Address(RVA = "0xFB50C8", Offset = "0xFB50C8", Length = "0x14")]
	[Token(Token = "0x6002098")]
	protected virtual void Finalize() { }

	[Address(RVA = "0xFB5CF8", Offset = "0xFB5CF8", Length = "0x1B8")]
	[Token(Token = "0x600209F")]
	public TValue GetValue(TKey key, CreateValueCallback<TKey, TValue> createValueCallback) { }

	[Address(RVA = "0xFB5278", Offset = "0xFB5278", Length = "0x60")]
	[Token(Token = "0x600209A")]
	private void RecomputeSize() { }

	[Address(RVA = "0xFB52D8", Offset = "0xFB52D8", Length = "0x26C")]
	[Token(Token = "0x600209B")]
	private void Rehash() { }

	[Address(RVA = "0xFB50DC", Offset = "0xFB50DC", Length = "0x19C")]
	[Token(Token = "0x6002099")]
	private void RehashWithoutResize() { }

	[Address(RVA = "0xFB5848", Offset = "0xFB5848", Length = "0x254")]
	[Token(Token = "0x600209D")]
	public bool Remove(TKey key) { }

	[Address(RVA = "0xFB5EB0", Offset = "0xFB5EB0", Length = "0x1F0")]
	[Token(Token = "0x60020A0")]
	private override IEnumerator<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	[Address(RVA = "0xFB60A0", Offset = "0xFB60A0", Length = "0x8C")]
	[Token(Token = "0x60020A1")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[Address(RVA = "0xFB5A9C", Offset = "0xFB5A9C", Length = "0x25C")]
	[Token(Token = "0x600209E")]
	public bool TryGetValue(TKey key, out TValue value) { }

}

