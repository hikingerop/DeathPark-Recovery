namespace System.Xml;

[Token(Token = "0x20000C8")]
internal class XmlDownloadManager
{
	[CompilerGenerated]
	[Token(Token = "0x20000C9")]
	private sealed class <>c__DisplayClass4_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000560")]
		public Uri uri; //Field offset: 0x10

		[Address(RVA = "0x16578EC", Offset = "0x16578EC", Length = "0x8")]
		[Token(Token = "0x6000AF7")]
		public <>c__DisplayClass4_0() { }

		[Address(RVA = "0x1657A14", Offset = "0x1657A14", Length = "0x8C")]
		[Token(Token = "0x6000AF8")]
		internal Stream <GetStreamAsync>b__0() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000CA")]
	private struct <GetNonFileStreamAsync>d__5 : IAsyncStateMachine
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000561")]
		public int <>1__state; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000562")]
		public AsyncTaskMethodBuilder<Stream> <>t__builder; //Field offset: 0x8
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000563")]
		public Uri uri; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000564")]
		public ICredentials credentials; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000565")]
		public IWebProxy proxy; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000566")]
		public RequestCachePolicy cachePolicy; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000567")]
		public XmlDownloadManager <>4__this; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000568")]
		private WebRequest <req>5__2; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000569")]
		private ConfiguredTaskAwaiter<WebResponse> <>u__1; //Field offset: 0x50

		[Address(RVA = "0x1657AA0", Offset = "0x1657AA0", Length = "0x7B0")]
		[Token(Token = "0x6000AF9")]
		private override void MoveNext() { }

		[Address(RVA = "0x1658250", Offset = "0x1658250", Length = "0x7C")]
		[DebuggerHidden]
		[Token(Token = "0x6000AFA")]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400055F")]
	private Hashtable connections; //Field offset: 0x10

	[Address(RVA = "0x1657A0C", Offset = "0x1657A0C", Length = "0x8")]
	[Token(Token = "0x6000AF6")]
	public XmlDownloadManager() { }

	[Address(RVA = "0x1656FBC", Offset = "0x1656FBC", Length = "0x470")]
	[Token(Token = "0x6000AF2")]
	private Stream GetNonFileStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	[Address(RVA = "0x16578F4", Offset = "0x16578F4", Length = "0x118")]
	[AsyncStateMachine(typeof(<GetNonFileStreamAsync>d__5))]
	[Token(Token = "0x6000AF5")]
	private Task<Stream> GetNonFileStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	[Address(RVA = "0x1656EBC", Offset = "0x1656EBC", Length = "0x100")]
	[Token(Token = "0x6000AF1")]
	internal Stream GetStream(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	[Address(RVA = "0x165778C", Offset = "0x165778C", Length = "0x160")]
	[Token(Token = "0x6000AF4")]
	internal Task<Stream> GetStreamAsync(Uri uri, ICredentials credentials, IWebProxy proxy, RequestCachePolicy cachePolicy) { }

	[Address(RVA = "0x1657618", Offset = "0x1657618", Length = "0x174")]
	[Token(Token = "0x6000AF3")]
	internal void Remove(string host) { }

}

