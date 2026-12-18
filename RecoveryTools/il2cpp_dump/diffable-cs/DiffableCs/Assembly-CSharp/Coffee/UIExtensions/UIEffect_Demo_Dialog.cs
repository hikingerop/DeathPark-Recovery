namespace Coffee.UIExtensions;

[Token(Token = "0x200027F")]
public class UIEffect_Demo_Dialog : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000A45")]
	private Animator m_Animator; //Field offset: 0x20

	[Address(RVA = "0xE90BC4", Offset = "0xE90BC4", Length = "0x8")]
	[Token(Token = "0x6000DA9")]
	public UIEffect_Demo_Dialog() { }

	[Address(RVA = "0xE90B4C", Offset = "0xE90B4C", Length = "0x54")]
	[Token(Token = "0x6000DA7")]
	public void Close() { }

	[Address(RVA = "0xE90BA0", Offset = "0xE90BA0", Length = "0x24")]
	[Token(Token = "0x6000DA8")]
	public void Closed() { }

	[Address(RVA = "0xE90B28", Offset = "0xE90B28", Length = "0x24")]
	[Token(Token = "0x6000DA6")]
	public void Open() { }

}

