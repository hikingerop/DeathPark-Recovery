namespace UnityEngine.Rendering;

[AttributeUsage(260, AllowMultiple = False)]
[Token(Token = "0x2000032")]
public class DisplayInfoAttribute : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000B5")]
	public string name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000B6")]
	public int order; //Field offset: 0x18

	[Address(RVA = "0x18E3028", Offset = "0x18E3028", Length = "0x8")]
	[Token(Token = "0x60003FA")]
	public DisplayInfoAttribute() { }

}

