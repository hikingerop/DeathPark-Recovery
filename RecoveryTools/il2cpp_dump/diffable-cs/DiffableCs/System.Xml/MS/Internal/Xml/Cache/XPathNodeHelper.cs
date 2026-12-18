namespace MS.Internal.Xml.Cache;

[Token(Token = "0x2000286")]
internal abstract class XPathNodeHelper
{

	[Address(RVA = "0x1604B3C", Offset = "0x1604B3C", Length = "0xCC")]
	[Token(Token = "0x60019F5")]
	public static int GetInScopeNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp) { }

	[Address(RVA = "0x1604ACC", Offset = "0x1604ACC", Length = "0x70")]
	[Token(Token = "0x60019F4")]
	public static int GetLocalNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp) { }

	[Address(RVA = "0x16051F0", Offset = "0x16051F0", Length = "0x38")]
	[Token(Token = "0x60019F7")]
	public static int GetLocation(XPathNode[] pageNode, int idxNode) { }

	[Address(RVA = "0x16045F0", Offset = "0x16045F0", Length = "0x7C")]
	[Token(Token = "0x60019F9")]
	public static bool GetNonDescendant(ref XPathNode[] pageNode, ref int idxNode) { }

	[Address(RVA = "0x1604E18", Offset = "0x1604E18", Length = "0x5C")]
	[Token(Token = "0x60019F6")]
	public static bool GetParent(ref XPathNode[] pageNode, ref int idxNode) { }

	[Address(RVA = "0x160466C", Offset = "0x160466C", Length = "0x164")]
	[Token(Token = "0x60019F8")]
	public static bool GetTextFollowing(ref XPathNode[] pageCurrent, ref int idxCurrent, XPathNode[] pageEnd, int idxEnd) { }

}

