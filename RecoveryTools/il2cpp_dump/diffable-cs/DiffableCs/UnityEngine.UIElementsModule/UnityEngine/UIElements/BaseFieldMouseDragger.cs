namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x200024D")]
public abstract class BaseFieldMouseDragger
{

	[Address(RVA = "0x1C9409C", Offset = "0x1C9409C", Length = "0x8")]
	[Token(Token = "0x6000FF1")]
	protected BaseFieldMouseDragger() { }

	[Token(Token = "0x6000FF0")]
	public abstract void SetDragZone(VisualElement dragElement, Rect hotZone) { }

	[Address(RVA = "0x1C94080", Offset = "0x1C94080", Length = "0x1C")]
	[Token(Token = "0x6000FEF")]
	public void SetDragZone(VisualElement dragElement) { }

}

