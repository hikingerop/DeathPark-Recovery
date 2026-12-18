namespace System.Text.RegularExpressions;

[Token(Token = "0x20000B1")]
internal sealed class RegexInterpreter : RegexRunner
{
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000318")]
	private readonly RegexCode _code; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000319")]
	private readonly CultureInfo _culture; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400031A")]
	private int _operator; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Token(Token = "0x400031B")]
	private int _codepos; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400031C")]
	private bool _rightToLeft; //Field offset: 0x98
	[FieldOffset(Offset = "0x99")]
	[Token(Token = "0x400031D")]
	private bool _caseInsensitive; //Field offset: 0x99

	[Address(RVA = "0x16F2E50", Offset = "0x16F2E50", Length = "0x2C")]
	[Token(Token = "0x60003B5")]
	public RegexInterpreter(RegexCode code, CultureInfo culture) { }

	[Address(RVA = "0x16F2E98", Offset = "0x16F2E98", Length = "0x64")]
	[Token(Token = "0x60003B7")]
	private void Advance(int i) { }

	[Address(RVA = "0x16F3274", Offset = "0x16F3274", Length = "0xEC")]
	[Token(Token = "0x60003C4")]
	private void Backtrack() { }

	[Address(RVA = "0x16F3964", Offset = "0x16F3964", Length = "0x28")]
	[Token(Token = "0x60003D9")]
	private void Backwardnext() { }

	[Address(RVA = "0x16F3588", Offset = "0x16F3588", Length = "0x14")]
	[Token(Token = "0x60003D4")]
	private int Bump() { }

	[Address(RVA = "0x16F398C", Offset = "0x16F398C", Length = "0x18")]
	[Token(Token = "0x60003DA")]
	private char CharAt(int j) { }

	[Address(RVA = "0x16F39A4", Offset = "0x16F39A4", Length = "0x4B8")]
	[Token(Token = "0x60003DB")]
	protected virtual bool FindFirstChar() { }

	[Address(RVA = "0x16F35C8", Offset = "0x16F35C8", Length = "0x90")]
	[Token(Token = "0x60003D6")]
	private char Forwardcharnext() { }

	[Address(RVA = "0x16F359C", Offset = "0x16F359C", Length = "0x2C")]
	[Token(Token = "0x60003D5")]
	private int Forwardchars() { }

	[Address(RVA = "0x16F3E5C", Offset = "0x16F3E5C", Length = "0x1150")]
	[Token(Token = "0x60003DC")]
	protected virtual void Go() { }

	[Address(RVA = "0x16F2F1C", Offset = "0x16F2F1C", Length = "0x7C")]
	[Token(Token = "0x60003B8")]
	private void Goto(int newpos) { }

	[Address(RVA = "0x16F2E7C", Offset = "0x16F2E7C", Length = "0x1C")]
	[Token(Token = "0x60003B6")]
	protected virtual void InitTrackCount() { }

	[Address(RVA = "0x16F3568", Offset = "0x16F3568", Length = "0x10")]
	[Token(Token = "0x60003D2")]
	private int Leftchars() { }

	[Address(RVA = "0x16F3524", Offset = "0x16F3524", Length = "0x44")]
	[Token(Token = "0x60003D1")]
	private int Operand(int i) { }

	[Address(RVA = "0x16F351C", Offset = "0x16F351C", Length = "0x8")]
	[Token(Token = "0x60003D0")]
	private int Operator() { }

	[Address(RVA = "0x16F37C8", Offset = "0x16F37C8", Length = "0x19C")]
	[Token(Token = "0x60003D8")]
	private bool Refmatch(int index, int len) { }

	[Address(RVA = "0x16F3578", Offset = "0x16F3578", Length = "0x10")]
	[Token(Token = "0x60003D3")]
	private int Rightchars() { }

	[Address(RVA = "0x16F2EFC", Offset = "0x16F2EFC", Length = "0x20")]
	[Token(Token = "0x60003C5")]
	private void SetOperator(int op) { }

	[Address(RVA = "0x16F34E0", Offset = "0x16F34E0", Length = "0x3C")]
	[Token(Token = "0x60003CF")]
	private int StackPeek(int i) { }

	[Address(RVA = "0x16F34A8", Offset = "0x16F34A8", Length = "0x38")]
	[Token(Token = "0x60003CE")]
	private int StackPeek() { }

	[Address(RVA = "0x16F3488", Offset = "0x16F3488", Length = "0x10")]
	[Token(Token = "0x60003CC")]
	private void StackPop() { }

	[Address(RVA = "0x16F3498", Offset = "0x16F3498", Length = "0x10")]
	[Token(Token = "0x60003CD")]
	private void StackPop(int framesize) { }

	[Address(RVA = "0x16F33F4", Offset = "0x16F33F4", Length = "0x3C")]
	[Token(Token = "0x60003CA")]
	private void StackPush(int I1) { }

	[Address(RVA = "0x16F3430", Offset = "0x16F3430", Length = "0x58")]
	[Token(Token = "0x60003CB")]
	private void StackPush(int I1, int I2) { }

	[Address(RVA = "0x16F3658", Offset = "0x16F3658", Length = "0x170")]
	[Token(Token = "0x60003D7")]
	private bool Stringmatch(string str) { }

	[Address(RVA = "0x16F2FC8", Offset = "0x16F2FC8", Length = "0x8")]
	[Token(Token = "0x60003BC")]
	private int Textpos() { }

	[Address(RVA = "0x16F2FC0", Offset = "0x16F2FC0", Length = "0x8")]
	[Token(Token = "0x60003BB")]
	private int Textstart() { }

	[Address(RVA = "0x16F2F98", Offset = "0x16F2F98", Length = "0x8")]
	[Token(Token = "0x60003B9")]
	private void Textto(int newpos) { }

	[Address(RVA = "0x16F3380", Offset = "0x16F3380", Length = "0x38")]
	[Token(Token = "0x60003C8")]
	private int TrackPeek() { }

	[Address(RVA = "0x16F33B8", Offset = "0x16F33B8", Length = "0x3C")]
	[Token(Token = "0x60003C9")]
	private int TrackPeek(int i) { }

	[Address(RVA = "0x16F3370", Offset = "0x16F3370", Length = "0x10")]
	[Token(Token = "0x60003C7")]
	private void TrackPop(int framesize) { }

	[Address(RVA = "0x16F3360", Offset = "0x16F3360", Length = "0x10")]
	[Token(Token = "0x60003C6")]
	private void TrackPop() { }

	[Address(RVA = "0x16F2FD0", Offset = "0x16F2FD0", Length = "0x20")]
	[Token(Token = "0x60003BD")]
	private int Trackpos() { }

	[Address(RVA = "0x16F3104", Offset = "0x16F3104", Length = "0x94")]
	[Token(Token = "0x60003C1")]
	private void TrackPush(int I1, int I2, int I3) { }

	[Address(RVA = "0x16F308C", Offset = "0x16F308C", Length = "0x78")]
	[Token(Token = "0x60003C0")]
	private void TrackPush(int I1, int I2) { }

	[Address(RVA = "0x16F2FF0", Offset = "0x16F2FF0", Length = "0x40")]
	[Token(Token = "0x60003BE")]
	private void TrackPush() { }

	[Address(RVA = "0x16F3030", Offset = "0x16F3030", Length = "0x5C")]
	[Token(Token = "0x60003BF")]
	private void TrackPush(int I1) { }

	[Address(RVA = "0x16F31F8", Offset = "0x16F31F8", Length = "0x7C")]
	[Token(Token = "0x60003C3")]
	private void TrackPush2(int I1, int I2) { }

	[Address(RVA = "0x16F3198", Offset = "0x16F3198", Length = "0x60")]
	[Token(Token = "0x60003C2")]
	private void TrackPush2(int I1) { }

	[Address(RVA = "0x16F2FA0", Offset = "0x16F2FA0", Length = "0x20")]
	[Token(Token = "0x60003BA")]
	private void Trackto(int newpos) { }

}

