namespace System.ComponentModel;

[AttributeUsage(960)]
[Token(Token = "0x20000FF")]
public sealed class DesignerSerializationVisibilityAttribute : Attribute
{
	[Token(Token = "0x40004A7")]
	public static readonly DesignerSerializationVisibilityAttribute Content; //Field offset: 0x0
	[Token(Token = "0x40004A8")]
	public static readonly DesignerSerializationVisibilityAttribute Hidden; //Field offset: 0x8
	[Token(Token = "0x40004A9")]
	public static readonly DesignerSerializationVisibilityAttribute Visible; //Field offset: 0x10
	[Token(Token = "0x40004AA")]
	public static readonly DesignerSerializationVisibilityAttribute Default; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004AB")]
	private readonly DesignerSerializationVisibility <Visibility>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000136")]
	public DesignerSerializationVisibility Visibility
	{
		[Address(RVA = "0x1713038", Offset = "0x1713038", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000628")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1713244", Offset = "0x1713244", Length = "0xAC")]
	[Token(Token = "0x600062C")]
	private static DesignerSerializationVisibilityAttribute() { }

	[Address(RVA = "0x1713010", Offset = "0x1713010", Length = "0x28")]
	[Token(Token = "0x6000627")]
	public DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility visibility) { }

	[Address(RVA = "0x1713040", Offset = "0x1713040", Length = "0x194")]
	[Token(Token = "0x6000629")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1713038", Offset = "0x1713038", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000628")]
	public DesignerSerializationVisibility get_Visibility() { }

	[Address(RVA = "0x17131D4", Offset = "0x17131D4", Length = "0x8")]
	[Token(Token = "0x600062A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17131DC", Offset = "0x17131DC", Length = "0x68")]
	[Token(Token = "0x600062B")]
	public virtual bool IsDefaultAttribute() { }

}

