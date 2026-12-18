namespace UnityEngine.Purchasing.MiniJSON;

[Token(Token = "0x2000015")]
public static class Json
{
	[Token(Token = "0x2000016")]
	private sealed class Parser : IDisposable
	{
		[Token(Token = "0x2000017")]
		private enum TOKEN
		{
			NONE = 0,
			CURLY_OPEN = 1,
			CURLY_CLOSE = 2,
			SQUARED_OPEN = 3,
			SQUARED_CLOSE = 4,
			COLON = 5,
			COMMA = 6,
			STRING = 7,
			NUMBER = 8,
			TRUE = 9,
			FALSE = 10,
			NULL = 11,
		}

		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000020")]
		private StringReader json; //Field offset: 0x10

		[Token(Token = "0x17000008")]
		private char NextChar
		{
			[Address(RVA = "0x18D3EA8", Offset = "0x18D3EA8", Length = "0x78")]
			[Token(Token = "0x6000048")]
			private get { } //Length: 120
		}

		[Token(Token = "0x1700000A")]
		private TOKEN NextToken
		{
			[Address(RVA = "0x18D3798", Offset = "0x18D3798", Length = "0x1C8")]
			[Token(Token = "0x600004A")]
			private get { } //Length: 456
		}

		[Token(Token = "0x17000009")]
		private string NextWord
		{
			[Address(RVA = "0x18D3F20", Offset = "0x18D3F20", Length = "0xB4")]
			[Token(Token = "0x6000049")]
			private get { } //Length: 180
		}

		[Token(Token = "0x17000007")]
		private char PeekChar
		{
			[Address(RVA = "0x18D4058", Offset = "0x18D4058", Length = "0x78")]
			[Token(Token = "0x6000047")]
			private get { } //Length: 120
		}

		[Address(RVA = "0x18D35BC", Offset = "0x18D35BC", Length = "0x74")]
		[Token(Token = "0x600003D")]
		private Parser(string jsonString) { }

		[Address(RVA = "0x18D364C", Offset = "0x18D364C", Length = "0x28")]
		[Token(Token = "0x600003F")]
		public override void Dispose() { }

		[Address(RVA = "0x18D3FD4", Offset = "0x18D3FD4", Length = "0x84")]
		[Token(Token = "0x6000046")]
		private void EatWhitespace() { }

		[Address(RVA = "0x18D3EA8", Offset = "0x18D3EA8", Length = "0x78")]
		[Token(Token = "0x6000048")]
		private char get_NextChar() { }

		[Address(RVA = "0x18D3798", Offset = "0x18D3798", Length = "0x1C8")]
		[Token(Token = "0x600004A")]
		private TOKEN get_NextToken() { }

		[Address(RVA = "0x18D3F20", Offset = "0x18D3F20", Length = "0xB4")]
		[Token(Token = "0x6000049")]
		private string get_NextWord() { }

		[Address(RVA = "0x18D4058", Offset = "0x18D4058", Length = "0x78")]
		[Token(Token = "0x6000047")]
		private char get_PeekChar() { }

		[Address(RVA = "0x18D352C", Offset = "0x18D352C", Length = "0x90")]
		[Token(Token = "0x600003C")]
		public static bool IsWordBreak(char c) { }

		[Address(RVA = "0x18D3358", Offset = "0x18D3358", Length = "0x160")]
		[Token(Token = "0x600003E")]
		public static object Parse(string jsonString) { }

		[Address(RVA = "0x18D3BDC", Offset = "0x18D3BDC", Length = "0xE4")]
		[Token(Token = "0x6000041")]
		private List<Object> ParseArray() { }

		[Address(RVA = "0x18D3CC0", Offset = "0x18D3CC0", Length = "0xAC")]
		[Token(Token = "0x6000043")]
		private object ParseByToken(TOKEN token) { }

		[Address(RVA = "0x18D3D6C", Offset = "0x18D3D6C", Length = "0x13C")]
		[Token(Token = "0x6000045")]
		private object ParseNumber() { }

		[Address(RVA = "0x18D3674", Offset = "0x18D3674", Length = "0x124")]
		[Token(Token = "0x6000040")]
		private Dictionary<String, Object> ParseObject() { }

		[Address(RVA = "0x18D3960", Offset = "0x18D3960", Length = "0x27C")]
		[Token(Token = "0x6000044")]
		private string ParseString() { }

		[Address(RVA = "0x18D3630", Offset = "0x18D3630", Length = "0x1C")]
		[Token(Token = "0x6000042")]
		private object ParseValue() { }

	}

	[Token(Token = "0x2000018")]
	private sealed class Serializer
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002E")]
		private readonly StringBuilder builder; //Field offset: 0x10

		[Address(RVA = "0x18D40D0", Offset = "0x18D40D0", Length = "0x64")]
		[Token(Token = "0x600004B")]
		private Serializer() { }

		[Address(RVA = "0x18D34B8", Offset = "0x18D34B8", Length = "0x74")]
		[Token(Token = "0x600004C")]
		public static string Serialize(object obj) { }

		[Address(RVA = "0x18D45A8", Offset = "0x18D45A8", Length = "0x324")]
		[Token(Token = "0x600004F")]
		private void SerializeArray(IList anArray) { }

		[Address(RVA = "0x18D48CC", Offset = "0x18D48CC", Length = "0x440")]
		[Token(Token = "0x600004E")]
		private void SerializeObject(IDictionary obj) { }

		[Address(RVA = "0x18D4D0C", Offset = "0x18D4D0C", Length = "0x228")]
		[Token(Token = "0x6000051")]
		private void SerializeOther(object value) { }

		[Address(RVA = "0x18D42D0", Offset = "0x18D42D0", Length = "0x2D8")]
		[Token(Token = "0x6000050")]
		private void SerializeString(string str) { }

		[Address(RVA = "0x18D4134", Offset = "0x18D4134", Length = "0x19C")]
		[Token(Token = "0x600004D")]
		private void SerializeValue(object value) { }

	}


	[Address(RVA = "0x18D2EB4", Offset = "0x18D2EB4", Length = "0x2C")]
	[Token(Token = "0x600003A")]
	public static object Deserialize(string json) { }

	[Address(RVA = "0x18D2E84", Offset = "0x18D2E84", Length = "0x4")]
	[Token(Token = "0x600003B")]
	public static string Serialize(object obj) { }

}

