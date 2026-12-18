namespace UnityEngine.UIElements.StyleSheets;

[Token(Token = "0x20005C9")]
internal struct MatchResultInfo
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001565")]
	public readonly bool success; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4001566")]
	public readonly PseudoStates triggerPseudoMask; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4001567")]
	public readonly PseudoStates dependencyPseudoMask; //Field offset: 0x8

	[Address(RVA = "0x1C052FC", Offset = "0x1C052FC", Length = "0xC")]
	[Token(Token = "0x6002886")]
	public MatchResultInfo(bool success, PseudoStates triggerPseudoMask, PseudoStates dependencyPseudoMask) { }

}

