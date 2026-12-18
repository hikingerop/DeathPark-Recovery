namespace UnityEngine.UI;

[AddComponentMenu("Layout/Horizontal Layout Group", 150)]
[Token(Token = "0x2000046")]
public class HorizontalLayoutGroup : HorizontalOrVerticalLayoutGroup
{

	[Address(RVA = "0x1CE6238", Offset = "0x1CE6238", Length = "0xC")]
	[Token(Token = "0x6000298")]
	protected HorizontalLayoutGroup() { }

	[Address(RVA = "0x1CE6250", Offset = "0x1CE6250", Length = "0x20")]
	[Token(Token = "0x6000299")]
	public virtual void CalculateLayoutInputHorizontal() { }

	[Address(RVA = "0x1CE6518", Offset = "0x1CE6518", Length = "0xC")]
	[Token(Token = "0x600029A")]
	public virtual void CalculateLayoutInputVertical() { }

	[Address(RVA = "0x1CE6524", Offset = "0x1CE6524", Length = "0xC")]
	[Token(Token = "0x600029B")]
	public virtual void SetLayoutHorizontal() { }

	[Address(RVA = "0x1CE6B84", Offset = "0x1CE6B84", Length = "0xC")]
	[Token(Token = "0x600029C")]
	public virtual void SetLayoutVertical() { }

}

