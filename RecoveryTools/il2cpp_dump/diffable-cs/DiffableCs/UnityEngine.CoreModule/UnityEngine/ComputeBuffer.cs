namespace UnityEngine;

[NativeClass("GraphicsBuffer")]
[NativeHeader("Runtime/Shaders/GraphicsBuffer.h")]
[NativeHeader("Runtime/Export/Graphics/GraphicsBuffer.bindings.h")]
[Token(Token = "0x20001A6")]
[UsedByNativeCode]
public sealed class ComputeBuffer : IDisposable
{
	[Token(Token = "0x20001A7")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A3A74C", Offset = "0x1A3A74C", Length = "0x14")]
		[Token(Token = "0x6000B67")]
		public static IntPtr ConvertToNative(ComputeBuffer computeBuffer) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000620")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Token(Token = "0x170001CD")]
	public int count
	{
		[Address(RVA = "0x1A3A298", Offset = "0x1A3A298", Length = "0x4C")]
		[Token(Token = "0x6000B5C")]
		 get { } //Length: 76
	}

	[Token(Token = "0x170001CE")]
	public int stride
	{
		[Address(RVA = "0x1A3A3A4", Offset = "0x1A3A3A4", Length = "0x4C")]
		[Token(Token = "0x6000B5D")]
		 get { } //Length: 76
	}

	[Address(RVA = "0x1A3A080", Offset = "0x1A3A080", Length = "0xC")]
	[Token(Token = "0x6000B58")]
	public ComputeBuffer(int count, int stride) { }

	[Address(RVA = "0x1A3A264", Offset = "0x1A3A264", Length = "0x8")]
	[Token(Token = "0x6000B59")]
	public ComputeBuffer(int count, int stride, ComputeBufferType type) { }

	[Address(RVA = "0x1A3A08C", Offset = "0x1A3A08C", Length = "0x1D8")]
	[Token(Token = "0x6000B5A")]
	private ComputeBuffer(int count, int stride, ComputeBufferType type, ComputeBufferMode usage, int stackDepth) { }

	[Address(RVA = "0x1A39FA0", Offset = "0x1A39FA0", Length = "0x48")]
	[FreeFunction("GraphicsBuffer_Bindings::DestroyComputeBuffer")]
	[Token(Token = "0x6000B57")]
	private static void DestroyBuffer(ComputeBuffer buf) { }

	[Address(RVA = "0x1A3A044", Offset = "0x1A3A044", Length = "0x3C")]
	[Token(Token = "0x6000B62")]
	private static void DestroyBuffer_Injected(IntPtr buf) { }

	[Address(RVA = "0x1A39F3C", Offset = "0x1A39F3C", Length = "0x64")]
	[Token(Token = "0x6000B54")]
	public override void Dispose() { }

	[Address(RVA = "0x1A39E7C", Offset = "0x1A39E7C", Length = "0xC0")]
	[Token(Token = "0x6000B55")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1A39DF4", Offset = "0x1A39DF4", Length = "0x88")]
	[Token(Token = "0x6000B53")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A3A298", Offset = "0x1A3A298", Length = "0x4C")]
	[Token(Token = "0x6000B5C")]
	public int get_count() { }

	[Address(RVA = "0x1A3A368", Offset = "0x1A3A368", Length = "0x3C")]
	[Token(Token = "0x6000B63")]
	private static int get_count_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A3A3A4", Offset = "0x1A3A3A4", Length = "0x4C")]
	[Token(Token = "0x6000B5D")]
	public int get_stride() { }

	[Address(RVA = "0x1A3A3F0", Offset = "0x1A3A3F0", Length = "0x3C")]
	[Token(Token = "0x6000B64")]
	private static int get_stride_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A39FE8", Offset = "0x1A39FE8", Length = "0x5C")]
	[FreeFunction("GraphicsBuffer_Bindings::InitComputeBuffer")]
	[Token(Token = "0x6000B56")]
	private static IntPtr InitBuffer(int count, int stride, ComputeBufferType type, ComputeBufferMode usage) { }

	[Address(RVA = "0x1A3A55C", Offset = "0x1A3A55C", Length = "0x84")]
	[FreeFunction(Name = "GraphicsBuffer_Bindings::InternalSetData", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000B61")]
	private void InternalSetData(Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A3A6D8", Offset = "0x1A3A6D8", Length = "0x74")]
	[Token(Token = "0x6000B66")]
	private static void InternalSetData_Injected(IntPtr _unity_self, Array data, int managedBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A3A5E0", Offset = "0x1A3A5E0", Length = "0x84")]
	[FreeFunction(Name = "GraphicsBuffer_Bindings::InternalSetNativeData", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x6000B60")]
	private void InternalSetNativeData(IntPtr data, int nativeBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A3A664", Offset = "0x1A3A664", Length = "0x74")]
	[Token(Token = "0x6000B65")]
	private static void InternalSetNativeData_Injected(IntPtr _unity_self, IntPtr data, int nativeBufferStartIndex, int computeBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A3A294", Offset = "0x1A3A294", Length = "0x4")]
	[Token(Token = "0x6000B5B")]
	public void Release() { }

	[Address(RVA = "0x1A3A42C", Offset = "0x1A3A42C", Length = "0x130")]
	[Token(Token = "0x6000B5E")]
	public void SetData(Array data) { }

	[Address(RVA = "0xF08568", Offset = "0xF08568", Length = "0x160")]
	[Token(Token = "0x6000B5F")]
	public void SetData(NativeArray<T> data, int nativeBufferStartIndex, int computeBufferStartIndex, int count) { }

}

