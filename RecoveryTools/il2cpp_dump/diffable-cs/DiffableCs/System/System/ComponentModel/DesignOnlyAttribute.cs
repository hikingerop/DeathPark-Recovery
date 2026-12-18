namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x20000FC")]
public sealed class DesignOnlyAttribute : Attribute
{
	[Token(Token = "0x400049B")]
	public static readonly DesignOnlyAttribute Yes; //Field offset: 0x0
	[Token(Token = "0x400049C")]
	public static readonly DesignOnlyAttribute No; //Field offset: 0x8
	[Token(Token = "0x400049D")]
	public static readonly DesignOnlyAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400049A")]
	private readonly bool <IsDesignOnly>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000133")]
	public bool IsDesignOnly
	{
		[Address(RVA = "0x1712A4C", Offset = "0x1712A4C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061A")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1712CB0", Offset = "0x1712CB0", Length = "0x88")]
	[Token(Token = "0x600061E")]
	private static DesignOnlyAttribute() { }

	[Address(RVA = "0x1712A24", Offset = "0x1712A24", Length = "0x28")]
	[Token(Token = "0x6000619")]
	public DesignOnlyAttribute(bool isDesignOnly) { }

	[Address(RVA = "0x1712A54", Offset = "0x1712A54", Length = "0x1A4")]
	[Token(Token = "0x600061B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1712A4C", Offset = "0x1712A4C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600061A")]
	public bool get_IsDesignOnly() { }

	[Address(RVA = "0x1712BF8", Offset = "0x1712BF8", Length = "0x38")]
	[Token(Token = "0x600061C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1712C30", Offset = "0x1712C30", Length = "0x80")]
	[Token(Token = "0x600061D")]
	public virtual bool IsDefaultAttribute() { }

}

