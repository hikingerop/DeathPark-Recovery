namespace System.Net;

[Token(Token = "0x2000255")]
internal class MonoChunkParser
{
	[Token(Token = "0x2000257")]
	private class Chunk
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400099C")]
		public Byte[] Bytes; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400099D")]
		public int Offset; //Field offset: 0x18

		[Address(RVA = "0x1782E4C", Offset = "0x1782E4C", Length = "0x28")]
		[Token(Token = "0x6000F74")]
		public Chunk(Byte[] chunk) { }

		[Address(RVA = "0x178236C", Offset = "0x178236C", Length = "0x60")]
		[Token(Token = "0x6000F75")]
		public int Read(Byte[] buffer, int offset, int size) { }

	}

	[Token(Token = "0x2000256")]
	private enum State
	{
		None = 0,
		PartialSize = 1,
		Body = 2,
		BodyFinished = 3,
		Trailer = 4,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400098C")]
	private WebHeaderCollection headers; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400098D")]
	private int chunkSize; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400098E")]
	private int chunkRead; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400098F")]
	private int totalWritten; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000990")]
	private State state; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000991")]
	private StringBuilder saved; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000992")]
	private bool sawCR; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000993")]
	private bool gotit; //Field offset: 0x31
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000994")]
	private int trailerState; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000995")]
	private ArrayList chunks; //Field offset: 0x38

	[Token(Token = "0x17000366")]
	public int ChunkLeft
	{
		[Address(RVA = "0x1782E40", Offset = "0x1782E40", Length = "0xC")]
		[Token(Token = "0x6000F6D")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000365")]
	public bool DataAvailable
	{
		[Address(RVA = "0x1782D40", Offset = "0x1782D40", Length = "0x100")]
		[Token(Token = "0x6000F6C")]
		 get { } //Length: 256
	}

	[Token(Token = "0x17000364")]
	public bool WantMore
	{
		[Address(RVA = "0x1782D1C", Offset = "0x1782D1C", Length = "0x24")]
		[Token(Token = "0x6000F6B")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1781F7C", Offset = "0x1781F7C", Length = "0xAC")]
	[Token(Token = "0x6000F66")]
	public MonoChunkParser(WebHeaderCollection headers) { }

	[Address(RVA = "0x1782E40", Offset = "0x1782E40", Length = "0xC")]
	[Token(Token = "0x6000F6D")]
	public int get_ChunkLeft() { }

	[Address(RVA = "0x1782D40", Offset = "0x1782D40", Length = "0x100")]
	[Token(Token = "0x6000F6C")]
	public bool get_DataAvailable() { }

	[Address(RVA = "0x1782D1C", Offset = "0x1782D1C", Length = "0x24")]
	[Token(Token = "0x6000F6B")]
	public bool get_WantMore() { }

	[Address(RVA = "0x1782528", Offset = "0x1782528", Length = "0x2F8")]
	[Token(Token = "0x6000F6F")]
	private State GetChunkSize(Byte[] buffer, ref int offset, int size) { }

	[Address(RVA = "0x17823EC", Offset = "0x17823EC", Length = "0x13C")]
	[Token(Token = "0x6000F6A")]
	private void InternalWrite(Byte[] buffer, ref int offset, int size) { }

	[Address(RVA = "0x1782028", Offset = "0x1782028", Length = "0x4")]
	[Token(Token = "0x6000F67")]
	public int Read(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x1782820", Offset = "0x1782820", Length = "0x134")]
	[Token(Token = "0x6000F6E")]
	private State ReadBody(Byte[] buffer, ref int offset, int size) { }

	[Address(RVA = "0x1782954", Offset = "0x1782954", Length = "0x100")]
	[Token(Token = "0x6000F71")]
	private State ReadCRLF(Byte[] buffer, ref int offset, int size) { }

	[Address(RVA = "0x178202C", Offset = "0x178202C", Length = "0x340")]
	[Token(Token = "0x6000F68")]
	private int ReadFromChunks(Byte[] buffer, int offset, int size) { }

	[Address(RVA = "0x1782A54", Offset = "0x1782A54", Length = "0x2C8")]
	[Token(Token = "0x6000F72")]
	private State ReadTrailer(Byte[] buffer, ref int offset, int size) { }

	[Address(RVA = "0x1782EC4", Offset = "0x1782EC4", Length = "0x48")]
	[Token(Token = "0x6000F70")]
	private static string RemoveChunkExtension(string input) { }

	[Address(RVA = "0x1782E74", Offset = "0x1782E74", Length = "0x50")]
	[Token(Token = "0x6000F73")]
	private static void ThrowProtocolViolation(string message) { }

	[Address(RVA = "0x17823CC", Offset = "0x17823CC", Length = "0x20")]
	[Token(Token = "0x6000F69")]
	public void Write(Byte[] buffer, int offset, int size) { }

}

