namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4))]
[Token(Token = "0x200011A")]
public sealed class DefaultEventAttribute : Attribute
{
	[Token(Token = "0x40004D0")]
	public static readonly DefaultEventAttribute Default; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004CF")]
	private readonly string <Name>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000150")]
	public string Name
	{
		[Address(RVA = "0x171C61C", Offset = "0x171C61C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600069E")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x171C6A0", Offset = "0x171C6A0", Length = "0x60")]
	[Token(Token = "0x60006A1")]
	private static DefaultEventAttribute() { }

	[Address(RVA = "0x171C5F4", Offset = "0x171C5F4", Length = "0x28")]
	[Token(Token = "0x600069D")]
	public DefaultEventAttribute(string name) { }

	[Address(RVA = "0x171C624", Offset = "0x171C624", Length = "0x74")]
	[Token(Token = "0x600069F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x171C61C", Offset = "0x171C61C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600069E")]
	public string get_Name() { }

	[Address(RVA = "0x171C698", Offset = "0x171C698", Length = "0x8")]
	[Token(Token = "0x60006A0")]
	public virtual int GetHashCode() { }

}

