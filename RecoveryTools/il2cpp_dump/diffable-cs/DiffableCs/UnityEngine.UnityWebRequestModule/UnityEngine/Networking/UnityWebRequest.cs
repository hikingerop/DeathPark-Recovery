namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UnityWebRequest.h")]
[Token(Token = "0x200000C")]
public class UnityWebRequest : IDisposable
{
	[Token(Token = "0x2000010")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1D16E9C", Offset = "0x1D16E9C", Length = "0x14")]
		[Token(Token = "0x6000073")]
		public static IntPtr ConvertToNative(UnityWebRequest unityWebRequest) { }

	}

	[Token(Token = "0x200000F")]
	internal enum Result
	{
		InProgress = 0,
		Success = 1,
		ConnectionError = 2,
		ProtocolError = 3,
		DataProcessingError = 4,
	}

	[Token(Token = "0x200000E")]
	public enum UnityWebRequestError
	{
		OK = 0,
		OKCached = 1,
		Unknown = 2,
		SDKError = 3,
		UnsupportedProtocol = 4,
		MalformattedUrl = 5,
		CannotResolveProxy = 6,
		CannotResolveHost = 7,
		CannotConnectToHost = 8,
		AccessDenied = 9,
		GenericHttpError = 10,
		WriteError = 11,
		ReadError = 12,
		OutOfMemory = 13,
		Timeout = 14,
		HTTPPostError = 15,
		SSLCannotConnect = 16,
		Aborted = 17,
		TooManyRedirects = 18,
		ReceivedNoData = 19,
		SSLNotSupported = 20,
		FailedToSendData = 21,
		FailedToReceiveData = 22,
		SSLCertificateError = 23,
		SSLCipherNotAvailable = 24,
		SSLCACertError = 25,
		UnrecognizedContentEncoding = 26,
		LoginFailed = 27,
		SSLShutdownFailed = 28,
		RedirectLimitInvalid = 29,
		InvalidRedirect = 30,
		CannotModifyRequest = 31,
		HeaderNameContainsInvalidCharacters = 32,
		HeaderValueContainsInvalidCharacters = 33,
		CannotOverrideSystemHeaders = 34,
		AlreadySent = 35,
		InvalidMethod = 36,
		NotImplemented = 37,
		NoInternetConnection = 38,
		DataProcessingError = 39,
		InsecureConnectionNotAllowed = 40,
	}

	[Token(Token = "0x200000D")]
	public enum UnityWebRequestMethod
	{
		Get = 0,
		Post = 1,
		Put = 2,
		Head = 3,
		Custom = 4,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000017")]
	internal IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000018")]
	internal DownloadHandler m_DownloadHandler; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000019")]
	internal UploadHandler m_UploadHandler; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400001A")]
	internal CertificateHandler m_CertificateHandler; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400001B")]
	internal Uri m_Uri; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400001C")]
	private bool <disposeCertificateHandlerOnDispose>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x400001D")]
	private bool <disposeDownloadHandlerOnDispose>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x400001E")]
	private bool <disposeUploadHandlerOnDispose>k__BackingField; //Field offset: 0x3A

