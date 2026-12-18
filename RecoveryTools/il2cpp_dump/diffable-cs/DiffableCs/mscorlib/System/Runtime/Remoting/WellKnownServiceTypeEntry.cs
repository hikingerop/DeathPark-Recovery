namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x200033A")]
public class WellKnownServiceTypeEntry : TypeEntry
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000D86")]
	private Type obj_type; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000D87")]
	private string obj_uri; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000D88")]
	private WellKnownObjectMode obj_mode; //Field offset: 0x30

	[Token(Token = "0x170002DE")]
	public WellKnownObjectMode Mode
	{
		[Address(RVA = "0x119D99C", Offset = "0x119D99C", Length = "0x8")]
		[Token(Token = "0x6001A9C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DF")]
	public Type ObjectType
	{
		[Address(RVA = "0x119D9A4", Offset = "0x119D9A4", Length = "0x8")]
		[Token(Token = "0x6001A9D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002E0")]
	public string ObjectUri
	{
		[Address(RVA = "0x119D9AC", Offset = "0x119D9AC", Length = "0x8")]
		[Token(Token = "0x6001A9E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1195E64", Offset = "0x1195E64", Length = "0x114")]
	[Token(Token = "0x6001A9B")]
	public WellKnownServiceTypeEntry(string typeName, string assemblyName, string objectUri, WellKnownObjectMode mode) { }

	[Address(RVA = "0x119D99C", Offset = "0x119D99C", Length = "0x8")]
	[Token(Token = "0x6001A9C")]
	public WellKnownObjectMode get_Mode() { }

	[Address(RVA = "0x119D9A4", Offset = "0x119D9A4", Length = "0x8")]
	[Token(Token = "0x6001A9D")]
	public Type get_ObjectType() { }

	[Address(RVA = "0x119D9AC", Offset = "0x119D9AC", Length = "0x8")]
	[Token(Token = "0x6001A9E")]
	public string get_ObjectUri() { }

	[Address(RVA = "0x119D9B4", Offset = "0x119D9B4", Length = "0xD4")]
	[Token(Token = "0x6001A9F")]
	public virtual string ToString() { }

}

