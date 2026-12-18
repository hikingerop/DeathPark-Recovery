namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000051")]
internal struct CharacterSubstitution
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40002EF")]
	public int index; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40002F0")]
	public uint unicode; //Field offset: 0x4

	[Address(RVA = "0x1AFC6F8", Offset = "0x1AFC6F8", Length = "0x8")]
	[Token(Token = "0x60001F7")]
	public CharacterSubstitution(int index, uint unicode) { }

}

