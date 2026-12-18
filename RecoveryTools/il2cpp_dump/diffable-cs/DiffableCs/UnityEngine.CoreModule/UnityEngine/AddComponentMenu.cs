namespace UnityEngine;

[Token(Token = "0x2000153")]
public sealed class AddComponentMenu : Attribute
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400058D")]
	private string m_AddComponentMenu; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400058E")]
	private int m_Ordering; //Field offset: 0x18

	[Address(RVA = "0x1A2C7AC", Offset = "0x1A2C7AC", Length = "0x2C")]
	[Token(Token = "0x60009B1")]
	public AddComponentMenu(string menuName) { }

	[Address(RVA = "0x1A2C7D8", Offset = "0x1A2C7D8", Length = "0x30")]
	[Token(Token = "0x60009B2")]
	public AddComponentMenu(string menuName, int order) { }

}

