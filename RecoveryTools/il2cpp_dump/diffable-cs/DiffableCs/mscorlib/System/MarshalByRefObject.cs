namespace System;

[ComVisible(True)]
[Token(Token = "0x200018D")]
public abstract class MarshalByRefObject
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400065E")]
	private object _identity; //Field offset: 0x10

	[Token(Token = "0x1700015B")]
	internal ServerIdentity ObjectIdentity
	{
		[Address(RVA = "0x12E13FC", Offset = "0x12E13FC", Length = "0x38")]
		[Token(Token = "0x6000F2A")]
		internal get { } //Length: 56
		[Address(RVA = "0x12E1434", Offset = "0x12E1434", Length = "0x38")]
		[Token(Token = "0x6000F2B")]
		internal set { } //Length: 56
	}

	[Address(RVA = "0x12DAA08", Offset = "0x12DAA08", Length = "0x4")]
	[Token(Token = "0x6000F29")]
	protected MarshalByRefObject() { }

	[Address(RVA = "0x12E146C", Offset = "0x12E146C", Length = "0x38")]
	[Token(Token = "0x6000F2C")]
	public override ObjRef CreateObjRef(Type requestedType) { }

	[Address(RVA = "0x12E13FC", Offset = "0x12E13FC", Length = "0x38")]
	[Token(Token = "0x6000F2A")]
	internal ServerIdentity get_ObjectIdentity() { }

	[Address(RVA = "0x12E14A4", Offset = "0x12E14A4", Length = "0x38")]
	[Token(Token = "0x6000F2D")]
	public override object InitializeLifetimeService() { }

	[Address(RVA = "0x12E1434", Offset = "0x12E1434", Length = "0x38")]
	[Token(Token = "0x6000F2B")]
	internal void set_ObjectIdentity(ServerIdentity value) { }

}

