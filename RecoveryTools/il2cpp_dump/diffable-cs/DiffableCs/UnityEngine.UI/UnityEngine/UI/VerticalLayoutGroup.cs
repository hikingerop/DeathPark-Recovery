namespace UnityEngine.UI;

[AddComponentMenu("Layout/Vertical Layout Group", 151)]
[Token(Token = "0x2000054")]
public class VerticalLayoutGroup : HorizontalOrVerticalLayoutGroup
{

	[Address(RVA = "0x1CEA954", Offset = "0x1CEA954", Length = "0xC")]
	[Token(Token = "0x6000334")]
	protected VerticalLayoutGroup() { }

	[Address(RVA = "0x1CEA960", Offset = "0x1CEA960", Length = "0x20")]
	[Token(Token = "0x6000335")]
	public virtual void CalculateLayoutInputHorizontal() { }

	[Address(RVA = "0x1CEA980", Offset = "0x1CEA980", Length = "0xC")]
	[Token(Token = "0x6000336")]
	public virtual void CalculateLayoutInputVertical() { }

	[Address(RVA = "0x1CEA98C", Offset = "0x1CEA98C", Length = "0xC")]
	[Token(Token = "0x6000337")]
	public virtual void SetLayoutHorizontal() { }

	[Address(RVA = "0x1CEA998", Offset = "0x1CEA998", Length = "0xC")]
	[Token(Token = "0x6000338")]
	public virtual void SetLayoutVertical() { }

}

