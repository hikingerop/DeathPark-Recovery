namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x20003A0")]
public class RemotingSurrogateSelector : ISurrogateSelector
{
	[Token(Token = "0x4000E65")]
	private static Type s_cachedTypeObjRef; //Field offset: 0x0
	[Token(Token = "0x4000E66")]
	private static ObjRefSurrogate _objRefSurrogate; //Field offset: 0x8
	[Token(Token = "0x4000E67")]
	private static RemotingSurrogate _objRemotingSurrogate; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000E68")]
	private ISurrogateSelector _next; //Field offset: 0x10

	[Address(RVA = "0x11B5F44", Offset = "0x11B5F44", Length = "0xF4")]
	[Token(Token = "0x6001CA8")]
	private static RemotingSurrogateSelector() { }

	[Address(RVA = "0x11B5DA0", Offset = "0x11B5DA0", Length = "0x8")]
	[Token(Token = "0x6001CA6")]
	public RemotingSurrogateSelector() { }

	[Address(RVA = "0x11B5DA8", Offset = "0x11B5DA8", Length = "0x19C")]
	[Token(Token = "0x6001CA7")]
	public override ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector ssout) { }

}

