namespace System.Security.Cryptography;

[Token(Token = "0x20000C9")]
public sealed class Oid
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003AB")]
	private string _value; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003AC")]
	private string _friendlyName; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003AD")]
	private OidGroup _group; //Field offset: 0x20

	[Token(Token = "0x170000C1")]
	public string FriendlyName
	{
		[Address(RVA = "0x1700F40", Offset = "0x1700F40", Length = "0x84")]
		[Token(Token = "0x60004B8")]
		 get { } //Length: 132
	}

	[Token(Token = "0x170000C0")]
	public string Value
	{
		[Address(RVA = "0x1700F30", Offset = "0x1700F30", Length = "0x8")]
		[Token(Token = "0x60004B6")]
		 get { } //Length: 8
		[Address(RVA = "0x1700F38", Offset = "0x1700F38", Length = "0x8")]
		[Token(Token = "0x60004B7")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1700C88", Offset = "0x1700C88", Length = "0x8")]
	[Token(Token = "0x60004B1")]
	public Oid() { }

	[Address(RVA = "0x1700C90", Offset = "0x1700C90", Length = "0x8C")]
	[Token(Token = "0x60004B2")]
	public Oid(string oid) { }

	[Address(RVA = "0x1700D1C", Offset = "0x1700D1C", Length = "0x2C")]
	[Token(Token = "0x60004B3")]
	public Oid(string value, string friendlyName) { }

	[Address(RVA = "0x1700D48", Offset = "0x1700D48", Length = "0x80")]
	[Token(Token = "0x60004B4")]
	public Oid(Oid oid) { }

	[Address(RVA = "0x1700EF4", Offset = "0x1700EF4", Length = "0x3C")]
	[Token(Token = "0x60004B9")]
	private Oid(string value, string friendlyName, OidGroup group) { }

	[Address(RVA = "0x1700DC8", Offset = "0x1700DC8", Length = "0x12C")]
	[Token(Token = "0x60004B5")]
	public static Oid FromOidValue(string oidValue, OidGroup group) { }

	[Address(RVA = "0x1700F40", Offset = "0x1700F40", Length = "0x84")]
	[Token(Token = "0x60004B8")]
	public string get_FriendlyName() { }

	[Address(RVA = "0x1700F30", Offset = "0x1700F30", Length = "0x8")]
	[Token(Token = "0x60004B6")]
	public string get_Value() { }

	[Address(RVA = "0x1700F38", Offset = "0x1700F38", Length = "0x8")]
	[Token(Token = "0x60004B7")]
	public void set_Value(string value) { }

}

