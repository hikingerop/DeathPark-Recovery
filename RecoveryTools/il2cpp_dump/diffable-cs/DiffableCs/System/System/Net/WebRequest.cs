namespace System.Net;

[Token(Token = "0x2000207")]
public abstract class WebRequest : MarshalByRefObject, ISerializable
{
	[CompilerGenerated]
	[Token(Token = "0x2000209")]
	private sealed class <>c__DisplayClass79_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400082A")]
		public WindowsIdentity currentUser; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400082B")]
		public WebRequest <>4__this; //Field offset: 0x18

		[Address(RVA = "0x1764284", Offset = "0x1764284", Length = "0x8")]
		[Token(Token = "0x6000D8A")]
		public <>c__DisplayClass79_0() { }

		[Address(RVA = "0x176428C", Offset = "0x176428C", Length = "0x2E8")]
		[Token(Token = "0x6000D8B")]
		internal Task<WebResponse> <GetResponseAsync>b__1() { }

	}

	[Token(Token = "0x2000208")]
	public class DesignerWebRequestCreate : IWebRequestCreate
	{

		[Address(RVA = "0x176427C", Offset = "0x176427C", Length = "0x8")]
		[Token(Token = "0x6000D89")]
		public DesignerWebRequestCreate() { }

		[Address(RVA = "0x1764224", Offset = "0x1764224", Length = "0x58")]
		[Token(Token = "0x6000D88")]
		public override WebRequest Create(Uri uri) { }

	}

	[Token(Token = "0x400081F")]
	private static ArrayList s_PrefixList; //Field offset: 0x0
	[Token(Token = "0x4000820")]
	private static object s_InternalSyncObject; //Field offset: 0x8
	[Token(Token = "0x4000821")]
	private static Queue s_DefaultTimerQueue; //Field offset: 0x10
	[Token(Token = "0x4000827")]
	private static DesignerWebRequestCreate webRequestCreate; //Field offset: 0x18
	[Token(Token = "0x4000828")]
	private static IWebProxy s_DefaultWebProxy; //Field offset: 0x20
	[Token(Token = "0x4000829")]
	private static bool s_DefaultWebProxyInitialized; //Field offset: 0x28
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000822")]
	private AuthenticationLevel m_AuthenticationLevel; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000823")]
	private TokenImpersonationLevel m_ImpersonationLevel; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000824")]
	private RequestCachePolicy m_CachePolicy; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000825")]
	private RequestCacheProtocol m_CacheProtocol; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000826")]
	private RequestCacheBinding m_CacheBinding; //Field offset: 0x30

	[Token(Token = "0x170002D0")]
	public override RequestCachePolicy CachePolicy
	{
		[Address(RVA = "0x17636B0", Offset = "0x17636B0", Length = "0x4")]
		[Token(Token = "0x6000D6F")]
		 set { } //Length: 4
	}

	[Token(Token = "0x170002D9")]
	internal RequestCacheProtocol CacheProtocol
	{
		[Address(RVA = "0x1763C7C", Offset = "0x1763C7C", Length = "0x8")]
		[Token(Token = "0x6000D83")]
		internal get { } //Length: 8
		[Address(RVA = "0x1763C84", Offset = "0x1763C84", Length = "0x8")]
		[Token(Token = "0x6000D84")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x170002D4")]
	public override long ContentLength
	{
		[Address(RVA = "0x17637F4", Offset = "0x17637F4", Length = "0x24")]
		[Token(Token = "0x6000D75")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170002D5")]
	public override ICredentials Credentials
	{
		[Address(RVA = "0x1763818", Offset = "0x1763818", Length = "0x24")]
		[Token(Token = "0x6000D76")]
		 get { } //Length: 36
		[Address(RVA = "0x176383C", Offset = "0x176383C", Length = "0x24")]
		[Token(Token = "0x6000D77")]
		 set { } //Length: 36
	}

	[Token(Token = "0x170002D3")]
	public override WebHeaderCollection Headers
	{
		[Address(RVA = "0x17637D0", Offset = "0x17637D0", Length = "0x24")]
		[Token(Token = "0x6000D74")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170002DA")]
	internal static IWebProxy InternalDefaultWebProxy
	{
		[Address(RVA = "0x1763C8C", Offset = "0x1763C8C", Length = "0x1C8")]
		[Token(Token = "0x6000D85")]
		internal get { } //Length: 456
	}

	[Token(Token = "0x170002CE")]
	private static object InternalSyncObject
	{
		[Address(RVA = "0x1762DD8", Offset = "0x1762DD8", Length = "0xCC")]
		[Token(Token = "0x6000D65")]
		private get { } //Length: 204
	}

	[Token(Token = "0x170002D1")]
	public override string Method
	{
		[Address(RVA = "0x1763764", Offset = "0x1763764", Length = "0x24")]
		[Token(Token = "0x6000D71")]
		 get { } //Length: 36
		[Address(RVA = "0x1763788", Offset = "0x1763788", Length = "0x24")]
		[Token(Token = "0x6000D72")]
		 set { } //Length: 36
	}

	[Token(Token = "0x170002CF")]
	internal static ArrayList PrefixList
	{
		[Address(RVA = "0x1763138", Offset = "0x1763138", Length = "0x198")]
		[Token(Token = "0x6000D69")]
		internal get { } //Length: 408
	}

	[Token(Token = "0x170002D7")]
	public override IWebProxy Proxy
	{
		[Address(RVA = "0x1763884", Offset = "0x1763884", Length = "0x24")]
		[Token(Token = "0x6000D79")]
		 get { } //Length: 36
		[Address(RVA = "0x17638A8", Offset = "0x17638A8", Length = "0x24")]
		[Token(Token = "0x6000D7A")]
		 set { } //Length: 36
	}

	[Token(Token = "0x170002D2")]
	public override Uri RequestUri
	{
		[Address(RVA = "0x17637AC", Offset = "0x17637AC", Length = "0x24")]
		[Token(Token = "0x6000D73")]
		 get { } //Length: 36
	}

	[Token(Token = "0x170002D8")]
	public override int Timeout
	{
		[Address(RVA = "0x17638CC", Offset = "0x17638CC", Length = "0x24")]
		[Token(Token = "0x6000D7B")]
		 get { } //Length: 36
		[Address(RVA = "0x17638F0", Offset = "0x17638F0", Length = "0x24")]
		[Token(Token = "0x6000D7C")]
		 set { } //Length: 36
	}

	[Token(Token = "0x170002D6")]
	public override bool UseDefaultCredentials
	{
		[Address(RVA = "0x1763860", Offset = "0x1763860", Length = "0x24")]
		[Token(Token = "0x6000D78")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x1763E54", Offset = "0x1763E54", Length = "0xB4")]
	[Token(Token = "0x6000D86")]
	private static WebRequest() { }

	[Address(RVA = "0x17592DC", Offset = "0x17592DC", Length = "0x24")]
	[Token(Token = "0x6000D6B")]
	protected WebRequest() { }

	[Address(RVA = "0x1763698", Offset = "0x1763698", Length = "0x8")]
	[Token(Token = "0x6000D6C")]
	protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1763F08", Offset = "0x1763F08", Length = "0x31C")]
	[CompilerGenerated]
	[Token(Token = "0x6000D87")]
	private Task<WebResponse> <GetResponseAsync>b__79_0() { }

	[Address(RVA = "0x1763C58", Offset = "0x1763C58", Length = "0x24")]
	[Token(Token = "0x6000D82")]
	public override void Abort() { }

	[Address(RVA = "0x1763938", Offset = "0x1763938", Length = "0x24")]
	[Token(Token = "0x6000D7E")]
	public override IAsyncResult BeginGetResponse(AsyncCallback callback, object state) { }

	[Address(RVA = "0x1762EA4", Offset = "0x1762EA4", Length = "0x294")]
	[Token(Token = "0x6000D66")]
	private static WebRequest Create(Uri requestUri, bool useUriBase) { }

	[Address(RVA = "0x17632D0", Offset = "0x17632D0", Length = "0xD0")]
	[Token(Token = "0x6000D67")]
	public static WebRequest Create(string requestUriString) { }

	[Address(RVA = "0x17633A0", Offset = "0x17633A0", Length = "0xD8")]
	[Token(Token = "0x6000D68")]
	public static WebRequest Create(Uri requestUri) { }

	[Address(RVA = "0x176395C", Offset = "0x176395C", Length = "0x24")]
	[Token(Token = "0x6000D7F")]
	public override WebResponse EndGetResponse(IAsyncResult asyncResult) { }

	[Address(RVA = "0x1763C7C", Offset = "0x1763C7C", Length = "0x8")]
	[Token(Token = "0x6000D83")]
	internal RequestCacheProtocol get_CacheProtocol() { }

	[Address(RVA = "0x17637F4", Offset = "0x17637F4", Length = "0x24")]
	[Token(Token = "0x6000D75")]
	public override long get_ContentLength() { }

	[Address(RVA = "0x1763818", Offset = "0x1763818", Length = "0x24")]
	[Token(Token = "0x6000D76")]
	public override ICredentials get_Credentials() { }

	[Address(RVA = "0x17637D0", Offset = "0x17637D0", Length = "0x24")]
	[Token(Token = "0x6000D74")]
	public override WebHeaderCollection get_Headers() { }

	[Address(RVA = "0x1763C8C", Offset = "0x1763C8C", Length = "0x1C8")]
	[Token(Token = "0x6000D85")]
	internal static IWebProxy get_InternalDefaultWebProxy() { }

	[Address(RVA = "0x1762DD8", Offset = "0x1762DD8", Length = "0xCC")]
	[Token(Token = "0x6000D65")]
	private static object get_InternalSyncObject() { }

	[Address(RVA = "0x1763764", Offset = "0x1763764", Length = "0x24")]
	[Token(Token = "0x6000D71")]
	public override string get_Method() { }

	[Address(RVA = "0x1763138", Offset = "0x1763138", Length = "0x198")]
	[Token(Token = "0x6000D69")]
	internal static ArrayList get_PrefixList() { }

	[Address(RVA = "0x1763884", Offset = "0x1763884", Length = "0x24")]
	[Token(Token = "0x6000D79")]
	public override IWebProxy get_Proxy() { }

	[Address(RVA = "0x17637AC", Offset = "0x17637AC", Length = "0x24")]
	[Token(Token = "0x6000D73")]
	public override Uri get_RequestUri() { }

	[Address(RVA = "0x17638CC", Offset = "0x17638CC", Length = "0x24")]
	[Token(Token = "0x6000D7B")]
	public override int get_Timeout() { }

	[Address(RVA = "0x1763860", Offset = "0x1763860", Length = "0x24")]
	[Token(Token = "0x6000D78")]
	public override bool get_UseDefaultCredentials() { }

	[Address(RVA = "0x17636AC", Offset = "0x17636AC", Length = "0x4")]
	[Token(Token = "0x6000D6E")]
	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x1763914", Offset = "0x1763914", Length = "0x24")]
	[Token(Token = "0x6000D7D")]
	public override WebResponse GetResponse() { }

	[Address(RVA = "0x1763980", Offset = "0x1763980", Length = "0x288")]
	[Token(Token = "0x6000D80")]
	public override Task<WebResponse> GetResponseAsync() { }

	[Address(RVA = "0x17636B4", Offset = "0x17636B4", Length = "0xB0")]
	[Token(Token = "0x6000D70")]
	private void InternalSetCachePolicy(RequestCachePolicy policy) { }

	[Address(RVA = "0x1763478", Offset = "0x1763478", Length = "0x220")]
	[Token(Token = "0x6000D6A")]
	private static ArrayList PopulatePrefixList() { }

	[Address(RVA = "0x1763C08", Offset = "0x1763C08", Length = "0x50")]
	[Token(Token = "0x6000D81")]
	private WindowsIdentity SafeCaptureIdenity() { }

	[Address(RVA = "0x17636B0", Offset = "0x17636B0", Length = "0x4")]
	[Token(Token = "0x6000D6F")]
	public override void set_CachePolicy(RequestCachePolicy value) { }

	[Address(RVA = "0x1763C84", Offset = "0x1763C84", Length = "0x8")]
	[Token(Token = "0x6000D84")]
	internal void set_CacheProtocol(RequestCacheProtocol value) { }

	[Address(RVA = "0x176383C", Offset = "0x176383C", Length = "0x24")]
	[Token(Token = "0x6000D77")]
	public override void set_Credentials(ICredentials value) { }

	[Address(RVA = "0x1763788", Offset = "0x1763788", Length = "0x24")]
	[Token(Token = "0x6000D72")]
	public override void set_Method(string value) { }

	[Address(RVA = "0x17638A8", Offset = "0x17638A8", Length = "0x24")]
	[Token(Token = "0x6000D7A")]
	public override void set_Proxy(IWebProxy value) { }

	[Address(RVA = "0x17638F0", Offset = "0x17638F0", Length = "0x24")]
	[Token(Token = "0x6000D7C")]
	public override void set_Timeout(int value) { }

	[Address(RVA = "0x17636A0", Offset = "0x17636A0", Length = "0xC")]
	[Token(Token = "0x6000D6D")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

}

