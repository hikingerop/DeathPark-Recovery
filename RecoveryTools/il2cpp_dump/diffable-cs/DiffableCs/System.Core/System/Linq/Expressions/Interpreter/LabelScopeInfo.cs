namespace System.Linq.Expressions.Interpreter;

[Token(Token = "0x2000167")]
internal sealed class LabelScopeInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40002F8")]
	private HybridReferenceDictionary<LabelTarget, LabelInfo> _labels; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40002F9")]
	internal readonly LabelScopeKind Kind; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002FA")]
	internal readonly LabelScopeInfo Parent; //Field offset: 0x20

	[Token(Token = "0x170001BF")]
	internal bool CanJumpInto
	{
		[Address(RVA = "0x13F1288", Offset = "0x13F1288", Length = "0x10")]
		[Token(Token = "0x60007EB")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x13F139C", Offset = "0x13F139C", Length = "0x30")]
	[Token(Token = "0x60007EA")]
	internal LabelScopeInfo(LabelScopeInfo parent, LabelScopeKind kind) { }

	[Address(RVA = "0x13F0E68", Offset = "0x13F0E68", Length = "0xB0")]
	[Token(Token = "0x60007EE")]
	internal void AddLabelInfo(LabelTarget target, LabelInfo info) { }

	[Address(RVA = "0x13F0CE0", Offset = "0x13F0CE0", Length = "0x60")]
	[Token(Token = "0x60007EC")]
	internal bool ContainsTarget(LabelTarget target) { }

	[Address(RVA = "0x13F1288", Offset = "0x13F1288", Length = "0x10")]
	[Token(Token = "0x60007EB")]
	internal bool get_CanJumpInto() { }

	[Address(RVA = "0x13F13CC", Offset = "0x13F13CC", Length = "0x78")]
	[Token(Token = "0x60007ED")]
	internal bool TryGetLabelInfo(LabelTarget target, out LabelInfo info) { }

}

