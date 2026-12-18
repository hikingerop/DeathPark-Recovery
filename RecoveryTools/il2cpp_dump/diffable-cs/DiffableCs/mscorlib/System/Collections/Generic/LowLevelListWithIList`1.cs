namespace System.Collections.Generic;

[Token(Token = "0x20005E5")]
internal sealed class LowLevelListWithIList : LowLevelList<T>, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	[Token(Token = "0x20005E6")]
	private struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001808")]
		private LowLevelListWithIList<T> _list; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4001809")]
		private int _index; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400180A")]
		private int _version; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400180B")]
		private T _current; //Field offset: 0x0

		[Token(Token = "0x17000728")]
		public override T Current
		{
			[Address(RVA = "0xFD9EA4", Offset = "0xFD9EA4", Length = "0x8C")]
			[Token(Token = "0x6002C76")]
			 get { } //Length: 140
		}

		[Token(Token = "0x17000729")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xFD9F30", Offset = "0xFD9F30", Length = "0x244")]
			[Token(Token = "0x6002C77")]
			private get { } //Length: 580
		}

		[Address(RVA = "0xFD98F0", Offset = "0xFD98F0", Length = "0x154")]
		[Token(Token = "0x6002C72")]
		internal Enumerator(LowLevelListWithIList<T> list) { }

		[Address(RVA = "0xFD9A44", Offset = "0xFD9A44", Length = "0x4")]
		[Token(Token = "0x6002C73")]
		public override void Dispose() { }

		[Address(RVA = "0xFD9EA4", Offset = "0xFD9EA4", Length = "0x8C")]
		[Token(Token = "0x6002C76")]
		public override T get_Current() { }

		[Address(RVA = "0xFD9A48", Offset = "0xFD9A48", Length = "0x2B4")]
		[Token(Token = "0x6002C74")]
		public override bool MoveNext() { }

		[Address(RVA = "0xFD9CFC", Offset = "0xFD9CFC", Length = "0x1A8")]
		[Token(Token = "0x6002C75")]
		private bool MoveNextRare() { }

		[Address(RVA = "0xFD9F30", Offset = "0xFD9F30", Length = "0x244")]
		[Token(Token = "0x6002C77")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xFDA174", Offset = "0xFDA174", Length = "0x168")]
		[Token(Token = "0x6002C78")]
		private override void System.Collections.IEnumerator.Reset() { }

	}


	[Token(Token = "0x17000727")]
	private override bool System.Collections.Generic.ICollection<T>.IsReadOnly
	{
		[Address(RVA = "0x1017D34", Offset = "0x1017D34", Length = "0x8")]
		[Token(Token = "0x6002C6F")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1017C6C", Offset = "0x1017C6C", Length = "0x60")]
	[Token(Token = "0x6002C6D")]
	public LowLevelListWithIList`1() { }

	[Address(RVA = "0x1017CCC", Offset = "0x1017CCC", Length = "0x68")]
	[Token(Token = "0x6002C6E")]
	public LowLevelListWithIList`1(int capacity) { }

	[Address(RVA = "0x1017D34", Offset = "0x1017D34", Length = "0x8")]
	[Token(Token = "0x6002C6F")]
	private override bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }

	[Address(RVA = "0x1017D3C", Offset = "0x1017D3C", Length = "0xAC")]
	[Token(Token = "0x6002C70")]
	private override IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }

	[Address(RVA = "0x1017DE8", Offset = "0x1017DE8", Length = "0xAC")]
	[Token(Token = "0x6002C71")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

