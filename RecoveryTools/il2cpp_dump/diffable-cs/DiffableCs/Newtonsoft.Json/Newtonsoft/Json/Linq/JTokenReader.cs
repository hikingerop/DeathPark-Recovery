namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000EF")]
public class JTokenReader : JsonReader, IJsonLineInfo
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000363")]
	private readonly JToken _root; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Nullable(2)]
	[Token(Token = "0x4000364")]
	private string _initialPath; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Nullable(2)]
	[Token(Token = "0x4000365")]
	private JToken _parent; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Nullable(2)]
	[Token(Token = "0x4000366")]
	private JToken _current; //Field offset: 0x90

	[Nullable(2)]
	[Token(Token = "0x17000149")]
	public JToken CurrentToken
	{
		[Address(RVA = "0x1382FDC", Offset = "0x1382FDC", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x600076F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700014A")]
	private override int Newtonsoft.Json.IJsonLineInfo.LineNumber
	{
		[Address(RVA = "0x1383B90", Offset = "0x1383B90", Length = "0xB8")]
		[Token(Token = "0x600077A")]
		private get { } //Length: 184
	}

	[Token(Token = "0x1700014B")]
	private override int Newtonsoft.Json.IJsonLineInfo.LinePosition
	{
		[Address(RVA = "0x1383C48", Offset = "0x1383C48", Length = "0xB8")]
		[Token(Token = "0x600077B")]
		private get { } //Length: 184
	}

	[Token(Token = "0x1700014C")]
	public virtual string Path
	{
		[Address(RVA = "0x1383D00", Offset = "0x1383D00", Length = "0xE0")]
		[Token(Token = "0x600077C")]
		 get { } //Length: 224
	}

	[Address(RVA = "0x1381654", Offset = "0x1381654", Length = "0x6C")]
	[Token(Token = "0x6000770")]
	public JTokenReader(JToken token) { }

	[Address(RVA = "0x1382FDC", Offset = "0x1382FDC", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x600076F")]
	public JToken get_CurrentToken() { }

	[Address(RVA = "0x1383D00", Offset = "0x1383D00", Length = "0xE0")]
	[Token(Token = "0x600077C")]
	public virtual string get_Path() { }

	[Address(RVA = "0x1383960", Offset = "0x1383960", Length = "0x15C")]
	[Token(Token = "0x6000774")]
	private Nullable<JsonToken> GetEndToken(JContainer c) { }

	[Address(RVA = "0x1383B90", Offset = "0x1383B90", Length = "0xB8")]
	[Token(Token = "0x600077A")]
	private override int Newtonsoft.Json.IJsonLineInfo.get_LineNumber() { }

	[Address(RVA = "0x1383C48", Offset = "0x1383C48", Length = "0xB8")]
	[Token(Token = "0x600077B")]
	private override int Newtonsoft.Json.IJsonLineInfo.get_LinePosition() { }

	[Address(RVA = "0x1383ADC", Offset = "0x1383ADC", Length = "0xB4")]
	[Token(Token = "0x6000779")]
	private override bool Newtonsoft.Json.IJsonLineInfo.HasLineInfo() { }

	[Address(RVA = "0x1382FE4", Offset = "0x1382FE4", Length = "0xD0")]
	[Token(Token = "0x6000771")]
	public virtual bool Read() { }

	[Address(RVA = "0x13830B4", Offset = "0x13830B4", Length = "0x68")]
	[Token(Token = "0x6000775")]
	private bool ReadInto(JContainer c) { }

	[Address(RVA = "0x138311C", Offset = "0x138311C", Length = "0xB4")]
	[Token(Token = "0x6000772")]
	private bool ReadOver(JToken t) { }

	[Address(RVA = "0x13837F0", Offset = "0x13837F0", Length = "0x20")]
	[Token(Token = "0x6000773")]
	private bool ReadToEnd() { }

	[Address(RVA = "0x1383ABC", Offset = "0x1383ABC", Length = "0x20")]
	[NullableContext(2)]
	[Token(Token = "0x6000778")]
	private string SafeToString(object value) { }

	[Address(RVA = "0x1383810", Offset = "0x1383810", Length = "0x150")]
	[Token(Token = "0x6000776")]
	private bool SetEnd(JContainer c) { }

	[Address(RVA = "0x13831D0", Offset = "0x13831D0", Length = "0x620")]
	[Token(Token = "0x6000777")]
	private void SetToken(JToken token) { }

}

