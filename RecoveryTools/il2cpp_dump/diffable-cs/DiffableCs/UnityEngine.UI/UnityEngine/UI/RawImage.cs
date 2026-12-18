namespace UnityEngine.UI;

[AddComponentMenu("UI/Raw Image", 12)]
[RequireComponent(typeof(CanvasRenderer))]
[Token(Token = "0x200005E")]
public class RawImage : MaskableGraphic
{
	[FieldOffset(Offset = "0xD8")]
	[FormerlySerializedAs("m_Tex")]
	[SerializeField]
	[Token(Token = "0x40001B2")]
	private Texture m_Texture; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	[Token(Token = "0x40001B3")]
	private Rect m_UVRect; //Field offset: 0xE0

	[Token(Token = "0x170000E3")]
	public virtual Texture mainTexture
	{
		[Address(RVA = "0x1CED820", Offset = "0x1CED820", Length = "0x1A4")]
		[Token(Token = "0x6000379")]
		 get { } //Length: 420
	}

	[Token(Token = "0x170000E4")]
	public Texture texture
	{
		[Address(RVA = "0x1CED9C4", Offset = "0x1CED9C4", Length = "0x8")]
		[Token(Token = "0x600037A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CED9CC", Offset = "0x1CED9CC", Length = "0xAC")]
		[Token(Token = "0x600037B")]
		 set { } //Length: 172
	}

	[Token(Token = "0x170000E5")]
	public Rect uvRect
	{
		[Address(RVA = "0x1CEDA78", Offset = "0x1CEDA78", Length = "0xC")]
		[Token(Token = "0x600037C")]
		 get { } //Length: 12
		[Address(RVA = "0x1CEDA84", Offset = "0x1CEDA84", Length = "0x4C")]
		[Token(Token = "0x600037D")]
		 set { } //Length: 76
	}

	[Address(RVA = "0x1CED7F8", Offset = "0x1CED7F8", Length = "0x28")]
	[Token(Token = "0x6000378")]
	protected RawImage() { }

	[Address(RVA = "0x1CED820", Offset = "0x1CED820", Length = "0x1A4")]
	[Token(Token = "0x6000379")]
	public virtual Texture get_mainTexture() { }

	[Address(RVA = "0x1CED9C4", Offset = "0x1CED9C4", Length = "0x8")]
	[Token(Token = "0x600037A")]
	public Texture get_texture() { }

	[Address(RVA = "0x1CEDA78", Offset = "0x1CEDA78", Length = "0xC")]
	[Token(Token = "0x600037C")]
	public Rect get_uvRect() { }

	[Address(RVA = "0x1CEE52C", Offset = "0x1CEE52C", Length = "0x3C")]
	[Token(Token = "0x6000380")]
	protected virtual void OnDidApplyAnimationProperties() { }

	[Address(RVA = "0x1CEDD80", Offset = "0x1CEDD80", Length = "0x240")]
	[Token(Token = "0x600037F")]
	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	[Address(RVA = "0x1CED9CC", Offset = "0x1CED9CC", Length = "0xAC")]
	[Token(Token = "0x600037B")]
	public void set_texture(Texture value) { }

	[Address(RVA = "0x1CEDA84", Offset = "0x1CEDA84", Length = "0x4C")]
	[Token(Token = "0x600037D")]
	public void set_uvRect(Rect value) { }

	[Address(RVA = "0x1CEDAD0", Offset = "0x1CEDAD0", Length = "0x2B0")]
	[Token(Token = "0x600037E")]
	public virtual void SetNativeSize() { }

}

