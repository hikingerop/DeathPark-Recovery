namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000053")]
internal struct HighlightState
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002F6")]
	public Color32 color; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40002F7")]
	public Offset padding; //Field offset: 0x4

	[Address(RVA = "0x1AFC8E8", Offset = "0x1AFC8E8", Length = "0x10")]
	[Token(Token = "0x6000203")]
	public HighlightState(Color32 color, Offset padding) { }

	[Address(RVA = "0x1AFCA9C", Offset = "0x1AFCA9C", Length = "0x80")]
	[Token(Token = "0x6000207")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1AFCA30", Offset = "0x1AFCA30", Length = "0x6C")]
	[Token(Token = "0x6000206")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1AFC8F8", Offset = "0x1AFC8F8", Length = "0xF0")]
	[Token(Token = "0x6000204")]
	public static bool op_Equality(HighlightState lhs, HighlightState rhs) { }

	[Address(RVA = "0x1AFC9E8", Offset = "0x1AFC9E8", Length = "0x48")]
	[Token(Token = "0x6000205")]
	public static bool op_Inequality(HighlightState lhs, HighlightState rhs) { }

}

