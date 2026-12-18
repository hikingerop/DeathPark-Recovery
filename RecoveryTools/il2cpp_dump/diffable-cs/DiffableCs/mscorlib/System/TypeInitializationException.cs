namespace System;

[Token(Token = "0x200011F")]
public sealed class TypeInitializationException : SystemException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40003D9")]
	private string _typeName; //Field offset: 0x90

	[Token(Token = "0x170000EF")]
	public string TypeName
	{
		[Address(RVA = "0x12B3124", Offset = "0x12B3124", Length = "0x24")]
		[Token(Token = "0x6000AD0")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x12B2ED4", Offset = "0x12B2ED4", Length = "0x58")]
	[Token(Token = "0x6000ACB")]
	private TypeInitializationException() { }

	[Address(RVA = "0x12B2F2C", Offset = "0x12B2F2C", Length = "0x80")]
	[Token(Token = "0x6000ACC")]
	public TypeInitializationException(string fullTypeName, Exception innerException) { }

	[Address(RVA = "0x12B2FAC", Offset = "0x12B2FAC", Length = "0x38")]
	[Token(Token = "0x6000ACD")]
	internal TypeInitializationException(string fullTypeName, string message, Exception innerException) { }

	[Address(RVA = "0x12B2FE4", Offset = "0x12B2FE4", Length = "0x84")]
	[Token(Token = "0x6000ACE")]
	internal TypeInitializationException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x12B3124", Offset = "0x12B3124", Length = "0x24")]
	[Token(Token = "0x6000AD0")]
	public string get_TypeName() { }

	[Address(RVA = "0x12B3068", Offset = "0x12B3068", Length = "0xBC")]
	[Token(Token = "0x6000ACF")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

