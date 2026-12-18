namespace UnityEngine.TextCore.Text;

[Token(Token = "0x2000034")]
public class SpriteCharacter : TextElement
{
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x400014D")]
	private string m_Name; //Field offset: 0x30

	[Token(Token = "0x17000033")]
	public string name
	{
		[Address(RVA = "0x1AF6370", Offset = "0x1AF6370", Length = "0x8")]
		[Token(Token = "0x6000147")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1AF71CC", Offset = "0x1AF71CC", Length = "0x20")]
	[Token(Token = "0x6000148")]
	public SpriteCharacter() { }

	[Address(RVA = "0x1AF6370", Offset = "0x1AF6370", Length = "0x8")]
	[Token(Token = "0x6000147")]
	public string get_name() { }

}

