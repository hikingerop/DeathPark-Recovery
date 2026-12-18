namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandler.h")]
[Token(Token = "0x2000011")]
public class UploadHandler : IDisposable
{
	[Token(Token = "0x2000012")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1D16FF0", Offset = "0x1D16FF0", Length = "0x14")]
		[Token(Token = "0x6000079")]
		public static IntPtr ConvertToNative(UploadHandler uploadHandler) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000055")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1D16F3C", Offset = "0x1D16F3C", Length = "0x8")]
	[Token(Token = "0x6000075")]
	internal UploadHandler() { }

	[Address(RVA = "0x1D16FD0", Offset = "0x1D16FD0", Length = "0x20")]
	[Token(Token = "0x6000077")]
	public override void Dispose() { }

	[Address(RVA = "0x1D16F44", Offset = "0x1D16F44", Length = "0x8C")]
	[Token(Token = "0x6000076")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1D16EB0", Offset = "0x1D16EB0", Length = "0x50")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000074")]
	private void ReleaseFromScripting() { }

	[Address(RVA = "0x1D16F00", Offset = "0x1D16F00", Length = "0x3C")]
	[Token(Token = "0x6000078")]
	private static void ReleaseFromScripting_Injected(IntPtr _unity_self) { }

}

