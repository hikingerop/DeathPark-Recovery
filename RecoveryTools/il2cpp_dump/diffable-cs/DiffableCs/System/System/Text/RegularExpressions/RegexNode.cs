namespace System.Text.RegularExpressions;

[Token(Token = "0x20000B3")]
internal sealed class RegexNode
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000321")]
	public int NType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000322")]
	public List<RegexNode> Children; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000323")]
	public string Str; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000324")]
	public char Ch; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000325")]
	public int M; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000326")]
	public int N; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000327")]
	public readonly RegexOptions Options; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000328")]
	public RegexNode Next; //Field offset: 0x38

	[Address(RVA = "0x16F5330", Offset = "0x16F5330", Length = "0x30")]
	[Token(Token = "0x60003E4")]
	public RegexNode(int type, RegexOptions options) { }

	[Address(RVA = "0x16F5360", Offset = "0x16F5360", Length = "0x40")]
	[Token(Token = "0x60003E5")]
	public RegexNode(int type, RegexOptions options, char ch) { }

	[Address(RVA = "0x16F53A0", Offset = "0x16F53A0", Length = "0x40")]
	[Token(Token = "0x60003E6")]
	public RegexNode(int type, RegexOptions options, string str) { }

	[Address(RVA = "0x16F53E0", Offset = "0x16F53E0", Length = "0x40")]
	[Token(Token = "0x60003E7")]
	public RegexNode(int type, RegexOptions options, int m) { }

	[Address(RVA = "0x16F5420", Offset = "0x16F5420", Length = "0x44")]
	[Token(Token = "0x60003E8")]
	public RegexNode(int type, RegexOptions options, int m, int n) { }

	[Address(RVA = "0x16F6174", Offset = "0x16F6174", Length = "0xC4")]
	[Token(Token = "0x60003F4")]
	public void AddChild(RegexNode newChild) { }

	[Address(RVA = "0x16F21EC", Offset = "0x16F21EC", Length = "0x6C")]
	[Token(Token = "0x60003F5")]
	public RegexNode Child(int i) { }

	[Address(RVA = "0x16F21A0", Offset = "0x16F21A0", Length = "0x4C")]
	[Token(Token = "0x60003F6")]
	public int ChildCount() { }

	[Address(RVA = "0x16F6060", Offset = "0x16F6060", Length = "0x114")]
	[Token(Token = "0x60003F3")]
	public RegexNode MakeQuantifier(bool lazy, int min, int max) { }

	[Address(RVA = "0x16F54EC", Offset = "0x16F54EC", Length = "0x18")]
	[Token(Token = "0x60003EB")]
	private void MakeRep(int type, int min, int max) { }

	[Address(RVA = "0x16F5504", Offset = "0x16F5504", Length = "0x60")]
	[Token(Token = "0x60003EC")]
	private RegexNode Reduce() { }

	[Address(RVA = "0x16F5564", Offset = "0x16F5564", Length = "0x3D4")]
	[Token(Token = "0x60003F1")]
	private RegexNode ReduceAlternation() { }

	[Address(RVA = "0x16F5938", Offset = "0x16F5938", Length = "0x39C")]
	[Token(Token = "0x60003F2")]
	private RegexNode ReduceConcatenation() { }

	[Address(RVA = "0x16F5E5C", Offset = "0x16F5E5C", Length = "0x2C")]
	[Token(Token = "0x60003EE")]
	private RegexNode ReduceGroup() { }

	[Address(RVA = "0x16F5CD4", Offset = "0x16F5CD4", Length = "0x188")]
	[Token(Token = "0x60003EF")]
	private RegexNode ReduceRep() { }

	[Address(RVA = "0x16F5E88", Offset = "0x16F5E88", Length = "0x124")]
	[Token(Token = "0x60003F0")]
	private RegexNode ReduceSet() { }

	[Address(RVA = "0x16F5470", Offset = "0x16F5470", Length = "0x7C")]
	[Token(Token = "0x60003EA")]
	public RegexNode ReverseLeft() { }

	[Address(RVA = "0x16F5FAC", Offset = "0x16F5FAC", Length = "0xB4")]
	[Token(Token = "0x60003ED")]
	private RegexNode StripEnation(int emptyType) { }

	[Address(RVA = "0x16F6238", Offset = "0x16F6238", Length = "0x8")]
	[Token(Token = "0x60003F7")]
	public int Type() { }

	[Address(RVA = "0x16F5464", Offset = "0x16F5464", Length = "0xC")]
	[Token(Token = "0x60003E9")]
	public bool UseOptionR() { }

}

