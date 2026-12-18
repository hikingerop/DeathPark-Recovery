namespace System.Xml.Schema;

[Token(Token = "0x2000159")]
internal class KSStruct
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000740")]
	public int depth; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000741")]
	public KeySequence ks; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000742")]
	public LocatedActiveAxis[] fields; //Field offset: 0x20

	[Address(RVA = "0x16908E4", Offset = "0x16908E4", Length = "0x70")]
	[Token(Token = "0x6000EC9")]
	public KSStruct(KeySequence ks, int dim) { }

}

