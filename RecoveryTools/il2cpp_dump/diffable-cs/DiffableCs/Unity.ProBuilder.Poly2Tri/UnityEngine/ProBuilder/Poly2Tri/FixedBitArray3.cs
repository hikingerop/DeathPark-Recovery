namespace UnityEngine.ProBuilder.Poly2Tri;

[DefaultMember("Item")]
[Token(Token = "0x200001A")]
internal struct FixedBitArray3 : IEnumerable<Boolean>, IEnumerable
{
	[CompilerGenerated]
	[Token(Token = "0x200001B")]
	private sealed class <Enumerate>d__10 : IEnumerable<Boolean>, IEnumerable, IEnumerator<Boolean>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400004D")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400004E")]
		private bool <>2__current; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400004F")]
		private int <>l__initialThreadId; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000050")]
		public FixedBitArray3 <>4__this; //Field offset: 0x1C
		[FieldOffset(Offset = "0x1F")]
		[Token(Token = "0x4000051")]
		public FixedBitArray3 <>3__<>4__this; //Field offset: 0x1F
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000052")]
		private int <i>5__2; //Field offset: 0x24

		[Token(Token = "0x1700001F")]
		private override bool System.Collections.Generic.IEnumerator<System.Boolean>.Current
		{
			[Address(RVA = "0x17F01DC", Offset = "0x17F01DC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000B1")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000020")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x17F021C", Offset = "0x17F021C", Length = "0x28")]
			[DebuggerHidden]
			[Token(Token = "0x60000B3")]
			private get { } //Length: 40
		}

		[Address(RVA = "0x17F0084", Offset = "0x17F0084", Length = "0x34")]
		[DebuggerHidden]
		[Token(Token = "0x60000AE")]
		public <Enumerate>d__10(int <>1__state) { }

		[Address(RVA = "0x17F0168", Offset = "0x17F0168", Length = "0x74")]
		[Token(Token = "0x60000B0")]
		private override bool MoveNext() { }

		[Address(RVA = "0x17F0244", Offset = "0x17F0244", Length = "0xA4")]
		[DebuggerHidden]
		[Token(Token = "0x60000B4")]
		private override IEnumerator<Boolean> System.Collections.Generic.IEnumerable<System.Boolean>.GetEnumerator() { }

		[Address(RVA = "0x17F01DC", Offset = "0x17F01DC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000B1")]
		private override bool System.Collections.Generic.IEnumerator<System.Boolean>.get_Current() { }

		[Address(RVA = "0x17F02E8", Offset = "0x17F02E8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000B5")]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[Address(RVA = "0x17F021C", Offset = "0x17F021C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60000B3")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x17F01E4", Offset = "0x17F01E4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60000B2")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x17F0164", Offset = "0x17F0164", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000AF")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400004A")]
	public bool _0; //Field offset: 0x0
	[FieldOffset(Offset = "0x1")]
	[Token(Token = "0x400004B")]
	public bool _1; //Field offset: 0x1
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x400004C")]
	public bool _2; //Field offset: 0x2

	[Token(Token = "0x1700001E")]
	public bool Item
	{
		[Address(RVA = "0x17EB438", Offset = "0x17EB438", Length = "0x60")]
		[Token(Token = "0x60000A8")]
		 get { } //Length: 96
		[Address(RVA = "0x17EB368", Offset = "0x17EB368", Length = "0x64")]
		[Token(Token = "0x60000A9")]
		 set { } //Length: 100
	}

	[Address(RVA = "0x17EE7D4", Offset = "0x17EE7D4", Length = "0xC")]
	[Token(Token = "0x60000AA")]
	public void Clear() { }

	[Address(RVA = "0x17F0004", Offset = "0x17F0004", Length = "0x80")]
	[IteratorStateMachine(typeof(<Enumerate>d__10))]
	[Token(Token = "0x60000AB")]
	private IEnumerable<Boolean> Enumerate() { }

	[Address(RVA = "0x17EB438", Offset = "0x17EB438", Length = "0x60")]
	[Token(Token = "0x60000A8")]
	public bool get_Item(int index) { }

	[Address(RVA = "0x17F00B8", Offset = "0x17F00B8", Length = "0xA8")]
	[Token(Token = "0x60000AC")]
	public override IEnumerator<Boolean> GetEnumerator() { }

	[Address(RVA = "0x17EB368", Offset = "0x17EB368", Length = "0x64")]
	[Token(Token = "0x60000A9")]
	public void set_Item(int index, bool value) { }

	[Address(RVA = "0x17F0160", Offset = "0x17F0160", Length = "0x4")]
	[Token(Token = "0x60000AD")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

