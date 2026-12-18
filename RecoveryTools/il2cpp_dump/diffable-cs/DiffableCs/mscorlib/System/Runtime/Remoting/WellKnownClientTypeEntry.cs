namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x2000338")]
public class WellKnownClientTypeEntry : TypeEntry
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D80")]
	private Type obj_type; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D81")]
	private string obj_url; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D82")]
	private string app_url; //Field offset: 0x30

	[Token(Token = "0x170002DB")]
	public string ApplicationUrl
	{
		[Address(RVA = "0x119D960", Offset = "0x119D960", Length = "0x8")]
		[Token(Token = "0x6001A97")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DC")]
	public Type ObjectType
	{
		[Address(RVA = "0x119D968", Offset = "0x119D968", Length = "0x8")]
		[Token(Token = "0x6001A98")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DD")]
	public string ObjectUrl
	{
		[Address(RVA = "0x119D970", Offset = "0x119D970", Length = "0x8")]
		[Token(Token = "0x6001A99")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1195D5C", Offset = "0x1195D5C", Length = "0x108")]
	[Token(Token = "0x6001A96")]
	public WellKnownClientTypeEntry(string typeName, string assemblyName, string objectUrl) { }

	[Address(RVA = "0x119D960", Offset = "0x119D960", Length = "0x8")]
	[Token(Token = "0x6001A97")]
	public string get_ApplicationUrl() { }

	[Address(RVA = "0x119D968", Offset = "0x119D968", Length = "0x8")]
	[Token(Token = "0x6001A98")]
	public Type get_ObjectType() { }

	[Address(RVA = "0x119D970", Offset = "0x119D970", Length = "0x8")]
	[Token(Token = "0x6001A99")]
	public string get_ObjectUrl() { }

	[Address(RVA = "0x119D978", Offset = "0x119D978", Length = "0x24")]
	[Token(Token = "0x6001A9A")]
	public virtual string ToString() { }

}

