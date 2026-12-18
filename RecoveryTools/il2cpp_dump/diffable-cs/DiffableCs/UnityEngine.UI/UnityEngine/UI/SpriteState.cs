namespace UnityEngine.UI;

[Token(Token = "0x2000071")]
public struct SpriteState : IEquatable<SpriteState>
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000239")]
	private Sprite m_HighlightedSprite; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[SerializeField]
	[Token(Token = "0x400023A")]
	private Sprite m_PressedSprite; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[FormerlySerializedAs("m_HighlightedSprite")]
	[SerializeField]
	[Token(Token = "0x400023B")]
	private Sprite m_SelectedSprite; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x400023C")]
	private Sprite m_DisabledSprite; //Field offset: 0x18

	[Token(Token = "0x17000135")]
	public Sprite disabledSprite
	{
		[Address(RVA = "0x1CF8958", Offset = "0x1CF8958", Length = "0x8")]
		[Token(Token = "0x600049C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF8960", Offset = "0x1CF8960", Length = "0x8")]
		[Token(Token = "0x600049D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000132")]
	public Sprite highlightedSprite
	{
		[Address(RVA = "0x1CF8928", Offset = "0x1CF8928", Length = "0x8")]
		[Token(Token = "0x6000496")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF8930", Offset = "0x1CF8930", Length = "0x8")]
		[Token(Token = "0x6000497")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000133")]
	public Sprite pressedSprite
	{
		[Address(RVA = "0x1CF8938", Offset = "0x1CF8938", Length = "0x8")]
		[Token(Token = "0x6000498")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF8940", Offset = "0x1CF8940", Length = "0x8")]
		[Token(Token = "0x6000499")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000134")]
	public Sprite selectedSprite
	{
		[Address(RVA = "0x1CF8948", Offset = "0x1CF8948", Length = "0x8")]
		[Token(Token = "0x600049A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CF8950", Offset = "0x1CF8950", Length = "0x8")]
		[Token(Token = "0x600049B")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1CF8968", Offset = "0x1CF8968", Length = "0x108")]
	[Token(Token = "0x600049E")]
	public override bool Equals(SpriteState other) { }

	[Address(RVA = "0x1CF8958", Offset = "0x1CF8958", Length = "0x8")]
	[Token(Token = "0x600049C")]
	public Sprite get_disabledSprite() { }

	[Address(RVA = "0x1CF8928", Offset = "0x1CF8928", Length = "0x8")]
	[Token(Token = "0x6000496")]
	public Sprite get_highlightedSprite() { }

	[Address(RVA = "0x1CF8938", Offset = "0x1CF8938", Length = "0x8")]
	[Token(Token = "0x6000498")]
	public Sprite get_pressedSprite() { }

	[Address(RVA = "0x1CF8948", Offset = "0x1CF8948", Length = "0x8")]
	[Token(Token = "0x600049A")]
	public Sprite get_selectedSprite() { }

	[Address(RVA = "0x1CF8960", Offset = "0x1CF8960", Length = "0x8")]
	[Token(Token = "0x600049D")]
	public void set_disabledSprite(Sprite value) { }

	[Address(RVA = "0x1CF8930", Offset = "0x1CF8930", Length = "0x8")]
	[Token(Token = "0x6000497")]
	public void set_highlightedSprite(Sprite value) { }

	[Address(RVA = "0x1CF8940", Offset = "0x1CF8940", Length = "0x8")]
	[Token(Token = "0x6000499")]
	public void set_pressedSprite(Sprite value) { }

	[Address(RVA = "0x1CF8950", Offset = "0x1CF8950", Length = "0x8")]
	[Token(Token = "0x600049B")]
	public void set_selectedSprite(Sprite value) { }

}

