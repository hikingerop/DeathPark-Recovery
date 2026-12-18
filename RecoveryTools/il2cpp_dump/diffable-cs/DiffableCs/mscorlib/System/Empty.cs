namespace System;

[Token(Token = "0x200015B")]
internal sealed class Empty : ISerializable
{
	[Token(Token = "0x40004EF")]
	public static readonly Empty Value; //Field offset: 0x0

	[Address(RVA = "0x12C9C30", Offset = "0x12C9C30", Length = "0x5C")]
	[Token(Token = "0x6000D54")]
	private static Empty() { }

	[Address(RVA = "0x12C9BA8", Offset = "0x12C9BA8", Length = "0x8")]
	[Token(Token = "0x6000D51")]
	private Empty() { }

	[Address(RVA = "0x12C9BC8", Offset = "0x12C9BC8", Length = "0x68")]
	[Token(Token = "0x6000D53")]
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12C9BB0", Offset = "0x12C9BB0", Length = "0x18")]
	[Token(Token = "0x6000D52")]
	public virtual string ToString() { }

}

