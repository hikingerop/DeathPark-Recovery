namespace UnityEngine.ProBuilder;

[Token(Token = "0x2000026")]
internal sealed class HandleConstraint2D
{
	[Token(Token = "0x400008B")]
	public static readonly HandleConstraint2D None; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000089")]
	public int x; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400008A")]
	public int y; //Field offset: 0x14

	[Address(RVA = "0x17FB724", Offset = "0x17FB724", Length = "0x64")]
	[Token(Token = "0x6000117")]
	private static HandleConstraint2D() { }

	[Address(RVA = "0x17FB438", Offset = "0x17FB438", Length = "0x2C")]
	[Token(Token = "0x600010E")]
	public HandleConstraint2D(int x, int y) { }

	[Address(RVA = "0x17FB59C", Offset = "0x17FB59C", Length = "0x80")]
	[Token(Token = "0x6000115")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x17FB594", Offset = "0x17FB594", Length = "0x8")]
	[Token(Token = "0x6000114")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17FB464", Offset = "0x17FB464", Length = "0x74")]
	[Token(Token = "0x600010F")]
	public HandleConstraint2D Inverse() { }

	[Address(RVA = "0x17FB4F0", Offset = "0x17FB4F0", Length = "0x24")]
	[Token(Token = "0x6000111")]
	public Vector2 InverseMask(Vector2 v) { }

	[Address(RVA = "0x17FB4D8", Offset = "0x17FB4D8", Length = "0x18")]
	[Token(Token = "0x6000110")]
	public Vector2 Mask(Vector2 v) { }

	[Address(RVA = "0x17FB514", Offset = "0x17FB514", Length = "0x40")]
	[Token(Token = "0x6000112")]
	public static bool op_Equality(HandleConstraint2D a, HandleConstraint2D b) { }

	[Address(RVA = "0x17FB554", Offset = "0x17FB554", Length = "0x40")]
	[Token(Token = "0x6000113")]
	public static bool op_Inequality(HandleConstraint2D a, HandleConstraint2D b) { }

	[Address(RVA = "0x17FB61C", Offset = "0x17FB61C", Length = "0x108")]
	[Token(Token = "0x6000116")]
	public virtual string ToString() { }

}

