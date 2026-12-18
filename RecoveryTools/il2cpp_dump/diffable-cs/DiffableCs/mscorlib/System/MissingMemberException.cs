namespace System;

[Token(Token = "0x200013E")]
public class MissingMemberException : MemberAccessException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40004AC")]
	protected string ClassName; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40004AD")]
	protected string MemberName; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40004AE")]
	protected Byte[] Signature; //Field offset: 0xA0

	[Token(Token = "0x17000106")]
	public virtual string Message
	{
		[Address(RVA = "0x12B9674", Offset = "0x12B9674", Length = "0xE8")]
		[Token(Token = "0x6000C12")]
		 get { } //Length: 232
	}

	[Address(RVA = "0x12B93C4", Offset = "0x12B93C4", Length = "0x5C")]
	[Token(Token = "0x6000C0E")]
	public MissingMemberException() { }

	[Address(RVA = "0x12B9354", Offset = "0x12B9354", Length = "0x24")]
	[Token(Token = "0x6000C0F")]
	public MissingMemberException(string message) { }

	[Address(RVA = "0x12B9424", Offset = "0x12B9424", Length = "0x168")]
	[Token(Token = "0x6000C10")]
	protected MissingMemberException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12B989C", Offset = "0x12B989C", Length = "0x18")]
	[Token(Token = "0x6000C13")]
	internal static string FormatSignature(Byte[] signature) { }

	[Address(RVA = "0x12B9674", Offset = "0x12B9674", Length = "0xE8")]
	[Token(Token = "0x6000C12")]
	public virtual string get_Message() { }

	[Address(RVA = "0x12B975C", Offset = "0x12B975C", Length = "0x140")]
	[Token(Token = "0x6000C11")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

