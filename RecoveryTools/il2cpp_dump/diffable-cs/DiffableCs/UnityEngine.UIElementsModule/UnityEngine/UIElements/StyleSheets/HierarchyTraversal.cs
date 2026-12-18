namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005BB")]
internal abstract class HierarchyTraversal
{

	[Address(RVA = "0x1BF3BFC", Offset = "0x1BF3BFC", Length = "0x8")]
	[Token(Token = "0x60027CF")]
	protected HierarchyTraversal() { }

	[Address(RVA = "0x1BF3B30", Offset = "0x1BF3B30", Length = "0xCC")]
	[Token(Token = "0x60027CE")]
	protected void Recurse(VisualElement element, int depth) { }

	[Address(RVA = "0x1BF3B20", Offset = "0x1BF3B20", Length = "0x10")]
	[Token(Token = "0x60027CC")]
	public override void Traverse(VisualElement element) { }

	[Token(Token = "0x60027CD")]
	public abstract void TraverseRecursive(VisualElement element, int depth) { }

}

