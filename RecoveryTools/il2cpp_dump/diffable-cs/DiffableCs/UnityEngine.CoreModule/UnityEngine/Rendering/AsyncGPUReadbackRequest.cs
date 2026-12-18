namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/Texture.h")]
[NativeHeader("Runtime/Shaders/ComputeShader.h")]
[NativeHeader("Runtime/Graphics/AsyncGPUReadbackManaged.h")]
[Token(Token = "0x20002C5")]
[UsedByNativeCode]
public struct AsyncGPUReadbackRequest
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400075D")]
	internal IntPtr m_Ptr; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400075E")]
	internal int m_Version; //Field offset: 0x8

	[Token(Token = "0x17000269")]
	public bool done
	{
		[Address(RVA = "0x1A4CF98", Offset = "0x1A4CF98", Length = "0x3C")]
		[Token(Token = "0x6000EC0")]
		 get { } //Length: 60
	}

	[Token(Token = "0x1700026A")]
	public bool hasError
	{
		[Address(RVA = "0x1A4D010", Offset = "0x1A4D010", Length = "0x3C")]
		[Token(Token = "0x6000EC1")]
		 get { } //Length: 60
	}

	[Token(Token = "0x1700026B")]
	public int layerCount
	{
		[Address(RVA = "0x1A4D088", Offset = "0x1A4D088", Length = "0x3C")]
		[Token(Token = "0x6000EC2")]
		 get { } //Length: 60
	}

	[Token(Token = "0x1700026C")]
	public int layerDataSize
	{
		[Address(RVA = "0x1A4D100", Offset = "0x1A4D100", Length = "0x3C")]
		[Token(Token = "0x6000EC3")]
		 get { } //Length: 60
	}

	[Address(RVA = "0x1A4CF98", Offset = "0x1A4CF98", Length = "0x3C")]
	[Token(Token = "0x6000EC0")]
	public bool get_done() { }

	[Address(RVA = "0x1A4D010", Offset = "0x1A4D010", Length = "0x3C")]
	[Token(Token = "0x6000EC1")]
	public bool get_hasError() { }

	[Address(RVA = "0x1A4D088", Offset = "0x1A4D088", Length = "0x3C")]
	[Token(Token = "0x6000EC2")]
	public int get_layerCount() { }

	[Address(RVA = "0x1A4D100", Offset = "0x1A4D100", Length = "0x3C")]
	[Token(Token = "0x6000EC3")]
	public int get_layerDataSize() { }

	[Address(RVA = "0xF0112C", Offset = "0xF0112C", Length = "0x194")]
	[Token(Token = "0x6000EBF")]
	public NativeArray<T> GetData(int layer = 0) { }

	[Address(RVA = "0x1A4D1BC", Offset = "0x1A4D1BC", Length = "0x44")]
	[Token(Token = "0x6000EC9")]
	private IntPtr GetDataRaw(int layer) { }

	[Address(RVA = "0x1A4D0C4", Offset = "0x1A4D0C4", Length = "0x3C")]
	[Token(Token = "0x6000EC6")]
	private int GetLayerCount() { }

	[Address(RVA = "0x1A4D13C", Offset = "0x1A4D13C", Length = "0x3C")]
	[Token(Token = "0x6000EC7")]
	private int GetLayerDataSize() { }

	[Address(RVA = "0x1A4D04C", Offset = "0x1A4D04C", Length = "0x3C")]
	[Token(Token = "0x6000EC5")]
	private bool HasError() { }

	[Address(RVA = "0x1A4D200", Offset = "0x1A4D200", Length = "0x3C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000ECA")]
	private static void InvokeCallback(Action<AsyncGPUReadbackRequest> callback, AsyncGPUReadbackRequest obj) { }

	[Address(RVA = "0x1A4CFD4", Offset = "0x1A4CFD4", Length = "0x3C")]
	[Token(Token = "0x6000EC4")]
	private bool IsDone() { }

	[Address(RVA = "0x1A4D178", Offset = "0x1A4D178", Length = "0x44")]
	[Token(Token = "0x6000EC8")]
	internal void SetScriptingCallback(Action<AsyncGPUReadbackRequest> callback) { }

	[Address(RVA = "0x1A4CF5C", Offset = "0x1A4CF5C", Length = "0x3C")]
	[Token(Token = "0x6000EBE")]
	public void WaitForCompletion() { }

}

