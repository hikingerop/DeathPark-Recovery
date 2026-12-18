namespace System.Security.Cryptography;

[ComVisible(True)]
[Token(Token = "0x20002C4")]
public abstract class AsymmetricAlgorithm : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C10")]
	protected int KeySizeValue; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C11")]
	protected KeySizes[] LegalKeySizesValue; //Field offset: 0x18

	[Token(Token = "0x17000268")]
	public override int KeySize
	{
		[Address(RVA = "0x116DDE8", Offset = "0x116DDE8", Length = "0x8")]
		[Token(Token = "0x60017AA")]
		 get { } //Length: 8
		[Address(RVA = "0x116DDF0", Offset = "0x116DDF0", Length = "0xE8")]
		[Token(Token = "0x60017AB")]
		 set { } //Length: 232
	}

	[Address(RVA = "0x116DD6C", Offset = "0x116DD6C", Length = "0x8")]
	[Token(Token = "0x60017A6")]
	protected AsymmetricAlgorithm() { }

	[Address(RVA = "0x116DD78", Offset = "0x116DD78", Length = "0x6C")]
	[Token(Token = "0x60017A8")]
	public void Clear() { }

	[Address(RVA = "0x116DD74", Offset = "0x116DD74", Length = "0x4")]
	[Token(Token = "0x60017A7")]
	public override void Dispose() { }

	[Address(RVA = "0x116DDE4", Offset = "0x116DDE4", Length = "0x4")]
	[Token(Token = "0x60017A9")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x116DF00", Offset = "0x116DF00", Length = "0x38")]
	[Token(Token = "0x60017AC")]
	public override void FromXmlString(string xmlString) { }

	[Address(RVA = "0x116DDE8", Offset = "0x116DDE8", Length = "0x8")]
	[Token(Token = "0x60017AA")]
	public override int get_KeySize() { }

	[Address(RVA = "0x116DDF0", Offset = "0x116DDF0", Length = "0xE8")]
	[Token(Token = "0x60017AB")]
	public override void set_KeySize(int value) { }

	[Address(RVA = "0x116DF38", Offset = "0x116DF38", Length = "0x38")]
	[Token(Token = "0x60017AD")]
	public override string ToXmlString(bool includePrivateParameters) { }

}

