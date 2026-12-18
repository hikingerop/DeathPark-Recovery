namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x200012F")]
public sealed class ListBindableAttribute : Attribute
{
	[Token(Token = "0x40004EE")]
	public static readonly ListBindableAttribute Yes; //Field offset: 0x0
	[Token(Token = "0x40004EF")]
	public static readonly ListBindableAttribute No; //Field offset: 0x8
	[Token(Token = "0x40004F0")]
	public static readonly ListBindableAttribute Default; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004F1")]
	private bool _isDefault; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40004F2")]
	private readonly bool <ListBindable>k__BackingField; //Field offset: 0x11

	[Token(Token = "0x1700016E")]
	public bool ListBindable
	{
		[Address(RVA = "0x1720730", Offset = "0x1720730", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000722")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1720850", Offset = "0x1720850", Length = "0x8C")]
	[Token(Token = "0x6000726")]
	private static ListBindableAttribute() { }

	[Address(RVA = "0x1720708", Offset = "0x1720708", Length = "0x28")]
	[Token(Token = "0x6000721")]
	public ListBindableAttribute(bool listBindable) { }

	[Address(RVA = "0x1720738", Offset = "0x1720738", Length = "0x8C")]
	[Token(Token = "0x6000723")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1720730", Offset = "0x1720730", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000722")]
	public bool get_ListBindable() { }

	[Address(RVA = "0x17207C4", Offset = "0x17207C4", Length = "0x8")]
	[Token(Token = "0x6000724")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17207CC", Offset = "0x17207CC", Length = "0x84")]
	[Token(Token = "0x6000725")]
	public virtual bool IsDefaultAttribute() { }

}

