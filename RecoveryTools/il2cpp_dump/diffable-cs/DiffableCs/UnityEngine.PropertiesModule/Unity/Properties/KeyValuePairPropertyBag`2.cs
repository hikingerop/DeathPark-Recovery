namespace Unity.Properties;

[Token(Token = "0x200003C")]
public class KeyValuePairPropertyBag : PropertyBag<KeyValuePair`2<TKey, TValue>>, INamedProperties<KeyValuePair`2<TKey, TValue>>
{
	[CompilerGenerated]
	[Token(Token = "0x200003D")]
	private sealed class <>c
	{
		[Token(Token = "0x400005B")]
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0

		[Address(RVA = "0xF693A4", Offset = "0xF693A4", Length = "0xD8")]
		[Token(Token = "0x60000DF")]
		private static <>c() { }

		[Address(RVA = "0xF6947C", Offset = "0xF6947C", Length = "0x8")]
		[Token(Token = "0x60000E0")]
		public <>c() { }

		[Address(RVA = "0xF69484", Offset = "0xF69484", Length = "0xFC")]
		[Token(Token = "0x60000E1")]
		internal TKey <.cctor>b__7_0(ref KeyValuePair<TKey, TValue>& container) { }

		[Address(RVA = "0xF69580", Offset = "0xF69580", Length = "0xFC")]
		[Token(Token = "0x60000E2")]
		internal TValue <.cctor>b__7_1(ref KeyValuePair<TKey, TValue>& container) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200003E")]
	private sealed class <GetPropertiesEnumerable>d__4 : IEnumerable<IProperty`1<KeyValuePair`2<TKey, TValue>>>, IEnumerable, IEnumerator<IProperty`1<KeyValuePair`2<TKey, TValue>>>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005C")]
		private int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005D")]
		private IProperty<KeyValuePair`2<TKey, TValue>> <>2__current; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400005E")]
		private int <>l__initialThreadId; //Field offset: 0x0

		[Token(Token = "0x1700002E")]
		private override IProperty<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<System.Collections.Generic.KeyValuePair<TKey,TValue>>>.Current
		{
			[Address(RVA = "0xF7914C", Offset = "0xF7914C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000E6")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700002F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xF79188", Offset = "0xF79188", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000E8")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xF79014", Offset = "0xF79014", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000E3")]
		public <GetPropertiesEnumerable>d__4(int <>1__state) { }

		[Address(RVA = "0xF7904C", Offset = "0xF7904C", Length = "0x100")]
		[Token(Token = "0x60000E5")]
		private override bool MoveNext() { }

		[Address(RVA = "0xF79190", Offset = "0xF79190", Length = "0x84")]
		[DebuggerHidden]
		[Token(Token = "0x60000E9")]
		private override IEnumerator<IProperty`1<KeyValuePair`2<TKey, TValue>>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<System.Collections.Generic.KeyValuePair<TKey,TValue>>>.GetEnumerator() { }

		[Address(RVA = "0xF7914C", Offset = "0xF7914C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000E6")]
		private override IProperty<KeyValuePair`2<TKey, TValue>> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<System.Collections.Generic.KeyValuePair<TKey,TValue>>>.get_Current() { }

		[Address(RVA = "0xF79214", Offset = "0xF79214", Length = "0x10")]
		[DebuggerHidden]
		[Token(Token = "0x60000EA")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0xF79188", Offset = "0xF79188", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000E8")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xF79154", Offset = "0xF79154", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000E7")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xF79048", Offset = "0xF79048", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000E4")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x4000059")]
	private static readonly DelegateProperty<KeyValuePair`2<TKey, TValue>, TKey> s_KeyProperty; //Field offset: 0x0
	[Token(Token = "0x400005A")]
	private static readonly DelegateProperty<KeyValuePair`2<TKey, TValue>, TValue> s_ValueProperty; //Field offset: 0x0

	[Address(RVA = "0x100864C", Offset = "0x100864C", Length = "0x3D8")]
	[Token(Token = "0x60000DE")]
	private static KeyValuePairPropertyBag`2() { }

	[Address(RVA = "0x10085EC", Offset = "0x10085EC", Length = "0x60")]
	[Token(Token = "0x60000DD")]
	public KeyValuePairPropertyBag`2() { }

	[Address(RVA = "0x1008268", Offset = "0x1008268", Length = "0xE8")]
	[Token(Token = "0x60000D9")]
	public virtual PropertyCollection<KeyValuePair`2<TKey, TValue>> GetProperties() { }

	[Address(RVA = "0x1008350", Offset = "0x1008350", Length = "0xE8")]
	[Token(Token = "0x60000DA")]
	public virtual PropertyCollection<KeyValuePair`2<TKey, TValue>> GetProperties(ref KeyValuePair<TKey, TValue>& container) { }

	[Address(RVA = "0x1008438", Offset = "0x1008438", Length = "0x78")]
	[IteratorStateMachine(typeof(<GetPropertiesEnumerable>d__4))]
	[Token(Token = "0x60000DB")]
	private static IEnumerable<IProperty`1<KeyValuePair`2<TKey, TValue>>> GetPropertiesEnumerable() { }

	[Address(RVA = "0x10084B0", Offset = "0x10084B0", Length = "0x13C")]
	[Token(Token = "0x60000DC")]
	public override bool TryGetProperty(ref KeyValuePair<TKey, TValue>& container, string name, out IProperty<KeyValuePair`2<TKey, TValue>>& property) { }

}

