namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x20000FA")]
public sealed class BrowsableAttribute : Attribute
{
	[Token(Token = "0x4000496")]
	public static readonly BrowsableAttribute Yes; //Field offset: 0x0
	[Token(Token = "0x4000497")]
	public static readonly BrowsableAttribute No; //Field offset: 0x8
	[Token(Token = "0x4000498")]
	public static readonly BrowsableAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000499")]
	private readonly bool <Browsable>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000131")]
	public bool Browsable
	{
		[Address(RVA = "0x1712208", Offset = "0x1712208", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000613")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1712454", Offset = "0x1712454", Length = "0x8C")]
	[Token(Token = "0x6000617")]
	private static BrowsableAttribute() { }

	[Address(RVA = "0x17121E0", Offset = "0x17121E0", Length = "0x28")]
	[Token(Token = "0x6000612")]
	public BrowsableAttribute(bool browsable) { }

	[Address(RVA = "0x1712210", Offset = "0x1712210", Length = "0x1A4")]
	[Token(Token = "0x6000614")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1712208", Offset = "0x1712208", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000613")]
	public bool get_Browsable() { }

	[Address(RVA = "0x17123B4", Offset = "0x17123B4", Length = "0x38")]
	[Token(Token = "0x6000615")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17123EC", Offset = "0x17123EC", Length = "0x68")]
	[Token(Token = "0x6000616")]
	public virtual bool IsDefaultAttribute() { }

}

