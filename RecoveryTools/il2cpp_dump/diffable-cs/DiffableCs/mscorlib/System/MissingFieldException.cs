namespace System;

[Token(Token = "0x200013D")]
public class MissingFieldException : MissingMemberException, ISerializable
{

	[Token(Token = "0x17000105")]
	public virtual string Message
	{
		[Address(RVA = "0x12B958C", Offset = "0x12B958C", Length = "0xE8")]
		[Token(Token = "0x6000C0D")]
		 get { } //Length: 232
	}

	[Address(RVA = "0x12B92F8", Offset = "0x12B92F8", Length = "0x5C")]
	[Token(Token = "0x6000C09")]
	public MissingFieldException() { }

	[Address(RVA = "0x12B9378", Offset = "0x12B9378", Length = "0x24")]
	[Token(Token = "0x6000C0A")]
	public MissingFieldException(string message) { }

	[Address(RVA = "0x12B939C", Offset = "0x12B939C", Length = "0x28")]
	[Token(Token = "0x6000C0B")]
	public MissingFieldException(string className, string fieldName) { }

	[Address(RVA = "0x12B9420", Offset = "0x12B9420", Length = "0x4")]
	[Token(Token = "0x6000C0C")]
	protected MissingFieldException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12B958C", Offset = "0x12B958C", Length = "0xE8")]
	[Token(Token = "0x6000C0D")]
	public virtual string get_Message() { }

}

