namespace Mono.Security.X509;

[Token(Token = "0x2000016")]
public class X509Extension
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400006F")]
	protected string extnOid; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000070")]
	protected bool extnCritical; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000071")]
	protected ASN1 extnValue; //Field offset: 0x20

	[Token(Token = "0x1700003F")]
	public bool Critical
	{
		[Address(RVA = "0x1103218", Offset = "0x1103218", Length = "0x8")]
		[Token(Token = "0x60000BE")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700003E")]
	public string Oid
	{
		[Address(RVA = "0x1103210", Offset = "0x1103210", Length = "0x8")]
		[Token(Token = "0x60000BD")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000040")]
	public ASN1 Value
	{
		[Address(RVA = "0x11031DC", Offset = "0x11031DC", Length = "0x2C")]
		[Token(Token = "0x60000BF")]
		 get { } //Length: 44
	}

	[Address(RVA = "0x1102DE4", Offset = "0x1102DE4", Length = "0x2B8")]
	[Token(Token = "0x60000B9")]
	public X509Extension(ASN1 asn1) { }

	[Address(RVA = "0x110309C", Offset = "0x110309C", Length = "0x140")]
	[Token(Token = "0x60000BA")]
	public X509Extension(X509Extension extension) { }

	[Address(RVA = "0x1103208", Offset = "0x1103208", Length = "0x4")]
	[Token(Token = "0x60000BB")]
	protected override void Decode() { }

	[Address(RVA = "0x110320C", Offset = "0x110320C", Length = "0x4")]
	[Token(Token = "0x60000BC")]
	protected override void Encode() { }

	[Address(RVA = "0x1103220", Offset = "0x1103220", Length = "0x12C")]
	[Token(Token = "0x60000C0")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1103218", Offset = "0x1103218", Length = "0x8")]
	[Token(Token = "0x60000BE")]
	public bool get_Critical() { }

	[Address(RVA = "0x1103210", Offset = "0x1103210", Length = "0x8")]
	[Token(Token = "0x60000BD")]
	public string get_Oid() { }

	[Address(RVA = "0x11031DC", Offset = "0x11031DC", Length = "0x2C")]
	[Token(Token = "0x60000BF")]
	public ASN1 get_Value() { }

	[Address(RVA = "0x110334C", Offset = "0x110334C", Length = "0x1C")]
	[Token(Token = "0x60000C1")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1103590", Offset = "0x1103590", Length = "0xD8")]
	[Token(Token = "0x60000C3")]
	public virtual string ToString() { }

	[Address(RVA = "0x1103368", Offset = "0x1103368", Length = "0x228")]
	[Token(Token = "0x60000C2")]
	private void WriteLine(StringBuilder sb, int n, int pos) { }

}

