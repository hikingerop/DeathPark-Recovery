namespace System.Security;

[ComVisible(True)]
[Token(Token = "0x20002AB")]
public class SecurityException : SystemException
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000B85")]
	private string permissionState; //Field offset: 0x90

	[Address(RVA = "0x11672FC", Offset = "0x11672FC", Length = "0x68")]
	[Token(Token = "0x6001731")]
	public SecurityException() { }

	[Address(RVA = "0x1167364", Offset = "0x1167364", Length = "0x24")]
	[Token(Token = "0x6001732")]
	public SecurityException(string message) { }

	[Address(RVA = "0x1167388", Offset = "0x1167388", Length = "0x100")]
	[Token(Token = "0x6001733")]
	protected SecurityException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x1167488", Offset = "0x1167488", Length = "0x24")]
	[Token(Token = "0x6001734")]
	public SecurityException(string message, Exception inner) { }

	[Address(RVA = "0x11674AC", Offset = "0x11674AC", Length = "0x100")]
	[Token(Token = "0x6001735")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11675AC", Offset = "0x11675AC", Length = "0x8")]
	[Token(Token = "0x6001736")]
	public virtual string ToString() { }

}

