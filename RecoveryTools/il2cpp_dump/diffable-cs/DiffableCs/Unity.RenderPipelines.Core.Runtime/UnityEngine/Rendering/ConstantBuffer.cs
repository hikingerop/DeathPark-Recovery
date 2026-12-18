namespace UnityEngine.Rendering;

[Token(Token = "0x200002A")]
public class ConstantBuffer
{
	[Token(Token = "0x40000AA")]
	private static List<ConstantBufferBase> m_RegisteredConstantBuffers; //Field offset: 0x0

	[Address(RVA = "0x18E2C40", Offset = "0x18E2C40", Length = "0x8C")]
	[Token(Token = "0x60003DC")]
	private static ConstantBuffer() { }

	[Address(RVA = "0x18E2C38", Offset = "0x18E2C38", Length = "0x8")]
	[Token(Token = "0x60003DB")]
	public ConstantBuffer() { }

	[Address(RVA = "0xF08CDC", Offset = "0xF08CDC", Length = "0x8C")]
	[Token(Token = "0x60003CE")]
	public static void Push(CommandBuffer cmd, in CBType data, ComputeShader cs, int shaderId) { }

	[Address(RVA = "0xF08BEC", Offset = "0xF08BEC", Length = "0x78")]
	[Token(Token = "0x60003CF")]
	public static void Push(in CBType data, ComputeShader cs, int shaderId) { }

	[Address(RVA = "0xF08D68", Offset = "0xF08D68", Length = "0x88")]
	[Token(Token = "0x60003D0")]
	public static void Push(CommandBuffer cmd, in CBType data, Material mat, int shaderId) { }

	[Address(RVA = "0xF08C64", Offset = "0xF08C64", Length = "0x78")]
	[Token(Token = "0x60003D1")]
	public static void Push(in CBType data, Material mat, int shaderId) { }

	[Address(RVA = "0xF08E60", Offset = "0xF08E60", Length = "0x7C")]
	[Token(Token = "0x60003CC")]
	public static void PushGlobal(CommandBuffer cmd, in CBType data, int shaderId) { }

	[Address(RVA = "0xF08DF0", Offset = "0xF08DF0", Length = "0x70")]
	[Token(Token = "0x60003CD")]
	public static void PushGlobal(in CBType data, int shaderId) { }

	[Address(RVA = "0x18E2BB8", Offset = "0x18E2BB8", Length = "0x80")]
	[Token(Token = "0x60003DA")]
	internal static void Register(ConstantBufferBase cb) { }

	[Address(RVA = "0x18E2950", Offset = "0x18E2950", Length = "0x268")]
	[Token(Token = "0x60003D9")]
	public static void ReleaseAll() { }

	[Address(RVA = "0xF08F84", Offset = "0xF08F84", Length = "0x64")]
	[Token(Token = "0x60003D6")]
	public static void Set(CommandBuffer cmd, ComputeShader cs, int shaderId) { }

	[Address(RVA = "0xF08EDC", Offset = "0xF08EDC", Length = "0x54")]
	[Token(Token = "0x60003D7")]
	public static void Set(ComputeShader cs, int shaderId) { }

	[Address(RVA = "0xF08F30", Offset = "0xF08F30", Length = "0x54")]
	[Token(Token = "0x60003D8")]
	public static void Set(Material mat, int shaderId) { }

	[Address(RVA = "0xF08FE8", Offset = "0xF08FE8", Length = "0x4C")]
	[Token(Token = "0x60003D5")]
	public static void SetGlobal(int shaderId) { }

	[Address(RVA = "0xF09034", Offset = "0xF09034", Length = "0x54")]
	[Token(Token = "0x60003D4")]
	public static void SetGlobal(CommandBuffer cmd, int shaderId) { }

	[Address(RVA = "0xF09088", Offset = "0xF09088", Length = "0x4C")]
	[Token(Token = "0x60003D3")]
	public static void UpdateData(in CBType data) { }

	[Address(RVA = "0xF090D4", Offset = "0xF090D4", Length = "0x54")]
	[Token(Token = "0x60003D2")]
	public static void UpdateData(CommandBuffer cmd, in CBType data) { }

}

