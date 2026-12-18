namespace UnityEngine.Rendering;

[Token(Token = "0x20000D7")]
public sealed class ShaderDebugPrintManager
{
	[Token(Token = "0x20000D9")]
	private enum DebugValueType
	{
		TypeUint = 1,
		TypeInt = 2,
		TypeFloat = 3,
		TypeUint2 = 4,
		TypeInt2 = 5,
		TypeFloat2 = 6,
		TypeUint3 = 7,
		TypeInt3 = 8,
		TypeFloat3 = 9,
		TypeUint4 = 10,
		TypeInt4 = 11,
		TypeFloat4 = 12,
		TypeBool = 13,
	}

	[Token(Token = "0x20000D8")]
	private static class Profiling
	{
		[Token(Token = "0x40002A5")]
		public static readonly ProfilingSampler BufferReadComplete; //Field offset: 0x0

		[Address(RVA = "0x18FAD28", Offset = "0x18FAD28", Length = "0x8C")]
		[Token(Token = "0x6000725")]
		private static Profiling() { }

	}

	[Token(Token = "0x4000297")]
	private static readonly ShaderDebugPrintManager s_Instance; //Field offset: 0x0
	[Token(Token = "0x4000298")]
	private const int k_FramesInFlight = 4; //Field offset: 0x0
	[Token(Token = "0x4000299")]
	private const int k_MaxBufferElements = 16384; //Field offset: 0x0
	[Token(Token = "0x40002A4")]
	private const uint k_TypeHasTag = 128; //Field offset: 0x0
	[Token(Token = "0x40002A1")]
	private static readonly int m_ShaderPropertyIDInputMouse; //Field offset: 0x8
	[Token(Token = "0x40002A2")]
	private static readonly int m_ShaderPropertyIDInputFrame; //Field offset: 0xC
	[Token(Token = "0x40002A3")]
	private static readonly int m_shaderDebugOutputData; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400029A")]
	private List<GraphicsBuffer> m_OutputBuffers; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400029B")]
	private List<AsyncGPUReadbackRequest> m_ReadbackRequests; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400029C")]
	private Action<AsyncGPUReadbackRequest> m_BufferReadCompleteAction; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400029D")]
	private int m_FrameCounter; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400029E")]
	private bool m_FrameCleared; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400029F")]
	private string m_OutputLine; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002A0")]
	private Action<String> m_OutputAction; //Field offset: 0x38

	[Token(Token = "0x170000B9")]
	public static ShaderDebugPrintManager instance
	{
		[Address(RVA = "0x18F9958", Offset = "0x18F9958", Length = "0x58")]
		[Token(Token = "0x600071A")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170000BB")]
	public Action<String> outputAction
	{
		[Address(RVA = "0x18FABDC", Offset = "0x18FABDC", Length = "0x8")]
		[Token(Token = "0x6000722")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170000BA")]
	public string outputLine
	{
		[Address(RVA = "0x18FABD4", Offset = "0x18FABD4", Length = "0x8")]
		[Token(Token = "0x6000721")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x18FAC3C", Offset = "0x18FAC3C", Length = "0xEC")]
	[Token(Token = "0x6000724")]
	private static ShaderDebugPrintManager() { }

	[Address(RVA = "0x18F9730", Offset = "0x18F9730", Length = "0x228")]
	[Token(Token = "0x6000719")]
	private ShaderDebugPrintManager() { }

	[Address(RVA = "0x18F9CB4", Offset = "0x18F9CB4", Length = "0xD88")]
	[Token(Token = "0x600071E")]
	private void BufferReadComplete(AsyncGPUReadbackRequest request) { }

	[Address(RVA = "0x18F9BC4", Offset = "0x18F9BC4", Length = "0xF0")]
	[Token(Token = "0x600071D")]
	private void ClearShaderDebugPrintBuffer() { }

	[Address(RVA = "0x18F970C", Offset = "0x18F970C", Length = "0x24")]
	[Token(Token = "0x6000718")]
	private int DebugValueTypeToElemSize(DebugValueType type) { }

	[Address(RVA = "0x18FABE4", Offset = "0x18FABE4", Length = "0x58")]
	[Token(Token = "0x6000723")]
	public void DefaultOutput(string line) { }

	[Address(RVA = "0x18FAA3C", Offset = "0x18FAA3C", Length = "0xCC")]
	[Token(Token = "0x600071F")]
	public void EndFrame() { }

	[Address(RVA = "0x18F9958", Offset = "0x18F9958", Length = "0x58")]
	[Token(Token = "0x600071A")]
	public static ShaderDebugPrintManager get_instance() { }

	[Address(RVA = "0x18FABD4", Offset = "0x18FABD4", Length = "0x8")]
	[Token(Token = "0x6000721")]
	public string get_outputLine() { }

	[Address(RVA = "0x18FAB08", Offset = "0x18FAB08", Length = "0xCC")]
	[Token(Token = "0x6000720")]
	public void PrintImmediate() { }

	[Address(RVA = "0x18FABDC", Offset = "0x18FABDC", Length = "0x8")]
	[Token(Token = "0x6000722")]
	public void set_outputAction(Action<String> value) { }

	[Address(RVA = "0x18F9A78", Offset = "0x18F9A78", Length = "0x14C")]
	[Token(Token = "0x600071C")]
	public void SetShaderDebugPrintBindings(CommandBuffer cmd) { }

	[Address(RVA = "0x18F99B0", Offset = "0x18F99B0", Length = "0xC8")]
	[Token(Token = "0x600071B")]
	public void SetShaderDebugPrintInputConstants(CommandBuffer cmd, ShaderDebugPrintInput input) { }

}

