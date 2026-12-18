namespace System.Security.Claims;

[Token(Token = "0x2000316")]
public class Claim
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D0B")]
	private string m_issuer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D0C")]
	private string m_originalIssuer; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D0D")]
	private string m_type; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D0E")]
	private string m_value; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D0F")]
	private string m_valueType; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000D10")]
	private Byte[] m_userSerializationData; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000D11")]
	private Dictionary<String, String> m_properties; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000D12")]
	private object m_propertyLock; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000D13")]
	private ClaimsIdentity m_subject; //Field offset: 0x50

	[Token(Token = "0x170002AB")]
	public IDictionary<String, String> Properties
	{
		[Address(RVA = "0x1188808", Offset = "0x1188808", Length = "0x130")]
		[Token(Token = "0x6001999")]
		 get { } //Length: 304
	}

	[Token(Token = "0x170002AC")]
	public internal ClaimsIdentity Subject
	{
		[Address(RVA = "0x1188D08", Offset = "0x1188D08", Length = "0x8")]
		[Token(Token = "0x600199A")]
		 get { } //Length: 8
		[Address(RVA = "0x1188D10", Offset = "0x1188D10", Length = "0x8")]
		[Token(Token = "0x600199B")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170002AD")]
	public string Type
	{
		[Address(RVA = "0x1188D18", Offset = "0x1188D18", Length = "0x8")]
		[Token(Token = "0x600199C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002AE")]
	public string Value
	{
		[Address(RVA = "0x1188D20", Offset = "0x1188D20", Length = "0x8")]
		[Token(Token = "0x600199D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11885AC", Offset = "0x11885AC", Length = "0x20")]
	[Token(Token = "0x6001995")]
	public Claim(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject) { }

	[Address(RVA = "0x11885CC", Offset = "0x11885CC", Length = "0x23C")]
	[Token(Token = "0x6001996")]
	internal Claim(string type, string value, string valueType, string issuer, string originalIssuer, ClaimsIdentity subject, string propertyKey, string propertyValue) { }

	[Address(RVA = "0x1188938", Offset = "0x1188938", Length = "0x378")]
	[Token(Token = "0x6001997")]
	protected Claim(Claim other, ClaimsIdentity subject) { }

	[Address(RVA = "0x1188D28", Offset = "0x1188D28", Length = "0x68")]
	[Token(Token = "0x600199E")]
	public override Claim Clone(ClaimsIdentity identity) { }

	[Address(RVA = "0x1188808", Offset = "0x1188808", Length = "0x130")]
	[Token(Token = "0x6001999")]
	public IDictionary<String, String> get_Properties() { }

	[Address(RVA = "0x1188D08", Offset = "0x1188D08", Length = "0x8")]
	[Token(Token = "0x600199A")]
	public ClaimsIdentity get_Subject() { }

	[Address(RVA = "0x1188D18", Offset = "0x1188D18", Length = "0x8")]
	[Token(Token = "0x600199C")]
	public string get_Type() { }

	[Address(RVA = "0x1188D20", Offset = "0x1188D20", Length = "0x8")]
	[Token(Token = "0x600199D")]
	public string get_Value() { }

	[Address(RVA = "0x1188CB0", Offset = "0x1188CB0", Length = "0x58")]
	[OnDeserialized]
	[Token(Token = "0x6001998")]
	private void OnDeserializedMethod(StreamingContext context) { }

	[Address(RVA = "0x1188D10", Offset = "0x1188D10", Length = "0x8")]
	[Token(Token = "0x600199B")]
	internal void set_Subject(ClaimsIdentity value) { }

	[Address(RVA = "0x1188D90", Offset = "0x1188D90", Length = "0x78")]
	[Token(Token = "0x600199F")]
	public virtual string ToString() { }

}

