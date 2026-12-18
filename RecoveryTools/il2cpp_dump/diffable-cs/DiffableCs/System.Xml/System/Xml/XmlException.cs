namespace System.Xml;

[Token(Token = "0x20000DA")]
public class XmlException : SystemException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000574")]
	private string res; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000575")]
	private String[] args; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000576")]
	private int lineNumber; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x4000577")]
	private int linePosition; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA8")]
	[OptionalField]
	[Token(Token = "0x4000578")]
	private string sourceUri; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x4000579")]
	private string message; //Field offset: 0xB0

	[Token(Token = "0x170002D8")]
	public int LineNumber
	{
		[Address(RVA = "0x165AE74", Offset = "0x165AE74", Length = "0x8")]
		[Token(Token = "0x6000B5B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002D9")]
	public int LinePosition
	{
		[Address(RVA = "0x165AE7C", Offset = "0x165AE7C", Length = "0x8")]
		[Token(Token = "0x6000B5C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DA")]
	public virtual string Message
	{
		[Address(RVA = "0x165AE84", Offset = "0x165AE84", Length = "0x18")]
		[Token(Token = "0x6000B5D")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170002DB")]
	internal string ResString
	{
		[Address(RVA = "0x165AE9C", Offset = "0x165AE9C", Length = "0x8")]
		[Token(Token = "0x6000B5E")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1659F68", Offset = "0x1659F68", Length = "0x388")]
	[Token(Token = "0x6000B43")]
	protected XmlException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x165A8D4", Offset = "0x165A8D4", Length = "0x80")]
	[Token(Token = "0x6000B55")]
	internal XmlException(string res, String[] args, Exception innerException, int lineNumber, int linePosition, string sourceUri) { }

	[Address(RVA = "0x165ADA4", Offset = "0x165ADA4", Length = "0x7C")]
	[Token(Token = "0x6000B54")]
	internal XmlException(string res, String[] args, Exception innerException, int lineNumber, int linePosition) { }

	[Address(RVA = "0x165AD28", Offset = "0x165AD28", Length = "0x7C")]
	[Token(Token = "0x6000B53")]
	internal XmlException(string res, String[] args, int lineNumber, int linePosition, string sourceUri) { }

	[Address(RVA = "0x1656914", Offset = "0x1656914", Length = "0x70")]
	[Token(Token = "0x6000B52")]
	internal XmlException(string res, String[] args, int lineNumber, int linePosition) { }

	[Address(RVA = "0x165AC54", Offset = "0x165AC54", Length = "0xD4")]
	[Token(Token = "0x6000B51")]
	internal XmlException(string res, string arg, int lineNumber, int linePosition, string sourceUri) { }

	[Address(RVA = "0x165AAA8", Offset = "0x165AAA8", Length = "0x1A4")]
	[Token(Token = "0x6000B4F")]
	internal XmlException(string res, String[] args, IXmlLineInfo lineInfo, string sourceUri) { }

	[Address(RVA = "0x165AC4C", Offset = "0x165AC4C", Length = "0x8")]
	[Token(Token = "0x6000B4E")]
	internal XmlException(string res, String[] args, IXmlLineInfo lineInfo) { }

	[Address(RVA = "0x165AA14", Offset = "0x165AA14", Length = "0x94")]
	[Token(Token = "0x6000B4D")]
	internal XmlException(string res, string arg, IXmlLineInfo lineInfo) { }

	[Address(RVA = "0x16566A8", Offset = "0x16566A8", Length = "0xC8")]
	[Token(Token = "0x6000B50")]
	internal XmlException(string res, string arg, int lineNumber, int linePosition) { }

	[Address(RVA = "0x164EFD0", Offset = "0x164EFD0", Length = "0xB4")]
	[Token(Token = "0x6000B4B")]
	internal XmlException(string res, string arg) { }

	[Address(RVA = "0x164F1B0", Offset = "0x164F1B0", Length = "0x5C")]
	[Token(Token = "0x6000B4A")]
	internal XmlException(string res, String[] args) { }

	[Address(RVA = "0x165A6F4", Offset = "0x165A6F4", Length = "0x10C")]
	[Token(Token = "0x6000B49")]
	internal XmlException(string message, Exception innerException, int lineNumber, int linePosition, string sourceUri) { }

	[Address(RVA = "0x165A6DC", Offset = "0x165A6DC", Length = "0x8")]
	[Token(Token = "0x6000B48")]
	public XmlException(string message, Exception innerException, int lineNumber, int linePosition) { }

	[Address(RVA = "0x165A6E4", Offset = "0x165A6E4", Length = "0x10")]
	[Token(Token = "0x6000B47")]
	public XmlException(string message, Exception innerException) { }

	[Address(RVA = "0x165A6C8", Offset = "0x165A6C8", Length = "0x14")]
	[Token(Token = "0x6000B46")]
	public XmlException(string message) { }

	[Address(RVA = "0x165A6B0", Offset = "0x165A6B0", Length = "0x18")]
	[Token(Token = "0x6000B45")]
	public XmlException() { }

	[Address(RVA = "0x165A954", Offset = "0x165A954", Length = "0xC0")]
	[Token(Token = "0x6000B4C")]
	internal XmlException(string res, string arg, string sourceUri) { }

	[Address(RVA = "0x164F154", Offset = "0x164F154", Length = "0x5C")]
	[Token(Token = "0x6000B58")]
	internal static String[] BuildCharExceptionArgs(string data, int invCharIndex) { }

	[Address(RVA = "0x165AE20", Offset = "0x165AE20", Length = "0x54")]
	[Token(Token = "0x6000B59")]
	internal static String[] BuildCharExceptionArgs(Char[] data, int length, int invCharIndex) { }

	[Address(RVA = "0x164F4E4", Offset = "0x164F4E4", Length = "0x250")]
	[Token(Token = "0x6000B5A")]
	internal static String[] BuildCharExceptionArgs(char invChar, char nextChar) { }

	[Address(RVA = "0x165A2F0", Offset = "0x165A2F0", Length = "0x250")]
	[Token(Token = "0x6000B57")]
	private static string CreateMessage(string res, String[] args, int lineNumber, int linePosition) { }

	[Address(RVA = "0x165A800", Offset = "0x165A800", Length = "0xD4")]
	[Token(Token = "0x6000B56")]
	private static string FormatUserMessage(string message, int lineNumber, int linePosition) { }

	[Address(RVA = "0x165AE74", Offset = "0x165AE74", Length = "0x8")]
	[Token(Token = "0x6000B5B")]
	public int get_LineNumber() { }

	[Address(RVA = "0x165AE7C", Offset = "0x165AE7C", Length = "0x8")]
	[Token(Token = "0x6000B5C")]
	public int get_LinePosition() { }

	[Address(RVA = "0x165AE84", Offset = "0x165AE84", Length = "0x18")]
	[Token(Token = "0x6000B5D")]
	public virtual string get_Message() { }

	[Address(RVA = "0x165AE9C", Offset = "0x165AE9C", Length = "0x8")]
	[Token(Token = "0x6000B5E")]
	internal string get_ResString() { }

	[Address(RVA = "0x165A540", Offset = "0x165A540", Length = "0x170")]
	[Token(Token = "0x6000B44")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

