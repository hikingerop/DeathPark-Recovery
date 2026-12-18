namespace System.Reflection;

[Token(Token = "0x20004CB")]
public sealed class ReflectionTypeLoadException : SystemException, ISerializable
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40012FF")]
	private readonly Type[] <Types>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4001300")]
	private readonly Exception[] <LoaderExceptions>k__BackingField; //Field offset: 0x98

	[Token(Token = "0x17000450")]
	public Exception[] LoaderExceptions
	{
		[Address(RVA = "0x11E7184", Offset = "0x11E7184", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6002200")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000451")]
	public virtual string Message
	{
		[Address(RVA = "0x11E718C", Offset = "0x11E718C", Length = "0x8")]
		[Token(Token = "0x6002201")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11E6F0C", Offset = "0x11E6F0C", Length = "0x3C")]
	[Token(Token = "0x60021FD")]
	public ReflectionTypeLoadException(Type[] classes, Exception[] exceptions) { }

	[Address(RVA = "0x11E6F48", Offset = "0x11E6F48", Length = "0x120")]
	[Token(Token = "0x60021FE")]
	private ReflectionTypeLoadException(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11E7194", Offset = "0x11E7194", Length = "0x168")]
	[Token(Token = "0x6002203")]
	private string CreateString(bool isMessage) { }

	[Address(RVA = "0x11E7184", Offset = "0x11E7184", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6002200")]
	public Exception[] get_LoaderExceptions() { }

	[Address(RVA = "0x11E718C", Offset = "0x11E718C", Length = "0x8")]
	[Token(Token = "0x6002201")]
	public virtual string get_Message() { }

	[Address(RVA = "0x11E7068", Offset = "0x11E7068", Length = "0x11C")]
	[Token(Token = "0x60021FF")]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11E72FC", Offset = "0x11E72FC", Length = "0x8")]
	[Token(Token = "0x6002202")]
	public virtual string ToString() { }

}

