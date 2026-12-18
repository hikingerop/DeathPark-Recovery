namespace System.Xml;

[Token(Token = "0x20000E3")]
public class XmlUrlResolver : XmlResolver
{
	[CompilerGenerated]
	[Token(Token = "0x20000E4")]
	private struct <GetEntityAsync>d__15 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005A6")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005A7")]
		public AsyncTaskMethodBuilder<Object> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40005A8")]
		public Type ofObjectToReturn; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40005A9")]
		public Uri absoluteUri; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40005AA")]
		public XmlUrlResolver <>4__this; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40005AB")]
		private ConfiguredTaskAwaiter<Stream> <>u__1; //Field offset: 0x38

		[Address(RVA = "0x165CCF8", Offset = "0x165CCF8", Length = "0x3C4")]
		[Token(Token = "0x6000B93")]
		private override void MoveNext() { }

		[Address(RVA = "0x165D0BC", Offset = "0x165D0BC", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000B94")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Token(Token = "0x40005A2")]
	private static object s_DownloadManager; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005A3")]
	private ICredentials _credentials; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005A4")]
	private IWebProxy _proxy; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005A5")]
	private RequestCachePolicy _cachePolicy; //Field offset: 0x20

	[Token(Token = "0x170002E1")]
	private static XmlDownloadManager DownloadManager
	{
		[Address(RVA = "0x165C9D0", Offset = "0x165C9D0", Length = "0xCC")]
		[Token(Token = "0x6000B8E")]
		private get { } //Length: 204
	}

	[Address(RVA = "0x165CA9C", Offset = "0x165CA9C", Length = "0x8")]
	[Token(Token = "0x6000B8F")]
	public XmlUrlResolver() { }

	[Address(RVA = "0x165C9D0", Offset = "0x165C9D0", Length = "0xCC")]
	[Token(Token = "0x6000B8E")]
	private static XmlDownloadManager get_DownloadManager() { }

	[Address(RVA = "0x165CAA4", Offset = "0x165CAA4", Length = "0x150")]
	[Token(Token = "0x6000B90")]
	public virtual object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn) { }

	[Address(RVA = "0x165CBF8", Offset = "0x165CBF8", Length = "0x100")]
	[AsyncStateMachine(typeof(<GetEntityAsync>d__15))]
	[Token(Token = "0x6000B92")]
	public virtual Task<Object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn) { }

	[Address(RVA = "0x165CBF4", Offset = "0x165CBF4", Length = "0x4")]
	[Token(Token = "0x6000B91")]
	public virtual Uri ResolveUri(Uri baseUri, string relativeUri) { }

}

