namespace UnityEngine.Networking;

[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandlerBuffer.h")]
[Token(Token = "0x2000009")]
public sealed class DownloadHandlerBuffer : DownloadHandler
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000015")]
	private NativeArray<Byte> m_NativeData; //Field offset: 0x18

	[Address(RVA = "0x1D151E8", Offset = "0x1D151E8", Length = "0x4C")]
	[Token(Token = "0x600002C")]
	public DownloadHandlerBuffer() { }

	[Address(RVA = "0x1D15168", Offset = "0x1D15168", Length = "0x3C")]
	[Token(Token = "0x600002A")]
	private static IntPtr Create(DownloadHandlerBuffer obj) { }

	[Address(RVA = "0x1D1523C", Offset = "0x1D1523C", Length = "0x58")]
	[Token(Token = "0x600002E")]
	public virtual void Dispose() { }

	[Address(RVA = "0x1D15234", Offset = "0x1D15234", Length = "0x8")]
	[Token(Token = "0x600002D")]
	protected virtual NativeArray<Byte> GetNativeData() { }

	[Address(RVA = "0x1D151A4", Offset = "0x1D151A4", Length = "0x44")]
	[Token(Token = "0x600002B")]
	private void InternalCreateBuffer() { }

}

