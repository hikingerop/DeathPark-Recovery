namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x200011B")]
public sealed class DefaultPropertyAttribute : Attribute
{
	[Token(Token = "0x40004D2")]
	public static readonly DefaultPropertyAttribute Default; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004D1")]
	private readonly string <Name>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000151")]
	public string Name
	{
		[Address(RVA = "0x171C728", Offset = "0x171C728", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006A3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x171C7AC", Offset = "0x171C7AC", Length = "0x60")]
	[Token(Token = "0x60006A6")]
	private static DefaultPropertyAttribute() { }

	[Address(RVA = "0x171C700", Offset = "0x171C700", Length = "0x28")]
	[Token(Token = "0x60006A2")]
	public DefaultPropertyAttribute(string name) { }

	[Address(RVA = "0x171C730", Offset = "0x171C730", Length = "0x74")]
	[Token(Token = "0x60006A4")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x171C728", Offset = "0x171C728", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006A3")]
	public string get_Name() { }

	[Address(RVA = "0x171C7A4", Offset = "0x171C7A4", Length = "0x8")]
	[Token(Token = "0x60006A5")]
	public virtual int GetHashCode() { }

}

