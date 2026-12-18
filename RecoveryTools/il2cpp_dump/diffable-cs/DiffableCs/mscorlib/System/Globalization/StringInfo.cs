namespace System.Globalization;

[ComVisible(True)]
[Token(Token = "0x200053E")]
public class StringInfo
{
	[FieldOffset(Offset = "0x10")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4001607")]
	private string m_str; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001608")]
	private Int32[] m_indexes; //Field offset: 0x18

	[Token(Token = "0x170005AD")]
	private Int32[] Indexes
	{
		[Address(RVA = "0x12141A4", Offset = "0x12141A4", Length = "0x40")]
		[Token(Token = "0x60026E6")]
		private get { } //Length: 64
	}

	[Token(Token = "0x170005AF")]
	public int LengthInTextElements
	{
		[Address(RVA = "0x1214354", Offset = "0x1214354", Length = "0x2C")]
		[Token(Token = "0x60026E9")]
		 get { } //Length: 44
	}

	[Token(Token = "0x170005AE")]
	public string String
	{
		[Address(RVA = "0x121434C", Offset = "0x121434C", Length = "0x8")]
		[Token(Token = "0x60026E7")]
		 get { } //Length: 8
		[Address(RVA = "0x1214038", Offset = "0x1214038", Length = "0x78")]
		[Token(Token = "0x60026E8")]
		 set { } //Length: 120
	}

	[Address(RVA = "0x1213FB4", Offset = "0x1213FB4", Length = "0x58")]
	[Token(Token = "0x60026E0")]
	public StringInfo() { }

	[Address(RVA = "0x121400C", Offset = "0x121400C", Length = "0x2C")]
	[Token(Token = "0x60026E1")]
	public StringInfo(string value) { }

	[Address(RVA = "0x12140F0", Offset = "0x12140F0", Length = "0x98")]
	[ComVisible(False)]
	[Token(Token = "0x60026E4")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x12141A4", Offset = "0x12141A4", Length = "0x40")]
	[Token(Token = "0x60026E6")]
	private Int32[] get_Indexes() { }

	[Address(RVA = "0x1214354", Offset = "0x1214354", Length = "0x2C")]
	[Token(Token = "0x60026E9")]
	public int get_LengthInTextElements() { }

	[Address(RVA = "0x121434C", Offset = "0x121434C", Length = "0x8")]
	[Token(Token = "0x60026E7")]
	public string get_String() { }

	[Address(RVA = "0x1214380", Offset = "0x1214380", Length = "0x114")]
	[Token(Token = "0x60026EA")]
	internal static int GetCurrentTextElementLen(string str, int index, int len, ref UnicodeCategory ucCurrent, ref int currentCharCount) { }

	[Address(RVA = "0x1214188", Offset = "0x1214188", Length = "0x1C")]
	[ComVisible(False)]
	[Token(Token = "0x60026E5")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12140CC", Offset = "0x12140CC", Length = "0x24")]
	[OnDeserialized]
	[Token(Token = "0x60026E3")]
	private void OnDeserialized(StreamingContext ctx) { }

	[Address(RVA = "0x12140B0", Offset = "0x12140B0", Length = "0x1C")]
	[OnDeserializing]
	[Token(Token = "0x60026E2")]
	private void OnDeserializing(StreamingContext ctx) { }

	[Address(RVA = "0x12141E4", Offset = "0x12141E4", Length = "0x168")]
	[Token(Token = "0x60026EB")]
	public static Int32[] ParseCombiningCharacters(string str) { }

	[Address(RVA = "0x1214038", Offset = "0x1214038", Length = "0x78")]
	[Token(Token = "0x60026E8")]
	public void set_String(string value) { }

}

