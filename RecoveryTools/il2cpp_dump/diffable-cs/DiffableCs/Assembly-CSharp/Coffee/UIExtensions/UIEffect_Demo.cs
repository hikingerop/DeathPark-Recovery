namespace Coffee.UIExtensions;

[Token(Token = "0x200027E")]
public class UIEffect_Demo : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x4000A44")]
	private RectMask2D mask; //Field offset: 0x20

	[Address(RVA = "0xE90B20", Offset = "0xE90B20", Length = "0x8")]
	[Token(Token = "0x6000DA5")]
	public UIEffect_Demo() { }

	[Address(RVA = "0xE90A20", Offset = "0xE90A20", Length = "0x88")]
	[Token(Token = "0x6000DA3")]
	public void Capture(Animator anim) { }

	[Address(RVA = "0xE909CC", Offset = "0xE909CC", Length = "0x54")]
	[Token(Token = "0x6000DA2")]
	public void Close(Animator anim) { }

	[Address(RVA = "0xE90928", Offset = "0xE90928", Length = "0xA4")]
	[Token(Token = "0x6000DA1")]
	public void Open(Animator anim) { }

	[Address(RVA = "0xE90AA8", Offset = "0xE90AA8", Length = "0x78")]
	[Token(Token = "0x6000DA4")]
	public void SetCanvasOverlay(bool isOverlay) { }

	[Address(RVA = "0xE90920", Offset = "0xE90920", Length = "0x8")]
	[Token(Token = "0x6000DA0")]
	public void SetTimeScale(float scale) { }

	[Address(RVA = "0xE9089C", Offset = "0xE9089C", Length = "0x84")]
	[Token(Token = "0x6000D9F")]
	private void Start() { }

}

