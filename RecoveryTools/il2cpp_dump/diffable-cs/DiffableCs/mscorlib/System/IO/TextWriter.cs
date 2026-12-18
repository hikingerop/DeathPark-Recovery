namespace System.IO;

[Token(Token = "0x2000620")]
public abstract class TextWriter : MarshalByRefObject, IDisposable
{
	[Token(Token = "0x2000621")]
	private sealed class NullTextWriter : TextWriter
	{

		[Token(Token = "0x1700074E")]
		public virtual Encoding Encoding
		{
			[Address(RVA = "0x125E7E4", Offset = "0x125E7E4", Length = "0x8")]
			[Token(Token = "0x6002DEA")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x125E758", Offset = "0x125E758", Length = "0x8C")]
		[Token(Token = "0x6002DE9")]
		internal NullTextWriter() { }

		[Address(RVA = "0x125E7E4", Offset = "0x125E7E4", Length = "0x8")]
		[Token(Token = "0x6002DEA")]
		public virtual Encoding get_Encoding() { }

		[Address(RVA = "0x125E7EC", Offset = "0x125E7EC", Length = "0x4")]
		[Token(Token = "0x6002DEB")]
		public virtual void Write(Char[] buffer, int index, int count) { }

		[Address(RVA = "0x125E7F0", Offset = "0x125E7F0", Length = "0x4")]
		[Token(Token = "0x6002DEC")]
		public virtual void Write(string value) { }

		[Address(RVA = "0x125E7FC", Offset = "0x125E7FC", Length = "0x4")]
		[Token(Token = "0x6002DEF")]
		public virtual void Write(char value) { }

		[Address(RVA = "0x125E7F4", Offset = "0x125E7F4", Length = "0x4")]
		[Token(Token = "0x6002DED")]
		public virtual void WriteLine() { }

		[Address(RVA = "0x125E7F8", Offset = "0x125E7F8", Length = "0x4")]
		[Token(Token = "0x6002DEE")]
		public virtual void WriteLine(string value) { }

	}

	[Token(Token = "0x2000622")]
	public sealed class SyncTextWriter : TextWriter, IDisposable
	{
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400187B")]
		private readonly TextWriter _out; //Field offset: 0x30

		[Token(Token = "0x1700074F")]
		public virtual Encoding Encoding
		{
			[Address(RVA = "0x125E800", Offset = "0x125E800", Length = "0x1C")]
			[Token(Token = "0x6002DF1")]
			 get { } //Length: 28
		}

		[Token(Token = "0x17000750")]
		public virtual IFormatProvider FormatProvider
		{
			[Address(RVA = "0x125E81C", Offset = "0x125E81C", Length = "0x1C")]
			[Token(Token = "0x6002DF2")]
			 get { } //Length: 28
		}

		[Token(Token = "0x17000751")]
		public virtual string NewLine
		{
			[Address(RVA = "0x125E838", Offset = "0x125E838", Length = "0x1C")]
			[Token(Token = "0x6002DF3")]
			 get { } //Length: 28
		}

		[Address(RVA = "0x125E64C", Offset = "0x125E64C", Length = "0x7C")]
		[Token(Token = "0x6002DF0")]
		internal SyncTextWriter(TextWriter t) { }

		[Address(RVA = "0x125E854", Offset = "0x125E854", Length = "0x1C")]
		[Token(Token = "0x6002DF4")]
		public virtual void Close() { }

		[Address(RVA = "0x125E870", Offset = "0x125E870", Length = "0xB4")]
		[Token(Token = "0x6002DF5")]
		protected virtual void Dispose(bool disposing) { }

		[Address(RVA = "0x125E924", Offset = "0x125E924", Length = "0x1C")]
		[Token(Token = "0x6002DF6")]
		public virtual void Flush() { }

		[Address(RVA = "0x125E800", Offset = "0x125E800", Length = "0x1C")]
		[Token(Token = "0x6002DF1")]
		public virtual Encoding get_Encoding() { }

		[Address(RVA = "0x125E81C", Offset = "0x125E81C", Length = "0x1C")]
		[Token(Token = "0x6002DF2")]
		public virtual IFormatProvider get_FormatProvider() { }

		[Address(RVA = "0x125E838", Offset = "0x125E838", Length = "0x1C")]
		[Token(Token = "0x6002DF3")]
		public virtual string get_NewLine() { }

		[Address(RVA = "0x125E940", Offset = "0x125E940", Length = "0x20")]
		[Token(Token = "0x6002DF7")]
		public virtual void Write(char value) { }

		[Address(RVA = "0x125E960", Offset = "0x125E960", Length = "0x20")]
		[Token(Token = "0x6002DF8")]
		public virtual void Write(Char[] buffer) { }

		[Address(RVA = "0x125E980", Offset = "0x125E980", Length = "0x20")]
		[Token(Token = "0x6002DF9")]
		public virtual void Write(Char[] buffer, int index, int count) { }

		[Address(RVA = "0x125E9A0", Offset = "0x125E9A0", Length = "0x20")]
		[Token(Token = "0x6002DFA")]
		public virtual void Write(string value) { }

		[Address(RVA = "0x125E9C0", Offset = "0x125E9C0", Length = "0x20")]
		[Token(Token = "0x6002DFB")]
		public virtual void WriteLine() { }

		[Address(RVA = "0x125E9E0", Offset = "0x125E9E0", Length = "0x20")]
		[Token(Token = "0x6002DFC")]
		public virtual void WriteLine(string value) { }

	}

	[Token(Token = "0x4001876")]
	public static readonly TextWriter Null; //Field offset: 0x0
	[Token(Token = "0x4001877")]
	private static readonly Char[] s_coreNewLine; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001878")]
	protected Char[] CoreNewLine; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001879")]
	private string CoreNewLineStr; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400187A")]
	private IFormatProvider _internalFormatProvider; //Field offset: 0x28

	[Token(Token = "0x1700074C")]
	public abstract Encoding Encoding
	{
		[Token(Token = "0x6002DDF")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700074B")]
	public override IFormatProvider FormatProvider
	{
		[Address(RVA = "0x125E20C", Offset = "0x125E20C", Length = "0x68")]
		[Token(Token = "0x6002DDA")]
		 get { } //Length: 104
	}

	[Token(Token = "0x1700074D")]
	public override string NewLine
	{
		[Address(RVA = "0x125E354", Offset = "0x125E354", Length = "0x8")]
		[Token(Token = "0x6002DE0")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x125E6C8", Offset = "0x125E6C8", Length = "0x90")]
	[Token(Token = "0x6002DE8")]
	private static TextWriter() { }

	[Address(RVA = "0x125CF7C", Offset = "0x125CF7C", Length = "0x7C")]
	[Token(Token = "0x6002DD8")]
	protected TextWriter() { }

	[Address(RVA = "0x125C808", Offset = "0x125C808", Length = "0x88")]
	[Token(Token = "0x6002DD9")]
	protected TextWriter(IFormatProvider formatProvider) { }

	[Address(RVA = "0x125E274", Offset = "0x125E274", Length = "0x6C")]
	[Token(Token = "0x6002DDB")]
	public override void Close() { }

	[Address(RVA = "0x125E2E0", Offset = "0x125E2E0", Length = "0x4")]
	[Token(Token = "0x6002DDC")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x125E2E4", Offset = "0x125E2E4", Length = "0x6C")]
	[Token(Token = "0x6002DDD")]
	public override void Dispose() { }

	[Address(RVA = "0x125E350", Offset = "0x125E350", Length = "0x4")]
	[Token(Token = "0x6002DDE")]
	public override void Flush() { }

	[Token(Token = "0x6002DDF")]
	public abstract Encoding get_Encoding() { }

	[Address(RVA = "0x125E20C", Offset = "0x125E20C", Length = "0x68")]
	[Token(Token = "0x6002DDA")]
	public override IFormatProvider get_FormatProvider() { }

	[Address(RVA = "0x125E354", Offset = "0x125E354", Length = "0x8")]
	[Token(Token = "0x6002DE0")]
	public override string get_NewLine() { }

	[Address(RVA = "0x125E598", Offset = "0x125E598", Length = "0xB4")]
	[Token(Token = "0x6002DE7")]
	public static TextWriter Synchronized(TextWriter writer) { }

	[Address(RVA = "0x125E35C", Offset = "0x125E35C", Length = "0x4")]
	[Token(Token = "0x6002DE1")]
	public override void Write(char value) { }

	[Address(RVA = "0x125E360", Offset = "0x125E360", Length = "0x20")]
	[Token(Token = "0x6002DE2")]
	public override void Write(Char[] buffer) { }

	[Address(RVA = "0x125E380", Offset = "0x125E380", Length = "0x190")]
	[Token(Token = "0x6002DE3")]
	public override void Write(Char[] buffer, int index, int count) { }

	[Address(RVA = "0x125E510", Offset = "0x125E510", Length = "0x38")]
	[Token(Token = "0x6002DE4")]
	public override void Write(string value) { }

	[Address(RVA = "0x125E548", Offset = "0x125E548", Length = "0x14")]
	[Token(Token = "0x6002DE5")]
	public override void WriteLine() { }

	[Address(RVA = "0x125E55C", Offset = "0x125E55C", Length = "0x3C")]
	[Token(Token = "0x6002DE6")]
	public override void WriteLine(string value) { }

}

