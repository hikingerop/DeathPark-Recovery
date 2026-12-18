namespace UnityEngine.Rendering;

[Token(Token = "0x2000330")]
public struct ShaderTagId : IEquatable<ShaderTagId>
{
	[Token(Token = "0x40009C5")]
	public static readonly ShaderTagId none; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40009C6")]
	private int m_Id; //Field offset: 0x0

	[Token(Token = "0x170002C8")]
	internal int id
	{
		[Address(RVA = "0x1A638B0", Offset = "0x1A638B0", Length = "0x8")]
		[Token(Token = "0x6001219")]
		internal get { } //Length: 8
		[Address(RVA = "0x1A63A64", Offset = "0x1A63A64", Length = "0x8")]
		[Token(Token = "0x600121A")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x1A68CB0", Offset = "0x1A68CB0", Length = "0x20")]
	[Token(Token = "0x6001218")]
	public ShaderTagId(string name) { }

	[Address(RVA = "0x1A68CD0", Offset = "0x1A68CD0", Length = "0x78")]
	[Token(Token = "0x600121B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A63CF0", Offset = "0x1A63CF0", Length = "0x10")]
	[Token(Token = "0x600121C")]
	public override bool Equals(ShaderTagId other) { }

	[Address(RVA = "0x1A638B0", Offset = "0x1A638B0", Length = "0x8")]
	[Token(Token = "0x6001219")]
	internal int get_id() { }

	[Address(RVA = "0x1A67364", Offset = "0x1A67364", Length = "0x20")]
	[Token(Token = "0x600121D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A67138", Offset = "0x1A67138", Length = "0xC")]
	[Token(Token = "0x600121E")]
	public static bool op_Equality(ShaderTagId tag1, ShaderTagId tag2) { }

	[Address(RVA = "0x1A68D48", Offset = "0x1A68D48", Length = "0xC")]
	[Token(Token = "0x600121F")]
	public static bool op_Inequality(ShaderTagId tag1, ShaderTagId tag2) { }

	[Address(RVA = "0x1A63A64", Offset = "0x1A63A64", Length = "0x8")]
	[Token(Token = "0x600121A")]
	internal void set_id(int value) { }

}

