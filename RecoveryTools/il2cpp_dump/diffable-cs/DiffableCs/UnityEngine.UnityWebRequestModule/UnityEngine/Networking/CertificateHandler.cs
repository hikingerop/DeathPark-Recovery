namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/CertificateHandler/CertificateHandlerScript.h")]
[Token(Token = "0x2000005")]
public class CertificateHandler
{
	[Token(Token = "0x2000006")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1D14944", Offset = "0x1D14944", Length = "0x14")]
		[Token(Token = "0x6000012")]
		public static IntPtr ConvertToNative(CertificateHandler handler) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000013")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1D14924", Offset = "0x1D14924", Length = "0x20")]
	[Token(Token = "0x6000010")]
	public override void Dispose() { }

	[Address(RVA = "0x1D14884", Offset = "0x1D14884", Length = "0x50")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x600000D")]
	private void ReleaseFromScripting() { }

	[Address(RVA = "0x1D148D4", Offset = "0x1D148D4", Length = "0x3C")]
	[Token(Token = "0x6000011")]
	private static void ReleaseFromScripting_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1D14910", Offset = "0x1D14910", Length = "0x8")]
	[Token(Token = "0x600000E")]
	protected override bool ValidateCertificate(Byte[] certificateData) { }

	[Address(RVA = "0x1D14918", Offset = "0x1D14918", Length = "0xC")]
	[RequiredByNativeCode]
	[Token(Token = "0x600000F")]
	internal bool ValidateCertificateNative(Byte[] certificateData) { }

}

