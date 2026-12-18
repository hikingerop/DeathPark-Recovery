namespace System;

[ComVisible(True)]
[Token(Token = "0x2000193")]
public abstract class MulticastDelegate : Delegate
{
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400066C")]
	private Delegate[] delegates; //Field offset: 0x78

	[Address(RVA = "0x12E52AC", Offset = "0x12E52AC", Length = "0x26C")]
	[Token(Token = "0x6000F4D")]
	protected virtual Delegate CombineImpl(Delegate follow) { }

	[Address(RVA = "0x12E5070", Offset = "0x12E5070", Length = "0x124")]
	[Token(Token = "0x6000F49")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12E5194", Offset = "0x12E5194", Length = "0x4")]
	[Token(Token = "0x6000F4A")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12E51E0", Offset = "0x12E51E0", Length = "0xCC")]
	[Token(Token = "0x6000F4C")]
	public virtual Delegate[] GetInvocationList() { }

	[Address(RVA = "0x12E5198", Offset = "0x12E5198", Length = "0x48")]
	[Token(Token = "0x6000F4B")]
	protected virtual MethodInfo GetMethodImpl() { }

	[Address(RVA = "0x12E506C", Offset = "0x12E506C", Length = "0x4")]
	[Token(Token = "0x6000F48")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12E5518", Offset = "0x12E5518", Length = "0x12C")]
	[Token(Token = "0x6000F4E")]
	private int LastIndexOf(Delegate[] haystack, Delegate[] needle) { }

	[Address(RVA = "0x12E5644", Offset = "0x12E5644", Length = "0x2DC")]
	[Token(Token = "0x6000F4F")]
	protected virtual Delegate RemoveImpl(Delegate value) { }

}

