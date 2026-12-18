namespace System.Security.Util;

[Token(Token = "0x20002AE")]
internal sealed class Tokenizer
{
	[Token(Token = "0x20002B1")]
	public interface ITokenReader
	{

		[Token(Token = "0x600174A")]
		public int Read() { }

	}

	[Token(Token = "0x20002B2")]
	public class StreamTokenReader : ITokenReader
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BA6")]
		internal StreamReader _in; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000BA7")]
		internal int _numCharRead; //Field offset: 0x18

		[Token(Token = "0x17000257")]
		internal int NumCharEncountered
		{
			[Address(RVA = "0x116917C", Offset = "0x116917C", Length = "0x8")]
			[Token(Token = "0x600174D")]
			internal get { } //Length: 8
		}

		[Address(RVA = "0x1168D5C", Offset = "0x1168D5C", Length = "0x2C")]
		[Token(Token = "0x600174B")]
		internal StreamTokenReader(StreamReader input) { }

		[Address(RVA = "0x116917C", Offset = "0x116917C", Length = "0x8")]
		[Token(Token = "0x600174D")]
		internal int get_NumCharEncountered() { }

		[Address(RVA = "0x1169140", Offset = "0x1169140", Length = "0x3C")]
		[Token(Token = "0x600174C")]
		public override int Read() { }

	}

	[Token(Token = "0x20002B0")]
	public sealed class StringMaker
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000BA0")]
		private String[] aStrings; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000BA1")]
		private uint cStringsMax; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000BA2")]
		private uint cStringsUsed; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000BA3")]
		public StringBuilder _outStringBuilder; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000BA4")]
		public Char[] _outChars; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000BA5")]
		public int _outIndex; //Field offset: 0x30

		[Address(RVA = "0x1169008", Offset = "0x1169008", Length = "0x98")]
		[Token(Token = "0x6001747")]
		public StringMaker() { }

		[Address(RVA = "0x11690A0", Offset = "0x11690A0", Length = "0xA0")]
		[Token(Token = "0x6001748")]
		private bool CompareStringAndChars(string str, Char[] a, int l) { }

		[Address(RVA = "0x1168FB4", Offset = "0x1168FB4", Length = "0x54")]
		[Token(Token = "0x6001746")]
		private static uint HashCharArray(Char[] a, int l) { }

		[Address(RVA = "0x1168F48", Offset = "0x1168F48", Length = "0x6C")]
		[Token(Token = "0x6001745")]
		private static uint HashString(string str) { }

		[Address(RVA = "0x1163AA8", Offset = "0x1163AA8", Length = "0x21C")]
		[Token(Token = "0x6001749")]
		public string MakeString() { }

	}

	[Token(Token = "0x20002AF")]
	private enum TokenSource
	{
		UnicodeByteArray = 0,
		UTF8ByteArray = 1,
		ASCIIByteArray = 2,
		CharArray = 3,
		String = 4,
		NestedStrings = 5,
		Other = 6,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B88")]
	public int LineNo; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000B89")]
	private int _inProcessingTag; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B8A")]
	private Byte[] _inBytes; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B8B")]
	private Char[] _inChars; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B8C")]
	private string _inString; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B8D")]
	private int _inIndex; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000B8E")]
	private int _inSize; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B8F")]
	private int _inSavedCharacter; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000B90")]
	private TokenSource _inTokenSource; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B91")]
	private ITokenReader _inTokenReader; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B92")]
	private StringMaker _maker; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B93")]
	private String[] _searchStrings; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B94")]
	private String[] _replaceStrings; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B95")]
	private int _inNestedIndex; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000B96")]
	private int _inNestedSize; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B97")]
	private string _inNestedString; //Field offset: 0x68

	[Address(RVA = "0x1168C44", Offset = "0x1168C44", Length = "0x48")]
	[Token(Token = "0x6001741")]
	internal Tokenizer(string input) { }

	[Address(RVA = "0x1168C8C", Offset = "0x1168C8C", Length = "0x78")]
	[Token(Token = "0x600173F")]
	internal void BasicInitialization() { }

	[Address(RVA = "0x11684F0", Offset = "0x11684F0", Length = "0x21C")]
	[Token(Token = "0x6001742")]
	internal void ChangeFormat(Encoding encoding) { }

	[Address(RVA = "0x1168E6C", Offset = "0x1168E6C", Length = "0x14")]
	[Token(Token = "0x6001744")]
	private string GetStringToken() { }

	[Address(RVA = "0x1167C8C", Offset = "0x1167C8C", Length = "0x804")]
	[Token(Token = "0x6001743")]
	internal void GetTokens(TokenizerStream stream, int maxNum, bool endAfterKet) { }

	[Address(RVA = "0x1168D04", Offset = "0x1168D04", Length = "0x58")]
	[Token(Token = "0x6001740")]
	public void Recycle() { }

}

