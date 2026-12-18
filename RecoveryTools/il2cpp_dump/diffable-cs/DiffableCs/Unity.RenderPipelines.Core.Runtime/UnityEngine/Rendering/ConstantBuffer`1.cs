namespace UnityEngine.Rendering;

[Token(Token = "0x200002C")]
public class ConstantBuffer : ConstantBufferBase
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000AB")]
	private HashSet<Int32> m_GlobalBindings; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000AC")]
	private CBType[] m_Data; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000AD")]
	private ComputeBuffer m_GPUConstantBuffer; //Field offset: 0x0

	[Address(RVA = "0xFB65A0", Offset = "0xFB65A0", Length = "0x10C")]
	[Token(Token = "0x60003DF")]
	public ConstantBuffer`1() { }

	[Address(RVA = "0xFB6A4C", Offset = "0xFB6A4C", Length = "0x3C")]
	[Token(Token = "0x60003E8")]
	public void PushGlobal(CommandBuffer cmd, in CBType data, int shaderId) { }

	[Address(RVA = "0xFB6A88", Offset = "0xFB6A88", Length = "0x34")]
	[Token(Token = "0x60003E9")]
	public void PushGlobal(in CBType data, int shaderId) { }

	[Address(RVA = "0xFB6ABC", Offset = "0xFB6ABC", Length = "0x20C")]
	[Token(Token = "0x60003EA")]
	public virtual void Release() { }

	[Address(RVA = "0xFB68FC", Offset = "0xFB68FC", Length = "0x60")]
	[Token(Token = "0x60003E4")]
	public void Set(CommandBuffer cmd, ComputeShader cs, int shaderId) { }

	[Address(RVA = "0xFB695C", Offset = "0xFB695C", Length = "0x50")]
	[Token(Token = "0x60003E5")]
	public void Set(ComputeShader cs, int shaderId) { }

	[Address(RVA = "0xFB69AC", Offset = "0xFB69AC", Length = "0x50")]
	[Token(Token = "0x60003E6")]
	public void Set(Material mat, int shaderId) { }

	[Address(RVA = "0xFB69FC", Offset = "0xFB69FC", Length = "0x50")]
	[Token(Token = "0x60003E7")]
	public void Set(MaterialPropertyBlock mpb, int shaderId) { }

	[Address(RVA = "0xFB67C8", Offset = "0xFB67C8", Length = "0xA0")]
	[Token(Token = "0x60003E2")]
	public void SetGlobal(CommandBuffer cmd, int shaderId) { }

	[Address(RVA = "0xFB6868", Offset = "0xFB6868", Length = "0x94")]
	[Token(Token = "0x60003E3")]
	public void SetGlobal(int shaderId) { }

	[Address(RVA = "0xFB66AC", Offset = "0xFB66AC", Length = "0x94")]
	[Token(Token = "0x60003E0")]
	public void UpdateData(CommandBuffer cmd, in CBType data) { }

	[Address(RVA = "0xFB6740", Offset = "0xFB6740", Length = "0x88")]
	[Token(Token = "0x60003E1")]
	public void UpdateData(in CBType data) { }

}

