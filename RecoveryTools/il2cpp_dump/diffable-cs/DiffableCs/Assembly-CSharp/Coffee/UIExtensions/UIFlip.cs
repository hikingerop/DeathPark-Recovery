namespace Coffee.UIExtensions;

[AddComponentMenu("UI/MeshEffectForTextMeshPro/UIFlip", 102)]
[DisallowMultipleComponent]
[Token(Token = "0x2000273")]
public class UIFlip : BaseMeshEffect
{
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x40009ED")]
	[Tooltip("Flip horizontally.")]
	private bool m_Horizontal; //Field offset: 0x48
	[FieldOffset(Offset = "0x49")]
	[SerializeField]
	[Token(Token = "0x40009EE")]
	[Tooltip("Flip vertically.")]
	private bool m_Veritical; //Field offset: 0x49

	[Token(Token = "0x1700026D")]
	public bool horizontal
	{
		[Address(RVA = "0xE8BA78", Offset = "0xE8BA78", Length = "0x8")]
		[Token(Token = "0x6000D0B")]
		 get { } //Length: 8
		[Address(RVA = "0xE8BA80", Offset = "0xE8BA80", Length = "0x1C")]
		[Token(Token = "0x6000D0C")]
		 set { } //Length: 28
	}

	[Token(Token = "0x1700026E")]
	public bool vertical
	{
		[Address(RVA = "0xE8BA9C", Offset = "0xE8BA9C", Length = "0x8")]
		[Token(Token = "0x6000D0D")]
		 get { } //Length: 8
		[Address(RVA = "0xE8BAA4", Offset = "0xE8BAA4", Length = "0x1C")]
		[Token(Token = "0x6000D0E")]
		 set { } //Length: 28
	}

	[Address(RVA = "0xE8BBE0", Offset = "0xE8BBE0", Length = "0x54")]
	[Token(Token = "0x6000D10")]
	public UIFlip() { }

	[Address(RVA = "0xE8BA78", Offset = "0xE8BA78", Length = "0x8")]
	[Token(Token = "0x6000D0B")]
	public bool get_horizontal() { }

	[Address(RVA = "0xE8BA9C", Offset = "0xE8BA9C", Length = "0x8")]
	[Token(Token = "0x6000D0D")]
	public bool get_vertical() { }

	[Address(RVA = "0xE8BAC0", Offset = "0xE8BAC0", Length = "0x120")]
	[Token(Token = "0x6000D0F")]
	public virtual void ModifyMesh(VertexHelper vh) { }

	[Address(RVA = "0xE8BA80", Offset = "0xE8BA80", Length = "0x1C")]
	[Token(Token = "0x6000D0C")]
	public void set_horizontal(bool value) { }

	[Address(RVA = "0xE8BAA4", Offset = "0xE8BAA4", Length = "0x1C")]
	[Token(Token = "0x6000D0E")]
	public void set_vertical(bool value) { }

}

