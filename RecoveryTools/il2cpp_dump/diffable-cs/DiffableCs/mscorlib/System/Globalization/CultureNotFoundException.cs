namespace System.Globalization;

[Token(Token = "0x2000512")]
public class CultureNotFoundException : ArgumentException
{
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400145E")]
	private string _invalidCultureName; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400145F")]
	private Nullable<Int32> _invalidCultureId; //Field offset: 0xA0

	[Token(Token = "0x17000534")]
	private static string DefaultMessage
	{
		[Address(RVA = "0x11FD0C8", Offset = "0x11FD0C8", Length = "0x40")]
		[Token(Token = "0x6002563")]
		private get { } //Length: 64
	}

	[Token(Token = "0x17000535")]
	private string FormatedInvalidCultureId
	{
		[Address(RVA = "0x11FD454", Offset = "0x11FD454", Length = "0x164")]
		[Token(Token = "0x6002564")]
		private get { } //Length: 356
	}

	[Token(Token = "0x17000532")]
	public override Nullable<Int32> InvalidCultureId
	{
		[Address(RVA = "0x11FD444", Offset = "0x11FD444", Length = "0x8")]
		[Token(Token = "0x6002561")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000533")]
	public override string InvalidCultureName
	{
		[Address(RVA = "0x11FD44C", Offset = "0x11FD44C", Length = "0x8")]
		[Token(Token = "0x6002562")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000536")]
	public virtual string Message
	{
		[Address(RVA = "0x11FD5B8", Offset = "0x11FD5B8", Length = "0xF8")]
		[Token(Token = "0x6002565")]
		 get { } //Length: 248
	}

	[Address(RVA = "0x11FD07C", Offset = "0x11FD07C", Length = "0x4C")]
	[Token(Token = "0x600255D")]
	public CultureNotFoundException() { }

	[Address(RVA = "0x11FD108", Offset = "0x11FD108", Length = "0x14")]
	[Token(Token = "0x600255E")]
	public CultureNotFoundException(string paramName, string message) { }

	[Address(RVA = "0x11FD11C", Offset = "0x11FD11C", Length = "0x1E0")]
	[Token(Token = "0x600255F")]
	protected CultureNotFoundException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11FD0C8", Offset = "0x11FD0C8", Length = "0x40")]
	[Token(Token = "0x6002563")]
	private static string get_DefaultMessage() { }

	[Address(RVA = "0x11FD454", Offset = "0x11FD454", Length = "0x164")]
	[Token(Token = "0x6002564")]
	private string get_FormatedInvalidCultureId() { }

	[Address(RVA = "0x11FD444", Offset = "0x11FD444", Length = "0x8")]
	[Token(Token = "0x6002561")]
	public override Nullable<Int32> get_InvalidCultureId() { }

	[Address(RVA = "0x11FD44C", Offset = "0x11FD44C", Length = "0x8")]
	[Token(Token = "0x6002562")]
	public override string get_InvalidCultureName() { }

	[Address(RVA = "0x11FD5B8", Offset = "0x11FD5B8", Length = "0xF8")]
	[Token(Token = "0x6002565")]
	public virtual string get_Message() { }

	[Address(RVA = "0x11FD2FC", Offset = "0x11FD2FC", Length = "0x148")]
	[Token(Token = "0x6002560")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

