namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x200031C")]
public class ActivatedClientTypeEntry : TypeEntry
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D28")]
	private string applicationUrl; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D29")]
	private Type obj_type; //Field offset: 0x28

	[Token(Token = "0x170002B6")]
	public string ApplicationUrl
	{
		[Address(RVA = "0x118C1B4", Offset = "0x118C1B4", Length = "0x8")]
		[Token(Token = "0x60019CA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B7")]
	public IContextAttribute[] ContextAttributes
	{
		[Address(RVA = "0x118C1BC", Offset = "0x118C1BC", Length = "0x8")]
		[Token(Token = "0x60019CB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B8")]
	public Type ObjectType
	{
		[Address(RVA = "0x118C1C4", Offset = "0x118C1C4", Length = "0x8")]
		[Token(Token = "0x60019CC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x118C09C", Offset = "0x118C09C", Length = "0x108")]
	[Token(Token = "0x60019C9")]
	public ActivatedClientTypeEntry(string typeName, string assemblyName, string appUrl) { }

	[Address(RVA = "0x118C1B4", Offset = "0x118C1B4", Length = "0x8")]
	[Token(Token = "0x60019CA")]
	public string get_ApplicationUrl() { }

	[Address(RVA = "0x118C1BC", Offset = "0x118C1BC", Length = "0x8")]
	[Token(Token = "0x60019CB")]
	public IContextAttribute[] get_ContextAttributes() { }

	[Address(RVA = "0x118C1C4", Offset = "0x118C1C4", Length = "0x8")]
	[Token(Token = "0x60019CC")]
	public Type get_ObjectType() { }

	[Address(RVA = "0x118C1CC", Offset = "0x118C1CC", Length = "0x14")]
	[Token(Token = "0x60019CD")]
	public virtual string ToString() { }

}

