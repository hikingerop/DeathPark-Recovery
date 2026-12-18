namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[Token(Token = "0x20004F6")]
public struct VisualElementStyleSheetSet : IEquatable<VisualElementStyleSheetSet>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001043")]
	private readonly VisualElement m_Element; //Field offset: 0x0

	[Token(Token = "0x17000964")]
	public int count
	{
		[Address(RVA = "0x1BBD3A8", Offset = "0x1BBD3A8", Length = "0x58")]
		[Token(Token = "0x60023C7")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1BBD374", Offset = "0x1BBD374", Length = "0x8")]
	[Token(Token = "0x60023C3")]
	internal VisualElementStyleSheetSet(VisualElement element) { }

	[Address(RVA = "0x1BBD37C", Offset = "0x1BBD37C", Length = "0x2C")]
	[Token(Token = "0x60023C4")]
	public void Add(StyleSheet styleSheet) { }

	[Address(RVA = "0x1BBD6B8", Offset = "0x1BBD6B8", Length = "0xC")]
	[Token(Token = "0x60023C8")]
	public override bool Equals(VisualElementStyleSheetSet other) { }

	[Address(RVA = "0x1BBD6C4", Offset = "0x1BBD6C4", Length = "0x80")]
	[Token(Token = "0x60023C9")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1BBD3A8", Offset = "0x1BBD3A8", Length = "0x58")]
	[Token(Token = "0x60023C7")]
	public int get_count() { }

	[Address(RVA = "0x1BBD744", Offset = "0x1BBD744", Length = "0x18")]
	[Token(Token = "0x60023CA")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1BBD400", Offset = "0x1BBD400", Length = "0x188")]
	[Token(Token = "0x60023C5")]
	public void Insert(int index, StyleSheet styleSheet) { }

	[Address(RVA = "0x1BBD588", Offset = "0x1BBD588", Length = "0x130")]
	[Token(Token = "0x60023C6")]
	public bool Remove(StyleSheet styleSheet) { }

}

