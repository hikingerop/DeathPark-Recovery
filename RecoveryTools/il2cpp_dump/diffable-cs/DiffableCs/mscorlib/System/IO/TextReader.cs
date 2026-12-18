namespace System.IO;

[Token(Token = "0x200061D")]
public abstract class TextReader : MarshalByRefObject, IDisposable
{
	[Token(Token = "0x200061E")]
	private sealed class NullTextReader : TextReader
	{

		[Address(RVA = "0x125E044", Offset = "0x125E044", Length = "0x58")]
		[Token(Token = "0x6002DCD")]
		public NullTextReader() { }

		[Address(RVA = "0x125E09C", Offset = "0x125E09C", Length = "0x8")]
		[Token(Token = "0x6002DCE")]
		public virtual int Read(Char[] buffer, int index, int count) { }

		[Address(RVA = "0x125E0A4", Offset = "0x125E0A4", Length = "0x8")]
		[Token(Token = "0x6002DCF")]
		public virtual string ReadLine() { }

	}

	[Token(Token = "0x200061F")]
	public sealed class SyncTextReader : TextReader
	{
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001875")]
		internal readonly TextReader _in; //Field offset: 0x18

		[Address(RVA = "0x125DF6C", Offset = "0x125DF6C", Length = "0x6C")]
		[Token(Token = "0x6002DD0")]
		internal SyncTextReader(TextReader t) { }

		[Address(RVA = "0x125E0AC", Offset = "0x125E0AC", Length = "0x1C")]
		[Token(Token = "0x6002DD1")]
		public virtual void Close() { }

		[Address(RVA = "0x125E0C8", Offset = "0x125E0C8", Length = "0xB4")]
		[Token(Token = "0x6002DD2")]
		protected virtual void Dispose(bool disposing) { }

		[Address(RVA = "0x125E17C", Offset = "0x125E17C", Length = "0x1C")]
		[Token(Token = "0x6002DD3")]
		public virtual int Peek() { }

		[Address(RVA = "0x125E198", Offset = "0x125E198", Length = "0x1C")]
		[Token(Token = "0x6002DD4")]
		public virtual int Read() { }

		[Address(RVA = "0x125E1B4", Offset = "0x125E1B4", Length = "0x1C")]
		[Token(Token = "0x6002DD5")]
		public virtual int Read(Char[] buffer, int index, int count) { }

		[Address(RVA = "0x125E1D0", Offset = "0x125E1D0", Length = "0x20")]
		[Token(Token = "0x6002DD6")]
		public virtual string ReadLine() { }

		[Address(RVA = "0x125E1F0", Offset = "0x125E1F0", Length = "0x1C")]
		[Token(Token = "0x6002DD7")]
		public virtual string ReadToEnd() { }

	}

	[Token(Token = "0x4001874")]
	public static readonly TextReader Null; //Field offset: 0x0

	[Address(RVA = "0x125DFD8", Offset = "0x125DFD8", Length = "0x6C")]
	[Token(Token = "0x6002DCC")]
	private static TextReader() { }

	[Address(RVA = "0x125AAA8", Offset = "0x125AAA8", Length = "0x8")]
	[Token(Token = "0x6002DC2")]
	protected TextReader() { }

	[Address(RVA = "0x125DA28", Offset = "0x125DA28", Length = "0x6C")]
	[Token(Token = "0x6002DC3")]
	public override void Close() { }

	[Address(RVA = "0x125DA94", Offset = "0x125DA94", Length = "0x6C")]
	[Token(Token = "0x6002DC4")]
	public override void Dispose() { }

	[Address(RVA = "0x125DB00", Offset = "0x125DB00", Length = "0x4")]
	[Token(Token = "0x6002DC5")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x125DB04", Offset = "0x125DB04", Length = "0x8")]
	[Token(Token = "0x6002DC6")]
	public override int Peek() { }

	[Address(RVA = "0x125DB0C", Offset = "0x125DB0C", Length = "0x8")]
	[Token(Token = "0x6002DC7")]
	public override int Read() { }

	[Address(RVA = "0x125DB14", Offset = "0x125DB14", Length = "0x1AC")]
	[Token(Token = "0x6002DC8")]
	public override int Read(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x125DDC0", Offset = "0x125DDC0", Length = "0xF8")]
	[Token(Token = "0x6002DCA")]
	public override string ReadLine() { }

	[Address(RVA = "0x125DCC0", Offset = "0x125DCC0", Length = "0x100")]
	[Token(Token = "0x6002DC9")]
	public override string ReadToEnd() { }

	[Address(RVA = "0x125DEB8", Offset = "0x125DEB8", Length = "0xB4")]
	[Token(Token = "0x6002DCB")]
	public static TextReader Synchronized(TextReader reader) { }

}

