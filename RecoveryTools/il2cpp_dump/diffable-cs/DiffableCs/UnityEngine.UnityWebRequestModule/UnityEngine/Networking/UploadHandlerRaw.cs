namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandlerRaw.h")]
[Token(Token = "0x2000013")]
public sealed class UploadHandlerRaw : UploadHandler
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000056")]
	private NativeArray<Byte> m_Payload; //Field offset: 0x18

	[Address(RVA = "0x1D17058", Offset = "0x1D17058", Length = "0x8C")]
	[Token(Token = "0x600007B")]
	public UploadHandlerRaw(Byte[] data) { }

	[Address(RVA = "0x1D170E4", Offset = "0x1D170E4", Length = "0xF4")]
	[Token(Token = "0x600007C")]
	public UploadHandlerRaw(NativeArray<Byte> data, bool transferOwnership) { }

	[Address(RVA = "0x1D17004", Offset = "0x1D17004", Length = "0x54")]
	[Token(Token = "0x600007A")]
	private static IntPtr Create(UploadHandlerRaw self, Byte* data, int dataLength) { }

	[Address(RVA = "0x1D171D8", Offset = "0x1D171D8", Length = "0x74")]
	[Token(Token = "0x600007D")]
	public virtual void Dispose() { }

}

