namespace System.Reflection;

[Token(Token = "0x20004CD")]
internal sealed class SignatureByRefType : SignatureHasElementType
{

	[Token(Token = "0x17000455")]
	public virtual bool IsSZArray
	{
		[Address(RVA = "0x11E74A0", Offset = "0x11E74A0", Length = "0x8")]
		[Token(Token = "0x6002210")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000456")]
	public virtual bool IsVariableBoundArray
	{
		[Address(RVA = "0x11E74A8", Offset = "0x11E74A8", Length = "0x8")]
		[Token(Token = "0x6002211")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000457")]
	protected virtual string Suffix
	{
		[Address(RVA = "0x11E74FC", Offset = "0x11E74FC", Length = "0x40")]
		[Token(Token = "0x6002213")]
		 get { } //Length: 64
	}

	[Address(RVA = "0x11E7464", Offset = "0x11E7464", Length = "0x24")]
	[Token(Token = "0x600220C")]
	internal SignatureByRefType(SignatureType elementType) { }

	[Address(RVA = "0x11E74A0", Offset = "0x11E74A0", Length = "0x8")]
	[Token(Token = "0x6002210")]
	public virtual bool get_IsSZArray() { }

	[Address(RVA = "0x11E74A8", Offset = "0x11E74A8", Length = "0x8")]
	[Token(Token = "0x6002211")]
	public virtual bool get_IsVariableBoundArray() { }

	[Address(RVA = "0x11E74FC", Offset = "0x11E74FC", Length = "0x40")]
	[Token(Token = "0x6002213")]
	protected virtual string get_Suffix() { }

	[Address(RVA = "0x11E74B0", Offset = "0x11E74B0", Length = "0x4C")]
	[Token(Token = "0x6002212")]
	public virtual int GetArrayRank() { }

	[Address(RVA = "0x11E7488", Offset = "0x11E7488", Length = "0x8")]
	[Token(Token = "0x600220D")]
	protected virtual bool IsArrayImpl() { }

	[Address(RVA = "0x11E7490", Offset = "0x11E7490", Length = "0x8")]
	[Token(Token = "0x600220E")]
	protected virtual bool IsByRefImpl() { }

	[Address(RVA = "0x11E7498", Offset = "0x11E7498", Length = "0x8")]
	[Token(Token = "0x600220F")]
	protected virtual bool IsPointerImpl() { }

}

