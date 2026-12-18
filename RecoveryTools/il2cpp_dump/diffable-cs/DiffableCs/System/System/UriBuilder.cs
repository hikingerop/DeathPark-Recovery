namespace System;

[Token(Token = "0x2000074")]
public class UriBuilder
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400015B")]
	private bool _changed; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400015C")]
	private string _fragment; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400015D")]
	private string _host; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400015E")]
	private string _password; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400015F")]
	private string _path; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000160")]
	private int _port; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000161")]
	private string _query; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000162")]
	private string _scheme; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000163")]
	private string _schemeDelimiter; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000164")]
	private Uri _uri; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000165")]
	private string _username; //Field offset: 0x60

	[Token(Token = "0x17000055")]
	public string Path
	{
		[Address(RVA = "0x16D825C", Offset = "0x16D825C", Length = "0xB4")]
		[Token(Token = "0x60001A2")]
		 set { } //Length: 180
	}

	[Token(Token = "0x17000056")]
	public Uri Uri
	{
		[Address(RVA = "0x16D8310", Offset = "0x16D8310", Length = "0x90")]
		[Token(Token = "0x60001A3")]
		 get { } //Length: 144
	}

	[Address(RVA = "0x16D7E28", Offset = "0x16D7E28", Length = "0x15C")]
	[Token(Token = "0x60001A0")]
	public UriBuilder(Uri uri) { }

	[Address(RVA = "0x16D83A0", Offset = "0x16D83A0", Length = "0x5C")]
	[Token(Token = "0x60001A4")]
	public virtual bool Equals(object rparam) { }

	[Address(RVA = "0x16D8310", Offset = "0x16D8310", Length = "0x90")]
	[Token(Token = "0x60001A3")]
	public Uri get_Uri() { }

	[Address(RVA = "0x16D83FC", Offset = "0x16D83FC", Length = "0x20")]
	[Token(Token = "0x60001A5")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x16D7F84", Offset = "0x16D7F84", Length = "0x174")]
	[Token(Token = "0x60001A1")]
	private void Init(Uri uri) { }

	[Address(RVA = "0x16D825C", Offset = "0x16D825C", Length = "0xB4")]
	[Token(Token = "0x60001A2")]
	public void set_Path(string value) { }

	[Address(RVA = "0x16D80F8", Offset = "0x16D80F8", Length = "0x164")]
	[Token(Token = "0x60001A6")]
	private void SetFieldsFromUri(Uri uri) { }

	[Address(RVA = "0x16D841C", Offset = "0x16D841C", Length = "0x39C")]
	[Token(Token = "0x60001A7")]
	public virtual string ToString() { }

}

