namespace UnityEngine.UIElements;

[Token(Token = "0x2000261")]
internal class UIDocumentList
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000960")]
	internal List<UIDocument> m_AttachedUIDocuments; //Field offset: 0x10

	[Address(RVA = "0x1C99BAC", Offset = "0x1C99BAC", Length = "0x7C")]
	[Token(Token = "0x60010B1")]
	public UIDocumentList() { }

	[Address(RVA = "0x1C99CA0", Offset = "0x1C99CA0", Length = "0x35C")]
	[Token(Token = "0x60010B0")]
	internal void AddToListAndToVisualTree(UIDocument uiDocument, VisualElement visualTree, int firstInsertIndex = 0) { }

	[Address(RVA = "0x1C99C28", Offset = "0x1C99C28", Length = "0x78")]
	[Token(Token = "0x60010AF")]
	internal void RemoveFromListAndFromVisualTree(UIDocument uiDocument) { }

}

