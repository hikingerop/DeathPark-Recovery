namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequestTexture/Public/DownloadHandlerTexture.h")]
[Token(Token = "0x2000004")]
public sealed class DownloadHandlerTexture : DownloadHandler
{
	[Token(Token = "0x2000005")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1D17514", Offset = "0x1D17514", Length = "0x14")]
		[Token(Token = "0x600000E")]
		public static IntPtr ConvertToNative(DownloadHandlerTexture handler) { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000008")]
	private NativeArray<Byte> m_NativeData; //Field offset: 0x18

	[Token(Token = "0x17000003")]
	public Texture2D texture
	{
		[Address(RVA = "0x1D173F8", Offset = "0x1D173F8", Length = "0x4")]
		[Token(Token = "0x6000009")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x1D17358", Offset = "0x1D17358", Length = "0x70")]
	[Token(Token = "0x6000006")]
	public DownloadHandlerTexture(bool readable) { }

	[Address(RVA = "0x1D17280", Offset = "0x1D17280", Length = "0x48")]
	[Token(Token = "0x6000004")]
	private static IntPtr Create(DownloadHandlerTexture obj, DownloadedTextureParams parameters) { }

	[Address(RVA = "0x1D172C8", Offset = "0x1D172C8", Length = "0x44")]
	[Token(Token = "0x600000C")]
	private static IntPtr Create_Injected(DownloadHandlerTexture obj, in DownloadedTextureParams parameters) { }

	[Address(RVA = "0x1D173D4", Offset = "0x1D173D4", Length = "0x24")]
	[Token(Token = "0x6000008")]
	public virtual void Dispose() { }

	[Address(RVA = "0x1D173F8", Offset = "0x1D173F8", Length = "0x4")]
	[Token(Token = "0x6000009")]
	public Texture2D get_texture() { }

	[Address(RVA = "0x1D174C0", Offset = "0x1D174C0", Length = "0x54")]
	[Token(Token = "0x600000B")]
	public static Texture2D GetContent(UnityWebRequest www) { }

	[Address(RVA = "0x1D173C8", Offset = "0x1D173C8", Length = "0xC")]
	[Token(Token = "0x6000007")]
	protected virtual NativeArray<Byte> GetNativeData() { }

	[Address(RVA = "0x1D1730C", Offset = "0x1D1730C", Length = "0x4C")]
	[Token(Token = "0x6000005")]
	private void InternalCreateTexture(DownloadedTextureParams parameters) { }

	[Address(RVA = "0x1D173FC", Offset = "0x1D173FC", Length = "0x88")]
	[NativeThrows]
	[Token(Token = "0x600000A")]
	private Texture2D InternalGetTextureNative() { }

	[Address(RVA = "0x1D17484", Offset = "0x1D17484", Length = "0x3C")]
	[Token(Token = "0x600000D")]
	private static IntPtr InternalGetTextureNative_Injected(IntPtr _unity_self) { }

}

