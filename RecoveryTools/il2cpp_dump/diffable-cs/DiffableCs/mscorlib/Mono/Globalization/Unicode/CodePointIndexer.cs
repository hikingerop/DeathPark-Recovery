namespace Mono.Globalization.Unicode;

[Token(Token = "0x2000030")]
internal class CodePointIndexer
{
	[Token(Token = "0x2000031")]
	public struct TableRange
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40000D4")]
		public readonly int Start; //Field offset: 0x0
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40000D5")]
		public readonly int End; //Field offset: 0x4
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000D6")]
		public readonly int Count; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000D7")]
		public readonly int IndexStart; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40000D8")]
		public readonly int IndexEnd; //Field offset: 0x10

		[Address(RVA = "0x112A7F4", Offset = "0x112A7F4", Length = "0x18")]
		[Token(Token = "0x600009C")]
		public TableRange(int start, int end, int indexStart) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000D0")]
	private readonly TableRange[] ranges; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000D1")]
	public readonly int TotalCount; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40000D2")]
	private int defaultIndex; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000D3")]
	private int defaultCP; //Field offset: 0x20

	[Address(RVA = "0x112A6A4", Offset = "0x112A6A4", Length = "0x150")]
	[Token(Token = "0x600009A")]
	public CodePointIndexer(Int32[] starts, Int32[] ends, int defaultIndex, int defaultCP) { }

	[Address(RVA = "0x112A80C", Offset = "0x112A80C", Length = "0x88")]
	[Token(Token = "0x600009B")]
	public int ToIndex(int cp) { }

}

