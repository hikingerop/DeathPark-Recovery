namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x200031D")]
public class ActivatedServiceTypeEntry : TypeEntry
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D2A")]
	private Type obj_type; //Field offset: 0x20

	[Token(Token = "0x170002B9")]
	public Type ObjectType
	{
		[Address(RVA = "0x118C2E0", Offset = "0x118C2E0", Length = "0x8")]
		[Token(Token = "0x60019CF")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x118C1E0", Offset = "0x118C1E0", Length = "0x100")]
	[Token(Token = "0x60019CE")]
	public ActivatedServiceTypeEntry(string typeName, string assemblyName) { }

	[Address(RVA = "0x118C2E0", Offset = "0x118C2E0", Length = "0x8")]
	[Token(Token = "0x60019CF")]
	public Type get_ObjectType() { }

	[Address(RVA = "0x118C2E8", Offset = "0x118C2E8", Length = "0x10")]
	[Token(Token = "0x60019D0")]
	public virtual string ToString() { }

}

