namespace System.Xml.Schema;

[Token(Token = "0x200014E")]
internal class Asttree
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400070B")]
	private ArrayList _fAxisArray; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400070C")]
	private string _xpathexpr; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400070D")]
	private bool _isField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400070E")]
	private XmlNamespaceManager _nsmgr; //Field offset: 0x28

	[Token(Token = "0x170003BB")]
	internal ArrayList SubtreeArray
	{
		[Address(RVA = "0x168C3DC", Offset = "0x168C3DC", Length = "0x8")]
		[Token(Token = "0x6000E63")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x168C3E4", Offset = "0x168C3E4", Length = "0x50")]
	[Token(Token = "0x6000E64")]
	public Asttree(string xPath, bool isField, XmlNamespaceManager nsmgr) { }

	[Address(RVA = "0x168C434", Offset = "0x168C434", Length = "0x864")]
	[Token(Token = "0x6000E69")]
	public void CompileXPath(string xPath, bool isField, XmlNamespaceManager nsmgr) { }

	[Address(RVA = "0x168C3DC", Offset = "0x168C3DC", Length = "0x8")]
	[Token(Token = "0x6000E63")]
	internal ArrayList get_SubtreeArray() { }

	[Address(RVA = "0x168B5DC", Offset = "0x168B5DC", Length = "0x30")]
	[Token(Token = "0x6000E66")]
	internal static bool IsAttribute(Axis ast) { }

	[Address(RVA = "0x168CCC8", Offset = "0x168CCC8", Length = "0x3C")]
	[Token(Token = "0x6000E67")]
	private static bool IsDescendantOrSelf(Axis ast) { }

	[Address(RVA = "0x168CC98", Offset = "0x168CC98", Length = "0x30")]
	[Token(Token = "0x6000E65")]
	private static bool IsNameTest(Axis ast) { }

	[Address(RVA = "0x168C3A0", Offset = "0x168C3A0", Length = "0x3C")]
	[Token(Token = "0x6000E68")]
	internal static bool IsSelf(Axis ast) { }

	[Address(RVA = "0x168CD04", Offset = "0x168CD04", Length = "0xF0")]
	[Token(Token = "0x6000E6A")]
	private void SetURN(Axis axis, XmlNamespaceManager nsmgr) { }

}

