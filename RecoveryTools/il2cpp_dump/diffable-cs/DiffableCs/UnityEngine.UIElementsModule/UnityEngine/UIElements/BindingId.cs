namespace UnityEngine.UIElements;

[IsReadOnly]
[Token(Token = "0x20004E2")]
public struct BindingId : IEquatable<BindingId>
{
	[Token(Token = "0x4001007")]
	public static readonly BindingId Invalid; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001008")]
	private readonly PropertyPath m_PropertyPath; //Field offset: 0x0
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4001009")]
	private readonly string m_Path; //Field offset: 0x90

	[Address(RVA = "0x1BBAC8C", Offset = "0x1BBAC8C", Length = "0x4C")]
	[Token(Token = "0x600238B")]
	private static BindingId() { }

	[Address(RVA = "0x1BBA908", Offset = "0x1BBA908", Length = "0x58")]
	[Token(Token = "0x600237F")]
	public BindingId(string path) { }

	[Address(RVA = "0x1BBA960", Offset = "0x1BBA960", Length = "0x34")]
	[Token(Token = "0x6002380")]
	public BindingId(in PropertyPath path) { }

	[Address(RVA = "0x1BBAA74", Offset = "0x1BBAA74", Length = "0x54")]
	[Token(Token = "0x6002386")]
	public override bool Equals(BindingId other) { }

	[Address(RVA = "0x1BBAAC8", Offset = "0x1BBAAC8", Length = "0xCC")]
	[Token(Token = "0x6002387")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1BBAB94", Offset = "0x1BBAB94", Length = "0x8")]
	[Token(Token = "0x6002388")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1BBAB9C", Offset = "0x1BBAB9C", Length = "0x54")]
	[Token(Token = "0x6002389")]
	public static bool op_Equality(in BindingId lhs, in BindingId rhs) { }

	[Address(RVA = "0x1BBA994", Offset = "0x1BBA994", Length = "0x10")]
	[Token(Token = "0x6002381")]
	public static PropertyPath op_Implicit(in BindingId vep) { }

	[Address(RVA = "0x1BBA9A4", Offset = "0x1BBA9A4", Length = "0x8")]
	[Token(Token = "0x6002382")]
	public static string op_Implicit(in BindingId vep) { }

	[Address(RVA = "0x1BBA9AC", Offset = "0x1BBA9AC", Length = "0x68")]
	[Token(Token = "0x6002383")]
	public static BindingId op_Implicit(string name) { }

	[Address(RVA = "0x1BBAA14", Offset = "0x1BBAA14", Length = "0x58")]
	[Token(Token = "0x6002384")]
	public static BindingId op_Implicit(in PropertyPath path) { }

	[Address(RVA = "0x1BBABF0", Offset = "0x1BBABF0", Length = "0x9C")]
	[Token(Token = "0x600238A")]
	public static bool op_Inequality(in BindingId lhs, in BindingId rhs) { }

	[Address(RVA = "0x1BBAA6C", Offset = "0x1BBAA6C", Length = "0x8")]
	[Token(Token = "0x6002385")]
	public virtual string ToString() { }

}

