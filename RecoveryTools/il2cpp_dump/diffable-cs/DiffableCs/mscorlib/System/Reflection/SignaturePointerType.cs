namespace System.Reflection;

[Token(Token = "0x20004D0")]
internal sealed class SignaturePointerType : SignatureHasElementType
{

	[Token(Token = "0x17000471")]
	public virtual bool IsSZArray
	{
		[Address(RVA = "0x11E7D68", Offset = "0x11E7D68", Length = "0x8")]
		[Token(Token = "0x6002243")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000472")]
	public virtual bool IsVariableBoundArray
	{
		[Address(RVA = "0x11E7D70", Offset = "0x11E7D70", Length = "0x8")]
		[Token(Token = "0x6002244")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000473")]
	protected virtual string Suffix
	{
		[Address(RVA = "0x11E7DC4", Offset = "0x11E7DC4", Length = "0x40")]
		[Token(Token = "0x6002246")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x11E7D2C", Offset = "0x11E7D2C", Length = "0x24")]
	[Token(Token = "0x600223F")]
	internal SignaturePointerType(SignatureType elementType) { }

	[Address(RVA = "0x11E7D68", Offset = "0x11E7D68", Length = "0x8")]
	[Token(Token = "0x6002243")]
	public virtual bool get_IsSZArray() { }

	[Address(RVA = "0x11E7D70", Offset = "0x11E7D70", Length = "0x8")]
	[Token(Token = "0x6002244")]
	public virtual bool get_IsVariableBoundArray() { }

	[Address(RVA = "0x11E7DC4", Offset = "0x11E7DC4", Length = "0x40")]
	[Token(Token = "0x6002246")]
	protected virtual string get_Suffix() { }

	[Address(RVA = "0x11E7D78", Offset = "0x11E7D78", Length = "0x4C")]
	[Token(Token = "0x6002245")]
	public virtual int GetArrayRank() { }

	[Address(RVA = "0x11E7D50", Offset = "0x11E7D50", Length = "0x8")]
	[Token(Token = "0x6002240")]
	protected virtual bool IsArrayImpl() { }

	[Address(RVA = "0x11E7D58", Offset = "0x11E7D58", Length = "0x8")]
	[Token(Token = "0x6002241")]
	protected virtual bool IsByRefImpl() { }

	[Address(RVA = "0x11E7D60", Offset = "0x11E7D60", Length = "0x8")]
	[Token(Token = "0x6002242")]
	protected virtual bool IsPointerImpl() { }

}

