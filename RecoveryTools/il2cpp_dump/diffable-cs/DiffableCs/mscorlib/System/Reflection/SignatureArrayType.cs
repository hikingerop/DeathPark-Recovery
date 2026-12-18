namespace System.Reflection;

[Token(Token = "0x20004CC")]
internal sealed class SignatureArrayType : SignatureHasElementType
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4001301")]
	private readonly int _rank; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4001302")]
	private readonly bool _isMultiDim; //Field offset: 0x24

	[Token(Token = "0x17000452")]
	public virtual bool IsSZArray
	{
		[Address(RVA = "0x11E737C", Offset = "0x11E737C", Length = "0x10")]
		[Token(Token = "0x6002208")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000453")]
	public virtual bool IsVariableBoundArray
	{
		[Address(RVA = "0x11E738C", Offset = "0x11E738C", Length = "0x8")]
		[Token(Token = "0x6002209")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000454")]
	protected virtual string Suffix
	{
		[Address(RVA = "0x11E739C", Offset = "0x11E739C", Length = "0xC8")]
		[Token(Token = "0x600220B")]
		 get { } //Length: 200
	}

	[Address(RVA = "0x11E7304", Offset = "0x11E7304", Length = "0x3C")]
	[Token(Token = "0x6002204")]
	internal SignatureArrayType(SignatureType elementType, int rank, bool isMultiDim) { }

	[Address(RVA = "0x11E737C", Offset = "0x11E737C", Length = "0x10")]
	[Token(Token = "0x6002208")]
	public virtual bool get_IsSZArray() { }

	[Address(RVA = "0x11E738C", Offset = "0x11E738C", Length = "0x8")]
	[Token(Token = "0x6002209")]
	public virtual bool get_IsVariableBoundArray() { }

	[Address(RVA = "0x11E739C", Offset = "0x11E739C", Length = "0xC8")]
	[Token(Token = "0x600220B")]
	protected virtual string get_Suffix() { }

	[Address(RVA = "0x11E7394", Offset = "0x11E7394", Length = "0x8")]
	[Token(Token = "0x600220A")]
	public virtual int GetArrayRank() { }

	[Address(RVA = "0x11E7364", Offset = "0x11E7364", Length = "0x8")]
	[Token(Token = "0x6002205")]
	protected virtual bool IsArrayImpl() { }

	[Address(RVA = "0x11E736C", Offset = "0x11E736C", Length = "0x8")]
	[Token(Token = "0x6002206")]
	protected virtual bool IsByRefImpl() { }

	[Address(RVA = "0x11E7374", Offset = "0x11E7374", Length = "0x8")]
	[Token(Token = "0x6002207")]
	protected virtual bool IsPointerImpl() { }

}

