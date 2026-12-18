namespace System.Xml.Schema;

[Token(Token = "0x2000212")]
public class XmlSchemaException : SystemException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000B5D")]
	private string res; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000B5E")]
	private String[] args; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000B5F")]
	private string sourceUri; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x4000B60")]
	private int lineNumber; //Field offset: 0xA8
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000B61")]
	private int linePosition; //Field offset: 0xAC
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000B62")]
	private XmlSchemaObject sourceSchemaObject; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000B63")]
	private string message; //Field offset: 0xB8

	[Token(Token = "0x170005E1")]
	internal String[] Args
	{
		[Address(RVA = "0x15BA6B0", Offset = "0x15BA6B0", Length = "0x8")]
		[Token(Token = "0x6001563")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005E0")]
	internal string GetRes
	{
		[Address(RVA = "0x15BA6A8", Offset = "0x15BA6A8", Length = "0x8")]
		[Token(Token = "0x6001562")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x170005E3")]
	public int LineNumber
	{
		[Address(RVA = "0x15BA6C0", Offset = "0x15BA6C0", Length = "0x8")]
		[Token(Token = "0x6001565")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005E4")]
	public int LinePosition
	{
		[Address(RVA = "0x15BA6C8", Offset = "0x15BA6C8", Length = "0x8")]
		[Token(Token = "0x6001566")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005E6")]
	public virtual string Message
	{
		[Address(RVA = "0x15BA704", Offset = "0x15BA704", Length = "0x18")]
		[Token(Token = "0x600156B")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170005E5")]
	public XmlSchemaObject SourceSchemaObject
	{
		[Address(RVA = "0x15BA6D0", Offset = "0x15BA6D0", Length = "0x8")]
		[Token(Token = "0x6001567")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170005E2")]
	public string SourceUri
	{
		[Address(RVA = "0x15BA6B8", Offset = "0x15BA6B8", Length = "0x8")]
		[Token(Token = "0x6001564")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15B9D70", Offset = "0x15B9D70", Length = "0x368")]
	[Token(Token = "0x6001552")]
	protected XmlSchemaException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x15BA440", Offset = "0x15BA440", Length = "0x88")]
	[Token(Token = "0x6001560")]
	internal XmlSchemaException(string res, String[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition, XmlSchemaObject source) { }

	[Address(RVA = "0x15BA598", Offset = "0x15BA598", Length = "0x80")]
	[Token(Token = "0x600155F")]
	internal XmlSchemaException(string res, String[] args, XmlSchemaObject source) { }

	[Address(RVA = "0x15BA58C", Offset = "0x15BA58C", Length = "0xC")]
	[Token(Token = "0x600155D")]
	internal XmlSchemaException(string res, XmlSchemaObject source) { }

	[Address(RVA = "0x15ADC14", Offset = "0x15ADC14", Length = "0x78")]
	[Token(Token = "0x600155C")]
	internal XmlSchemaException(string res, String[] args, string sourceUri, int lineNumber, int linePosition) { }

	[Address(RVA = "0x15BA520", Offset = "0x15BA520", Length = "0x6C")]
	[Token(Token = "0x600155B")]
	internal XmlSchemaException(string res, string sourceUri, int lineNumber, int linePosition) { }

	[Address(RVA = "0x15ADD54", Offset = "0x15ADD54", Length = "0xD0")]
	[Token(Token = "0x600155A")]
	internal XmlSchemaException(string res, string arg, string sourceUri, int lineNumber, int linePosition) { }

	[Address(RVA = "0x15BA618", Offset = "0x15BA618", Length = "0x90")]
	[Token(Token = "0x600155E")]
	internal XmlSchemaException(string res, string arg, XmlSchemaObject source) { }

	[Address(RVA = "0x15BA4C8", Offset = "0x15BA4C8", Length = "0x58")]
	[Token(Token = "0x6001558")]
	internal XmlSchemaException(string res, String[] args) { }

	[Address(RVA = "0x15BA330", Offset = "0x15BA330", Length = "0x104")]
	[Token(Token = "0x6001557")]
	public XmlSchemaException(string message, Exception innerException, int lineNumber, int linePosition) { }

	[Address(RVA = "0x15BA434", Offset = "0x15BA434", Length = "0xC")]
	[Token(Token = "0x6001556")]
	public XmlSchemaException(string message, Exception innerException) { }

	[Address(RVA = "0x15BA320", Offset = "0x15BA320", Length = "0x10")]
	[Token(Token = "0x6001555")]
	public XmlSchemaException(string message) { }

	[Address(RVA = "0x15BA30C", Offset = "0x15BA30C", Length = "0x14")]
	[Token(Token = "0x6001554")]
	public XmlSchemaException() { }

	[Address(RVA = "0x15B2278", Offset = "0x15B2278", Length = "0xB0")]
	[Token(Token = "0x6001559")]
	internal XmlSchemaException(string res, string arg) { }

	[Address(RVA = "0x15BA0D8", Offset = "0x15BA0D8", Length = "0xC4")]
	[Token(Token = "0x6001561")]
	internal static string CreateMessage(string res, String[] args) { }

	[Address(RVA = "0x15BA6B0", Offset = "0x15BA6B0", Length = "0x8")]
	[Token(Token = "0x6001563")]
	internal String[] get_Args() { }

	[Address(RVA = "0x15BA6A8", Offset = "0x15BA6A8", Length = "0x8")]
	[Token(Token = "0x6001562")]
	internal string get_GetRes() { }

	[Address(RVA = "0x15BA6C0", Offset = "0x15BA6C0", Length = "0x8")]
	[Token(Token = "0x6001565")]
	public int get_LineNumber() { }

	[Address(RVA = "0x15BA6C8", Offset = "0x15BA6C8", Length = "0x8")]
	[Token(Token = "0x6001566")]
	public int get_LinePosition() { }

	[Address(RVA = "0x15BA704", Offset = "0x15BA704", Length = "0x18")]
	[Token(Token = "0x600156B")]
	public virtual string get_Message() { }

	[Address(RVA = "0x15BA6D0", Offset = "0x15BA6D0", Length = "0x8")]
	[Token(Token = "0x6001567")]
	public XmlSchemaObject get_SourceSchemaObject() { }

	[Address(RVA = "0x15BA6B8", Offset = "0x15BA6B8", Length = "0x8")]
	[Token(Token = "0x6001564")]
	public string get_SourceUri() { }

	[Address(RVA = "0x15BA19C", Offset = "0x15BA19C", Length = "0x170")]
	[Token(Token = "0x6001553")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x15BA6D8", Offset = "0x15BA6D8", Length = "0x8")]
	[Token(Token = "0x6001569")]
	internal void SetSchemaObject(XmlSchemaObject source) { }

	[Address(RVA = "0x15BA6E0", Offset = "0x15BA6E0", Length = "0x24")]
	[Token(Token = "0x600156A")]
	internal void SetSource(XmlSchemaObject source) { }

	[Address(RVA = "0x15B17C0", Offset = "0x15B17C0", Length = "0xC")]
	[Token(Token = "0x6001568")]
	internal void SetSource(string sourceUri, int lineNumber, int linePosition) { }

}

