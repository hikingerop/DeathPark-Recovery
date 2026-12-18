namespace System.ComponentModel;

[Token(Token = "0x200016A")]
public class Win32Exception : ExternalException, ISerializable
{
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x400058A")]
	private readonly int nativeErrorCode; //Field offset: 0x8C

	[Token(Token = "0x170001BB")]
	public int NativeErrorCode
	{
		[Address(RVA = "0x1741304", Offset = "0x1741304", Length = "0x8")]
		[Token(Token = "0x60008E8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17408AC", Offset = "0x17408AC", Length = "0x74")]
	[Token(Token = "0x60008E4")]
	public Win32Exception() { }

	[Address(RVA = "0x1740920", Offset = "0x1740920", Length = "0x38")]
	[Token(Token = "0x60008E5")]
	public Win32Exception(int error) { }

	[Address(RVA = "0x1741250", Offset = "0x1741250", Length = "0x2C")]
	[Token(Token = "0x60008E6")]
	public Win32Exception(int error, string message) { }

	[Address(RVA = "0x174127C", Offset = "0x174127C", Length = "0x88")]
	[Token(Token = "0x60008E7")]
	protected Win32Exception(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1741304", Offset = "0x1741304", Length = "0x8")]
	[Token(Token = "0x60008E8")]
	public int get_NativeErrorCode() { }

	[Address(RVA = "0x1740958", Offset = "0x1740958", Length = "0x8F8")]
	[Token(Token = "0x60008EA")]
	internal static string GetErrorMessage(int error) { }

	[Address(RVA = "0x174130C", Offset = "0x174130C", Length = "0xC8")]
	[Token(Token = "0x60008E9")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

