namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x2000336")]
public class TypeEntry
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D7B")]
	private string assembly_name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000D7C")]
	private string type_name; //Field offset: 0x18

	[Token(Token = "0x170002D8")]
	public string AssemblyName
	{
		[Address(RVA = "0x119D6E4", Offset = "0x119D6E4", Length = "0x8")]
		[Token(Token = "0x6001A8F")]
		 get { } //Length: 8
		[Address(RVA = "0x119D6EC", Offset = "0x119D6EC", Length = "0x8")]
		[Token(Token = "0x6001A90")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D9")]
	public string TypeName
	{
		[Address(RVA = "0x119D6F4", Offset = "0x119D6F4", Length = "0x8")]
		[Token(Token = "0x6001A91")]
		 get { } //Length: 8
		[Address(RVA = "0x119D6FC", Offset = "0x119D6FC", Length = "0x8")]
		[Token(Token = "0x6001A92")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x118C1A4", Offset = "0x118C1A4", Length = "0x8")]
	[Token(Token = "0x6001A8E")]
	protected TypeEntry() { }

	[Address(RVA = "0x119D6E4", Offset = "0x119D6E4", Length = "0x8")]
	[Token(Token = "0x6001A8F")]
	public string get_AssemblyName() { }

	[Address(RVA = "0x119D6F4", Offset = "0x119D6F4", Length = "0x8")]
	[Token(Token = "0x6001A91")]
	public string get_TypeName() { }

	[Address(RVA = "0x119D6EC", Offset = "0x119D6EC", Length = "0x8")]
	[Token(Token = "0x6001A90")]
	public void set_AssemblyName(string value) { }

	[Address(RVA = "0x119D6FC", Offset = "0x119D6FC", Length = "0x8")]
	[Token(Token = "0x6001A92")]
	public void set_TypeName(string value) { }

}