	[Token(Token = "0x17000012")]
	public CertificateHandler certificateHandler
	{
		[Address(RVA = "0x1D15CB0", Offset = "0x1D15CB0", Length = "0x8")]
		[Token(Token = "0x6000061")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	public bool disposeCertificateHandlerOnDispose
	{
		[Address(RVA = "0x1D15528", Offset = "0x1D15528", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000035")]
		 get { } //Length: 8
		[Address(RVA = "0x1D15530", Offset = "0x1D15530", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000036")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000005")]
	public bool disposeDownloadHandlerOnDispose
	{
		[Address(RVA = "0x1D15538", Offset = "0x1D15538", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000037")]
		 get { } //Length: 8
		[Address(RVA = "0x1D15540", Offset = "0x1D15540", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000038")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	public bool disposeUploadHandlerOnDispose
	{
		[Address(RVA = "0x1D15548", Offset = "0x1D15548", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000039")]
		 get { } //Length: 8
		[Address(RVA = "0x1D15550", Offset = "0x1D15550", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600003A")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000011")]
	public DownloadHandler downloadHandler
	{
		[Address(RVA = "0x1D15CA0", Offset = "0x1D15CA0", Length = "0x8")]
		[Token(Token = "0x600005F")]
		 get { } //Length: 8
		[Address(RVA = "0x1D159C0", Offset = "0x1D159C0", Length = "0xC0")]
		[Token(Token = "0x6000060")]
		 set { } //Length: 192
	}

	[Token(Token = "0x17000008")]
	public string error
	{
		[Address(RVA = "0x1D16280", Offset = "0x1D16280", Length = "0xC0")]
		[Token(Token = "0x600004D")]
		 get { } //Length: 192
	}

	[Token(Token = "0x1700000C")]
	public bool isDone
	{
		[Address(RVA = "0x1D1683C", Offset = "0x1D1683C", Length = "0x18")]
		[Token(Token = "0x6000055")]
		 get { } //Length: 24
	}

	[Obsolete("UnityWebRequest.isHttpError is deprecated. Use (UnityWebRequest.result == UnityWebRequest.Result.ProtocolError) instead.", False)]
	[Token(Token = "0x1700000E")]
	public bool isHttpError
	{
		[Address(RVA = "0x1D1686C", Offset = "0x1D1686C", Length = "0x18")]
		[Token(Token = "0x6000057")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700000B")]
	public bool isModifiable
	{
		[Address(RVA = "0x1D15F08", Offset = "0x1D15F08", Length = "0x50")]
		[NativeMethod("IsModifiable")]
		[Token(Token = "0x6000054")]
		 get { } //Length: 80
	}

	[Obsolete("UnityWebRequest.isNetworkError is deprecated. Use (UnityWebRequest.result == UnityWebRequest.Result.ConnectionError) instead.", False)]
	[Token(Token = "0x1700000D")]
	public bool isNetworkError
	{
		[Address(RVA = "0x1D16854", Offset = "0x1D16854", Length = "0x18")]
		[Token(Token = "0x6000056")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000007")]
	public string method
	{
		[Address(RVA = "0x1D15798", Offset = "0x1D15798", Length = "0x188")]
		[Token(Token = "0x600004B")]
		 set { } //Length: 392
	}

	[Token(Token = "0x1700000A")]
	public long responseCode
	{
		[Address(RVA = "0x1D16390", Offset = "0x1D16390", Length = "0x50")]
		[Token(Token = "0x6000053")]
		 get { } //Length: 80
	}

	[Token(Token = "0x1700000F")]
	public Result result
	{
		[Address(RVA = "0x1D16340", Offset = "0x1D16340", Length = "0x50")]
		[NativeMethod("GetResult")]
		[Token(Token = "0x6000058")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000010")]
	public UploadHandler uploadHandler
	{
		[Address(RVA = "0x1D15CA8", Offset = "0x1D15CA8", Length = "0x8")]
		[Token(Token = "0x600005C")]
		 get { } //Length: 8
		[Address(RVA = "0x1D15A80", Offset = "0x1D15A80", Length = "0xC0")]
		[Token(Token = "0x600005D")]
		 set { } //Length: 192
	}

	[Token(Token = "0x17000009")]
	public string url
	{
		[Address(RVA = "0x1D163E0", Offset = "0x1D163E0", Length = "0x4")]
		[Token(Token = "0x600004E")]
		 get { } //Length: 4
		[Address(RVA = "0x1D15710", Offset = "0x1D15710", Length = "0x88")]
		[Token(Token = "0x600004F")]
		 set { } //Length: 136
	}

	[Address(RVA = "0x1D15920", Offset = "0x1D15920", Length = "0xA0")]
	[Token(Token = "0x6000040")]
	public UnityWebRequest(string url, string method, DownloadHandler downloadHandler, UploadHandler uploadHandler) { }

	[Address(RVA = "0x1D15698", Offset = "0x1D15698", Length = "0x78")]
	[Token(Token = "0x600003F")]
	public UnityWebRequest(string url, string method) { }

	[Address(RVA = "0x1D15634", Offset = "0x1D15634", Length = "0x50")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000046")]
	public void Abort() { }

	[Address(RVA = "0x1D15D74", Offset = "0x1D15D74", Length = "0x3C")]
	[Token(Token = "0x6000067")]
	private static void Abort_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1D15CB8", Offset = "0x1D15CB8", Length = "0x64")]
	[NativeThrows]
	[Token(Token = "0x6000044")]
	internal UnityWebRequestAsyncOperation BeginWebRequest() { }

	[Address(RVA = "0x1D15D1C", Offset = "0x1D15D1C", Length = "0x3C")]
	[Token(Token = "0x6000066")]
	private static IntPtr BeginWebRequest_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1D15558", Offset = "0x1D15558", Length = "0x28")]
	[NativeThrows]
	[Token(Token = "0x600003B")]
	internal static IntPtr Create() { }

	[Address(RVA = "0x1D15C38", Offset = "0x1D15C38", Length = "0x68")]
	[Token(Token = "0x6000042")]
	public override void Dispose() { }

	[Address(RVA = "0x1D15BCC", Offset = "0x1D15BCC", Length = "0x6C")]
	[Token(Token = "0x6000043")]
	private void DisposeHandlers() { }

	[Address(RVA = "0x1D15B40", Offset = "0x1D15B40", Length = "0x8C")]
	[Token(Token = "0x6000041")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1D16DF8", Offset = "0x1D16DF8", Length = "0xA4")]
	[Token(Token = "0x6000062")]
	public static UnityWebRequest Get(string uri) { }

	[Address(RVA = "0x1D15CB0", Offset = "0x1D15CB0", Length = "0x8")]
	[Token(Token = "0x6000061")]
	public CertificateHandler get_certificateHandler() { }

	[Address(RVA = "0x1D15528", Offset = "0x1D15528", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000035")]
	public bool get_disposeCertificateHandlerOnDispose() { }

	[Address(RVA = "0x1D15538", Offset = "0x1D15538", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000037")]
	public bool get_disposeDownloadHandlerOnDispose() { }

	[Address(RVA = "0x1D15548", Offset = "0x1D15548", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000039")]
	public bool get_disposeUploadHandlerOnDispose() { }

	[Address(RVA = "0x1D15CA0", Offset = "0x1D15CA0", Length = "0x8")]
	[Token(Token = "0x600005F")]
	public DownloadHandler get_downloadHandler() { }

	[Address(RVA = "0x1D16280", Offset = "0x1D16280", Length = "0xC0")]
	[Token(Token = "0x600004D")]
	public string get_error() { }

	[Address(RVA = "0x1D1683C", Offset = "0x1D1683C", Length = "0x18")]
	[Token(Token = "0x6000055")]
	public bool get_isDone() { }

	[Address(RVA = "0x1D1686C", Offset = "0x1D1686C", Length = "0x18")]
	[Token(Token = "0x6000057")]
	public bool get_isHttpError() { }

	[Address(RVA = "0x1D15F08", Offset = "0x1D15F08", Length = "0x50")]
	[NativeMethod("IsModifiable")]
	[Token(Token = "0x6000054")]
	public bool get_isModifiable() { }

	[Address(RVA = "0x1D16800", Offset = "0x1D16800", Length = "0x3C")]
	[Token(Token = "0x600006E")]
	private static bool get_isModifiable_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1D16854", Offset = "0x1D16854", Length = "0x18")]
	[Token(Token = "0x6000056")]
	public bool get_isNetworkError() { }

	[Address(RVA = "0x1D16390", Offset = "0x1D16390", Length = "0x50")]
	[Token(Token = "0x6000053")]
	public long get_responseCode() { }

	[Address(RVA = "0x1D167C4", Offset = "0x1D167C4", Length = "0x3C")]
	[Token(Token = "0x600006D")]
	private static long get_responseCode_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1D16340", Offset = "0x1D16340", Length = "0x50")]
	[NativeMethod("GetResult")]
	[Token(Token = "0x6000058")]
	public Result get_result() { }

	[Address(RVA = "0x1D16884", Offset = "0x1D16884", Length = "0x3C")]
	[Token(Token = "0x600006F")]
	private static Result get_result_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1D15CA8", Offset = "0x1D15CA8", Length = "0x8")]
	[Token(Token = "0x600005C")]
	public UploadHandler get_uploadHandler() { }

	[Address(RVA = "0x1D163E0", Offset = "0x1D163E0", Length = "0x4")]
	[Token(Token = "0x600004E")]
	public string get_url() { }

	[Address(RVA = "0x1D161F4", Offset = "0x1D161F4", Length = "0x50")]
	[Token(Token = "0x600004C")]
	private UnityWebRequestError GetError() { }

	[Address(RVA = "0x1D16244", Offset = "0x1D16244", Length = "0x3C")]
	[Token(Token = "0x600006A")]
	private static UnityWebRequestError GetError_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1D15418", Offset = "0x1D15418", Length = "0xCC")]
	[Token(Token = "0x6000034")]
	[VisibleToOtherModules]
	internal static string GetHTTPStatusString(long responseCode) { }

	[Address(RVA = "0x1D154E4", Offset = "0x1D154E4", Length = "0x44")]
	[Token(Token = "0x6000064")]
	private static void GetHTTPStatusString_Injected(long responseCode, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1D163E4", Offset = "0x1D163E4", Length = "0x100")]
	[Token(Token = "0x6000050")]
	private string GetUrl() { }

	[Address(RVA = "0x1D165A0", Offset = "0x1D165A0", Length = "0x44")]
	[Token(Token = "0x600006B")]
	private static void GetUrl_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1D15308", Offset = "0x1D15308", Length = "0xCC")]
	[NativeConditional("ENABLE_UNITYWEBREQUEST")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000033")]
	private static string GetWebErrorString(UnityWebRequestError err) { }

	[Address(RVA = "0x1D153D4", Offset = "0x1D153D4", Length = "0x44")]
	[Token(Token = "0x6000063")]
	private static void GetWebErrorString_Injected(UnityWebRequestError err, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1D1560C", Offset = "0x1D1560C", Length = "0x28")]
	[Token(Token = "0x600003D")]
	internal void InternalDestroy() { }

	[Address(RVA = "0x1D16138", Offset = "0x1D16138", Length = "0xBC")]
	[Token(Token = "0x600004A")]
	internal void InternalSetCustomMethod(string customMethodName) { }

	[Address(RVA = "0x1D15684", Offset = "0x1D15684", Length = "0x14")]
	[Token(Token = "0x600003E")]
	private void InternalSetDefaults() { }

	[Address(RVA = "0x1D15E4C", Offset = "0x1D15E4C", Length = "0xBC")]
	[Token(Token = "0x6000048")]
	internal void InternalSetMethod(UnityWebRequestMethod methodType) { }

	[Address(RVA = "0x1D168C0", Offset = "0x1D168C0", Length = "0x26C")]
	[NativeMethod("SetRequestHeader")]
	[Token(Token = "0x6000059")]
	internal UnityWebRequestError InternalSetRequestHeader(string name, string value) { }

	[Address(RVA = "0x1D16B2C", Offset = "0x1D16B2C", Length = "0x54")]
	[Token(Token = "0x6000070")]
	private static UnityWebRequestError InternalSetRequestHeader_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name, ref ManagedSpanWrapper value) { }

	[Address(RVA = "0x1D164E4", Offset = "0x1D164E4", Length = "0xBC")]
	[Token(Token = "0x6000052")]
	private void InternalSetUrl(string url) { }

	[Address(RVA = "0x1D15580", Offset = "0x1D15580", Length = "0x50")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x600003C")]
	private void Release() { }

	[Address(RVA = "0x1D155D0", Offset = "0x1D155D0", Length = "0x3C")]
	[Token(Token = "0x6000065")]
	private static void Release_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1D15D58", Offset = "0x1D15D58", Length = "0x1C")]
	[Token(Token = "0x6000045")]
	public UnityWebRequestAsyncOperation SendWebRequest() { }

	[Address(RVA = "0x1D15530", Offset = "0x1D15530", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000036")]
	public void set_disposeCertificateHandlerOnDispose(bool value) { }

	[Address(RVA = "0x1D15540", Offset = "0x1D15540", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000038")]
	public void set_disposeDownloadHandlerOnDispose(bool value) { }

	[Address(RVA = "0x1D15550", Offset = "0x1D15550", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600003A")]
	public void set_disposeUploadHandlerOnDispose(bool value) { }

	[Address(RVA = "0x1D159C0", Offset = "0x1D159C0", Length = "0xC0")]
	[Token(Token = "0x6000060")]
	public void set_downloadHandler(DownloadHandler value) { }

	[Address(RVA = "0x1D15798", Offset = "0x1D15798", Length = "0x188")]
	[Token(Token = "0x600004B")]
	public void set_method(string value) { }

	[Address(RVA = "0x1D15A80", Offset = "0x1D15A80", Length = "0xC0")]
	[Token(Token = "0x600005D")]
	public void set_uploadHandler(UploadHandler value) { }

	[Address(RVA = "0x1D15710", Offset = "0x1D15710", Length = "0x88")]
	[Token(Token = "0x600004F")]
	public void set_url(string value) { }

	[Address(RVA = "0x1D15F58", Offset = "0x1D15F58", Length = "0x19C")]
	[Token(Token = "0x6000049")]
	private UnityWebRequestError SetCustomMethod(string customMethodName) { }

	[Address(RVA = "0x1D160F4", Offset = "0x1D160F4", Length = "0x44")]
	[Token(Token = "0x6000069")]
	private static UnityWebRequestError SetCustomMethod_Injected(IntPtr _unity_self, ref ManagedSpanWrapper customMethodName) { }

	[Address(RVA = "0x1D16D54", Offset = "0x1D16D54", Length = "0x60")]
	[Token(Token = "0x600005E")]
	private UnityWebRequestError SetDownloadHandler(DownloadHandler dh) { }

	[Address(RVA = "0x1D16DB4", Offset = "0x1D16DB4", Length = "0x44")]
	[Token(Token = "0x6000072")]
	private static UnityWebRequestError SetDownloadHandler_Injected(IntPtr _unity_self, IntPtr dh) { }

	[Address(RVA = "0x1D15DB0", Offset = "0x1D15DB0", Length = "0x58")]
	[Token(Token = "0x6000047")]
	private UnityWebRequestError SetMethod(UnityWebRequestMethod methodType) { }

	[Address(RVA = "0x1D15E08", Offset = "0x1D15E08", Length = "0x44")]
	[Token(Token = "0x6000068")]
	private static UnityWebRequestError SetMethod_Injected(IntPtr _unity_self, UnityWebRequestMethod methodType) { }

	[Address(RVA = "0x1D16B80", Offset = "0x1D16B80", Length = "0x130")]
	[Token(Token = "0x600005A")]
	public void SetRequestHeader(string name, string value) { }

	[Address(RVA = "0x1D16CB0", Offset = "0x1D16CB0", Length = "0x60")]
	[Token(Token = "0x600005B")]
	private UnityWebRequestError SetUploadHandler(UploadHandler uh) { }

	[Address(RVA = "0x1D16D10", Offset = "0x1D16D10", Length = "0x44")]
	[Token(Token = "0x6000071")]
	private static UnityWebRequestError SetUploadHandler_Injected(IntPtr _unity_self, IntPtr uh) { }

	[Address(RVA = "0x1D165E4", Offset = "0x1D165E4", Length = "0x19C")]
	[Token(Token = "0x6000051")]
	private UnityWebRequestError SetUrl(string url) { }

	[Address(RVA = "0x1D16780", Offset = "0x1D16780", Length = "0x44")]
	[Token(Token = "0x600006C")]
	private static UnityWebRequestError SetUrl_Injected(IntPtr _unity_self, ref ManagedSpanWrapper url) { }

}

