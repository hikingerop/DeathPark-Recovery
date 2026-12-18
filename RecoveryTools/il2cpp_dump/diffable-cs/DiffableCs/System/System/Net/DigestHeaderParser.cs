namespace System.Net;

[Token(Token = "0x2000243")]
internal class DigestHeaderParser
{
	[Token(Token = "0x4000901")]
	private static String[] keywords; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008FE")]
	private string header; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008FF")]
	private int length; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000900")]
	private int pos; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000902")]
	private String[] values; //Field offset: 0x20

	[Token(Token = "0x1700032E")]
	public string Algorithm
	{
		[Address(RVA = "0x1778298", Offset = "0x1778298", Length = "0x2C")]
		[Token(Token = "0x6000EC2")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700032D")]
	public string Nonce
	{
		[Address(RVA = "0x177826C", Offset = "0x177826C", Length = "0x2C")]
		[Token(Token = "0x6000EC1")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700032C")]
	public string Opaque
	{
		[Address(RVA = "0x1778240", Offset = "0x1778240", Length = "0x2C")]
		[Token(Token = "0x6000EC0")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700032F")]
	public string QOP
	{
		[Address(RVA = "0x17782C4", Offset = "0x17782C4", Length = "0x2C")]
		[Token(Token = "0x6000EC3")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700032B")]
	public string Realm
	{
		[Address(RVA = "0x1778218", Offset = "0x1778218", Length = "0x28")]
		[Token(Token = "0x6000EBF")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1778738", Offset = "0x1778738", Length = "0x128")]
	[Token(Token = "0x6000EC8")]
	private static DigestHeaderParser() { }

	[Address(RVA = "0x1778164", Offset = "0x1778164", Length = "0xB4")]
	[Token(Token = "0x6000EBE")]
	public DigestHeaderParser(string header) { }

	[Address(RVA = "0x1778298", Offset = "0x1778298", Length = "0x2C")]
	[Token(Token = "0x6000EC2")]
	public string get_Algorithm() { }

	[Address(RVA = "0x177826C", Offset = "0x177826C", Length = "0x2C")]
	[Token(Token = "0x6000EC1")]
	public string get_Nonce() { }

	[Address(RVA = "0x1778240", Offset = "0x1778240", Length = "0x2C")]
	[Token(Token = "0x6000EC0")]
	public string get_Opaque() { }

	[Address(RVA = "0x17782C4", Offset = "0x17782C4", Length = "0x2C")]
	[Token(Token = "0x6000EC3")]
	public string get_QOP() { }

	[Address(RVA = "0x1778218", Offset = "0x1778218", Length = "0x28")]
	[Token(Token = "0x6000EBF")]
	public string get_Realm() { }

	[Address(RVA = "0x17786A8", Offset = "0x17786A8", Length = "0x90")]
	[Token(Token = "0x6000EC6")]
	private string GetKey() { }

	[Address(RVA = "0x1778488", Offset = "0x1778488", Length = "0x1A0")]
	[Token(Token = "0x6000EC7")]
	private bool GetKeywordAndValue(out string key, out string value) { }

	[Address(RVA = "0x17782F0", Offset = "0x17782F0", Length = "0x198")]
	[Token(Token = "0x6000EC4")]
	public bool Parse() { }

	[Address(RVA = "0x1778628", Offset = "0x1778628", Length = "0x80")]
	[Token(Token = "0x6000EC5")]
	private void SkipWhitespace() { }

}

