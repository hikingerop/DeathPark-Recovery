namespace UnityEngine.UI;

[AddComponentMenu("UI/Effects/Shadow", 80)]
[Token(Token = "0x2000088")]
public class Shadow : BaseMeshEffect
{
	[Token(Token = "0x4000273")]
	private const float kMaxEffectDistance = 600; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000270")]
	private Color m_EffectColor; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x4000271")]
	private Vector2 m_EffectDistance; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x4000272")]
	private bool m_UseGraphicAlpha; //Field offset: 0x40

	[Token(Token = "0x17000155")]
	public Color effectColor
	{
		[Address(RVA = "0x1CFF2DC", Offset = "0x1CFF2DC", Length = "0xC")]
		[Token(Token = "0x600053F")]
		 get { } //Length: 12
		[Address(RVA = "0x1CFF2E8", Offset = "0x1CFF2E8", Length = "0xD4")]
		[Token(Token = "0x6000540")]
		 set { } //Length: 212
	}

	[Token(Token = "0x17000156")]
	public Vector2 effectDistance
	{
		[Address(RVA = "0x1CFF3BC", Offset = "0x1CFF3BC", Length = "0x8")]
		[Token(Token = "0x6000541")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFF3C4", Offset = "0x1CFF3C4", Length = "0x100")]
		[Token(Token = "0x6000542")]
		 set { } //Length: 256
	}

	[Token(Token = "0x17000157")]
	public bool useGraphicAlpha
	{
		[Address(RVA = "0x1CFF4C4", Offset = "0x1CFF4C4", Length = "0x8")]
		[Token(Token = "0x6000543")]
		 get { } //Length: 8
		[Address(RVA = "0x1CFF4CC", Offset = "0x1CFF4CC", Length = "0xB8")]
		[Token(Token = "0x6000544")]
		 set { } //Length: 184
	}

	[Address(RVA = "0x1CFF2B4", Offset = "0x1CFF2B4", Length = "0x28")]
	[Token(Token = "0x600053E")]
	protected Shadow() { }

	[Address(RVA = "0x1CFF814", Offset = "0x1CFF814", Length = "0x8")]
	[Token(Token = "0x6000546")]
	protected void ApplyShadow(List<UIVertex> verts, Color32 color, int start, int end, float x, float y) { }

	[Address(RVA = "0x1CFF584", Offset = "0x1CFF584", Length = "0x290")]
	[Token(Token = "0x6000545")]
	protected void ApplyShadowZeroAlloc(List<UIVertex> verts, Color32 color, int start, int end, float x, float y) { }

	[Address(RVA = "0x1CFF2DC", Offset = "0x1CFF2DC", Length = "0xC")]
	[Token(Token = "0x600053F")]
	public Color get_effectColor() { }

	[Address(RVA = "0x1CFF3BC", Offset = "0x1CFF3BC", Length = "0x8")]
	[Token(Token = "0x6000541")]
	public Vector2 get_effectDistance() { }

	[Address(RVA = "0x1CFF4C4", Offset = "0x1CFF4C4", Length = "0x8")]
	[Token(Token = "0x6000543")]
	public bool get_useGraphicAlpha() { }

	[Address(RVA = "0x1CFF81C", Offset = "0x1CFF81C", Length = "0x120")]
	[Token(Token = "0x6000547")]
	public virtual void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0x1CFF2E8", Offset = "0x1CFF2E8", Length = "0xD4")]
	[Token(Token = "0x6000540")]
	public void set_effectColor(Color value) { }

	[Address(RVA = "0x1CFF3C4", Offset = "0x1CFF3C4", Length = "0x100")]
	[Token(Token = "0x6000542")]
	public void set_effectDistance(Vector2 value) { }

	[Address(RVA = "0x1CFF4CC", Offset = "0x1CFF4CC", Length = "0xB8")]
	[Token(Token = "0x6000544")]
	public void set_useGraphicAlpha(bool value) { }

}

