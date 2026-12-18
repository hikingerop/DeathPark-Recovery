namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandler.h")]
[Token(Token = "0x2000007")]
public class DownloadHandler : IDisposable
{
	[Token(Token = "0x2000008")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1D15154", Offset = "0x1D15154", Length = "0x14")]
		[Token(Token = "0x6000029")]
		public static IntPtr ConvertToNative(DownloadHandler handler) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000014")]
	[VisibleToOtherModules]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Token(Token = "0x17000002")]
	public string text
	{
		[Address(RVA = "0x1D14A98", Offset = "0x1D14A98", Length = "0xC")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1D149E4", Offset = "0x1D149E4", Length = "0x8")]
	[Token(Token = "0x6000014")]
	[VisibleToOtherModules]
	internal DownloadHandler() { }

	[Address(RVA = "0x1D14F1C", Offset = "0x1D14F1C", Length = "0x4")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001F")]
	protected override void CompleteContent() { }

	[Address(RVA = "0x1D150EC", Offset = "0x1D150EC", Length = "0x68")]
	[Token(Token = "0x6000025")]
	internal static void CreateNativeArrayForNativeData(ref NativeArray<Byte>& data, Byte* bytes, int length) { }

	[Address(RVA = "0x1D14A78", Offset = "0x1D14A78", Length = "0x20")]
	[Token(Token = "0x6000016")]
	public override void Dispose() { }

	[Address(RVA = "0x1D150A8", Offset = "0x1D150A8", Length = "0x44")]
	[Token(Token = "0x6000024")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UnityWebRequestAudioModule", "UnityEngine.UnityWebRequestTextureModule"})]
	internal static void DisposeNativeArray(ref NativeArray<Byte>& data) { }

	[Address(RVA = "0x1D149EC", Offset = "0x1D149EC", Length = "0x8C")]
	[Token(Token = "0x6000015")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1D14A98", Offset = "0x1D14A98", Length = "0xC")]
	[Token(Token = "0x6000017")]
	public string get_text() { }

	[Address(RVA = "0xF13008", Offset = "0xF13008", Length = "0x158")]
	[Token(Token = "0x6000021")]
	protected static T GetCheckedDownloader(UnityWebRequest www) { }

	[Address(RVA = "0x1D14DC0", Offset = "0x1D14DC0", Length = "0x100")]
	[Token(Token = "0x600001B")]
	private string GetContentType() { }

	[Address(RVA = "0x1D14EC0", Offset = "0x1D14EC0", Length = "0x44")]
	[Token(Token = "0x6000027")]
	private static void GetContentType_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1D14AA4", Offset = "0x1D14AA4", Length = "0xC")]
	[Token(Token = "0x6000018")]
	protected override NativeArray<Byte> GetNativeData() { }

	[Address(RVA = "0x1D14F20", Offset = "0x1D14F20", Length = "0x8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000020")]
	protected override float GetProgress() { }

	[Address(RVA = "0x1D14AB0", Offset = "0x1D14AB0", Length = "0xC0")]
	[Token(Token = "0x6000019")]
	protected override string GetText() { }

	[Address(RVA = "0x1D14B70", Offset = "0x1D14B70", Length = "0x250")]
	[Token(Token = "0x600001A")]
	private Encoding GetTextEncoder() { }

	[Address(RVA = "0x1D14F28", Offset = "0x1D14F28", Length = "0x50")]
	[NativeThrows]
	[Token(Token = "0x6000022")]
	[VisibleToOtherModules]
	internal static Byte* InternalGetByteArray(DownloadHandler dh, out int length) { }

	[Address(RVA = "0x1D14F78", Offset = "0x1D14F78", Length = "0x44")]
	[Token(Token = "0x6000028")]
	private static Byte* InternalGetByteArray_Injected(IntPtr dh, out int length) { }

	[Address(RVA = "0x1D14FBC", Offset = "0x1D14FBC", Length = "0xEC")]
	[Token(Token = "0x6000023")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UnityWebRequestAudioModule", "UnityEngine.UnityWebRequestTextureModule"})]
	internal static NativeArray<Byte> InternalGetNativeArray(DownloadHandler dh, ref NativeArray<Byte>& nativeArray) { }

	[Address(RVA = "0x1D14F18", Offset = "0x1D14F18", Length = "0x4")]
	[Obsolete("Use ReceiveContentLengthHeader")]
	[Token(Token = "0x600001E")]
	protected override void ReceiveContentLength(int contentLength) { }

	[Address(RVA = "0x1D14F0C", Offset = "0x1D14F0C", Length = "0xC")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001D")]
	protected override void ReceiveContentLengthHeader(ulong contentLength) { }

	[Address(RVA = "0x1D14F04", Offset = "0x1D14F04", Length = "0x8")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001C")]
	protected override bool ReceiveData(Byte[] data, int dataLength) { }

	[Address(RVA = "0x1D14958", Offset = "0x1D14958", Length = "0x50")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000013")]
	private void ReleaseFromScripting() { }

	[Address(RVA = "0x1D149A8", Offset = "0x1D149A8", Length = "0x3C")]
	[Token(Token = "0x6000026")]
	private static void ReleaseFromScripting_Injected(IntPtr _unity_self) { }

}

