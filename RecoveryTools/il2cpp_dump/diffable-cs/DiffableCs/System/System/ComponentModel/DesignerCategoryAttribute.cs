namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::Class (4), AllowMultiple = False, Inherited = True)]
[Token(Token = "0x20000FD")]
public sealed class DesignerCategoryAttribute : Attribute
{
	[Token(Token = "0x400049E")]
	public static readonly DesignerCategoryAttribute Component; //Field offset: 0x0
	[Token(Token = "0x400049F")]
	public static readonly DesignerCategoryAttribute Default; //Field offset: 0x8
	[Token(Token = "0x40004A0")]
	public static readonly DesignerCategoryAttribute Form; //Field offset: 0x10
	[Token(Token = "0x40004A1")]
	public static readonly DesignerCategoryAttribute Generic; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004A2")]
	private readonly string <Category>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000134")]
	public string Category
	{
		[Address(RVA = "0x1712D90", Offset = "0x1712D90", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000621")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000135")]
	public virtual object TypeId
	{
		[Address(RVA = "0x1712EB0", Offset = "0x1712EB0", Length = "0x38")]
		[Token(Token = "0x6000625")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x1712EE8", Offset = "0x1712EE8", Length = "0x128")]
	[Token(Token = "0x6000626")]
	private static DesignerCategoryAttribute() { }

	[Address(RVA = "0x1712D38", Offset = "0x1712D38", Length = "0x30")]
	[Token(Token = "0x600061F")]
	public DesignerCategoryAttribute() { }

	[Address(RVA = "0x1712D68", Offset = "0x1712D68", Length = "0x28")]
	[Token(Token = "0x6000620")]
	public DesignerCategoryAttribute(string category) { }

	[Address(RVA = "0x1712D98", Offset = "0x1712D98", Length = "0x84")]
	[Token(Token = "0x6000622")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1712D90", Offset = "0x1712D90", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000621")]
	public string get_Category() { }

	[Address(RVA = "0x1712EB0", Offset = "0x1712EB0", Length = "0x38")]
	[Token(Token = "0x6000625")]
	public virtual object get_TypeId() { }

	[Address(RVA = "0x1712E1C", Offset = "0x1712E1C", Length = "0x1C")]
	[Token(Token = "0x6000623")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1712E38", Offset = "0x1712E38", Length = "0x78")]
	[Token(Token = "0x6000624")]
	public virtual bool IsDefaultAttribute() { }

}

