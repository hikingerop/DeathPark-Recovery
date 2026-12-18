namespace System.Xml.Linq;

[Token(Token = "0x2000011")]
internal sealed class XHashtable
{
	[Token(Token = "0x2000012")]
	internal sealed class ExtractKeyDelegate : MulticastDelegate
	{

		[Address(RVA = "0xFE8534", Offset = "0xFE8534", Length = "0x104")]
		[Token(Token = "0x6000080")]
		public ExtractKeyDelegate(object object, IntPtr method) { }

		[Address(RVA = "0xFE8638", Offset = "0xFE8638", Length = "0x14")]
		[Token(Token = "0x6000081")]
		public override string Invoke(TValue value) { }

	}

	[Token(Token = "0x2000013")]
	private sealed class XHashtableState
	{
		[Token(Token = "0x2000014")]
		private struct Entry
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000029")]
			public TValue Value; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400002A")]
			public int HashCode; //Field offset: 0x0
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x400002B")]
			public int Next; //Field offset: 0x0

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000025")]
		private Int32[] _buckets; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000026")]
		private Entry<TValue>[] _entries; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000027")]
		private int _numEntries; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000028")]
		private ExtractKeyDelegate<TValue> _extractKey; //Field offset: 0x0

		[Address(RVA = "0x10CAB00", Offset = "0x10CAB00", Length = "0xA4")]
		[Token(Token = "0x6000082")]
		public XHashtableState(ExtractKeyDelegate<TValue> extractKey, int capacity) { }

		[Address(RVA = "0x10CB918", Offset = "0x10CB918", Length = "0x7C")]
		[Token(Token = "0x6000087")]
		private static int ComputeHashCode(string key, int index, int count) { }

		[Address(RVA = "0x10CB524", Offset = "0x10CB524", Length = "0x3F4")]
		[Token(Token = "0x6000086")]
		private bool FindEntry(int hashCode, string key, int index, int count, ref int entryIndex) { }

		[Address(RVA = "0x10CABA4", Offset = "0x10CABA4", Length = "0x474")]
		[Token(Token = "0x6000083")]
		public XHashtableState<TValue> Resize() { }

		[Address(RVA = "0x10CB140", Offset = "0x10CB140", Length = "0x3E4")]
		[Token(Token = "0x6000085")]
		public bool TryAdd(TValue value, out TValue newValue) { }

		[Address(RVA = "0x10CB018", Offset = "0x10CB018", Length = "0x128")]
		[Token(Token = "0x6000084")]
		public bool TryGetValue(string key, int index, int count, out TValue value) { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000024")]
	private XHashtableState<TValue> _state; //Field offset: 0x0

	[Address(RVA = "0x10CB994", Offset = "0x10CB994", Length = "0x74")]
	[Token(Token = "0x600007D")]
	public XHashtable`1(ExtractKeyDelegate<TValue> extractKey, int capacity) { }

	[Address(RVA = "0x10CBA28", Offset = "0x10CBA28", Length = "0x284")]
	[Token(Token = "0x600007F")]
	public TValue Add(TValue value) { }

	[Address(RVA = "0x10CBA08", Offset = "0x10CBA08", Length = "0x20")]
	[Token(Token = "0x600007E")]
	public bool TryGetValue(string key, int index, int count, out TValue value) { }

}

