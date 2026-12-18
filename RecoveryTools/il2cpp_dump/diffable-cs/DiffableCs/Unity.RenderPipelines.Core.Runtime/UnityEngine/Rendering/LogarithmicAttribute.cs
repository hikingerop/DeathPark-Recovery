namespace UnityEngine.Rendering;

[Token(Token = "0x2000125")]
internal class LogarithmicAttribute : PropertyAttribute
{
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000554")]
	public int min; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000555")]
	public int max; //Field offset: 0x18

	[Address(RVA = "0x191D604", Offset = "0x191D604", Length = "0x2C")]
	[Token(Token = "0x6000998")]
	public LogarithmicAttribute(int min, int max) { }

}

