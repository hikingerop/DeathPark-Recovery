namespace UnityEngine;

[NativeHeader("Runtime/Shaders/GraphicsBuffer.h")]
[NativeHeader("Runtime/Export/Graphics/GraphicsBuffer.bindings.h")]
[Token(Token = "0x20000D5")]
[UsedByNativeCode]
public sealed class GraphicsBuffer : IDisposable
{
	[Token(Token = "0x20000D8")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A0CB78", Offset = "0x1A0CB78", Length = "0x14")]
		[Token(Token = "0x60004FB")]
		public static IntPtr ConvertToNative(GraphicsBuffer graphicsBuffer) { }

	}

	[Flags]
	[Token(Token = "0x20000D6")]
	internal enum Target
	{
		Vertex = 1,
		Index = 2,
		CopySource = 4,
		CopyDestination = 8,
		Structured = 16,
		Raw = 32,
		Append = 64,
		Counter = 128,
		IndirectArguments = 256,
		Constant = 512,
	}

	[Flags]
	[Token(Token = "0x20000D7")]
	internal enum UsageFlags
	{
		None = 0,
		LockBufferForWrite = 1,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400025D")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Token(Token = "0x170000E6")]
	public int count
	{
		[Address(RVA = "0x1A0C5A4", Offset = "0x1A0C5A4", Length = "0x50")]
		[Token(Token = "0x60004E6")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170000E9")]
	public string name
	{
		[Address(RVA = "0x1A0C9A0", Offset = "0x1A0C9A0", Length = "0x4")]
		[Token(Token = "0x60004F0")]
		 set { } //Length: 4
	}

	[Token(Token = "0x170000E7")]
	public int stride
	{
		[Address(RVA = "0x1A0C630", Offset = "0x1A0C630", Length = "0x50")]
		[Token(Token = "0x60004E7")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170000E8")]
	public UsageFlags usageFlags
	{
		[Address(RVA = "0x1A0C748", Offset = "0x1A0C748", Length = "0x4")]
		[Token(Token = "0x60004E9")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x1A0C13C", Offset = "0x1A0C13C", Length = "0x4C")]
	[Token(Token = "0x60004E0")]
	public GraphicsBuffer(Target target, int count, int stride) { }

	[Address(RVA = "0x1A0C480", Offset = "0x1A0C480", Length = "0x4C")]
	[Token(Token = "0x60004E1")]
	public GraphicsBuffer(Target target, UsageFlags usageFlags, int count, int stride) { }

	[Address(RVA = "0x1A0C848", Offset = "0x1A0C848", Length = "0x68")]
	[Token(Token = "0x60004EC")]
	private Void* BeginBufferWrite(int offset = 0, int size = 0) { }

	[Address(RVA = "0x1A0C8B0", Offset = "0x1A0C8B0", Length = "0x54")]
	[Token(Token = "0x60004F8")]
	private static Void* BeginBufferWrite_Injected(IntPtr _unity_self, int offset, int size) { }

	[Address(RVA = "0x1A0C044", Offset = "0x1A0C044", Length = "0x48")]
	[FreeFunction("GraphicsBuffer_Bindings::DestroyBuffer")]
	[Token(Token = "0x60004DF")]
	private static void DestroyBuffer(GraphicsBuffer buf) { }

	[Address(RVA = "0x1A0C100", Offset = "0x1A0C100", Length = "0x3C")]
	[Token(Token = "0x60004F2")]
	private static void DestroyBuffer_Injected(IntPtr buf) { }

	[Address(RVA = "0x1A0BFE0", Offset = "0x1A0BFE0", Length = "0x64")]
	[Token(Token = "0x60004DA")]
	public override void Dispose() { }

	[Address(RVA = "0x1A0BF20", Offset = "0x1A0BF20", Length = "0xC0")]
	[Token(Token = "0x60004DB")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1A0C904", Offset = "0x1A0C904", Length = "0x58")]
	[Token(Token = "0x60004EE")]
	private void EndBufferWrite(int bytesWritten = 0) { }

	[Address(RVA = "0x1A0C95C", Offset = "0x1A0C95C", Length = "0x44")]
	[Token(Token = "0x60004F9")]
	private static void EndBufferWrite_Injected(IntPtr _unity_self, int bytesWritten) { }

	[Address(RVA = "0x1A0BE98", Offset = "0x1A0BE98", Length = "0x88")]
	[Token(Token = "0x60004D9")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A0C5A4", Offset = "0x1A0C5A4", Length = "0x50")]
	[Token(Token = "0x60004E6")]
	public int get_count() { }

	[Address(RVA = "0x1A0C5F4", Offset = "0x1A0C5F4", Length = "0x3C")]
	[Token(Token = "0x60004F4")]
	private static int get_count_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0C630", Offset = "0x1A0C630", Length = "0x50")]
	[Token(Token = "0x60004E7")]
	public int get_stride() { }

	[Address(RVA = "0x1A0C680", Offset = "0x1A0C680", Length = "0x3C")]
	[Token(Token = "0x60004F5")]
	private static int get_stride_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0C748", Offset = "0x1A0C748", Length = "0x4")]
	[Token(Token = "0x60004E9")]
	public UsageFlags get_usageFlags() { }

	[Address(RVA = "0x1A0C6BC", Offset = "0x1A0C6BC", Length = "0x50")]
	[FreeFunction(Name = "GraphicsBuffer_Bindings::GetUsageFlags", HasExplicitThis = True)]
	[Token(Token = "0x60004E8")]
	private UsageFlags GetUsageFlags() { }

	[Address(RVA = "0x1A0C70C", Offset = "0x1A0C70C", Length = "0x3C")]
	[Token(Token = "0x60004F6")]
	private static UsageFlags GetUsageFlags_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A0C0A4", Offset = "0x1A0C0A4", Length = "0x5C")]
	[FreeFunction("GraphicsBuffer_Bindings::InitBuffer")]
	[Token(Token = "0x60004DE")]
	private static IntPtr InitBuffer(Target target, UsageFlags usageFlags, int count, int stride) { }

	[Address(RVA = "0x1A0C188", Offset = "0x1A0C188", Length = "0x2F8")]
	[Token(Token = "0x60004E2")]
	private void InternalInitialization(Target target, UsageFlags usageFlags, int count, int stride) { }

	[Address(RVA = "0x1A0C74C", Offset = "0x1A0C74C", Length = "0x88")]
	[FreeFunction(Name = "GraphicsBuffer_Bindings::InternalSetNativeData", HasExplicitThis = True, ThrowsException = True)]
	[Token(Token = "0x60004EB")]
	private void InternalSetNativeData(IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A0C7D4", Offset = "0x1A0C7D4", Length = "0x74")]
	[Token(Token = "0x60004F7")]
	private static void InternalSetNativeData_Injected(IntPtr _unity_self, IntPtr data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count, int elemSize) { }

	[Address(RVA = "0x1A0C554", Offset = "0x1A0C554", Length = "0x50")]
	[Token(Token = "0x60004E5")]
	public bool IsValid() { }

	[Address(RVA = "0x1A0C4D0", Offset = "0x1A0C4D0", Length = "0x48")]
	[FreeFunction("GraphicsBuffer_Bindings::IsValidBuffer")]
	[Token(Token = "0x60004E4")]
	private static bool IsValidBuffer(GraphicsBuffer buf) { }

	[Address(RVA = "0x1A0C518", Offset = "0x1A0C518", Length = "0x3C")]
	[Token(Token = "0x60004F3")]
	private static bool IsValidBuffer_Injected(IntPtr buf) { }

	[Address(RVA = "0x1A0C098", Offset = "0x1A0C098", Length = "0xC")]
	[Token(Token = "0x60004DD")]
	private static bool IsVertexIndexOrCopyOnly(Target target) { }

	[Address(RVA = "0xF26BE0", Offset = "0xF26BE0", Length = "0x2BC")]
	[Token(Token = "0x60004ED")]
	public NativeArray<T> LockBufferForWrite(int bufferStartIndex, int count) { }

	[Address(RVA = "0x1A0C4CC", Offset = "0x1A0C4CC", Length = "0x4")]
	[Token(Token = "0x60004E3")]
	public void Release() { }

	[Address(RVA = "0x1A0C08C", Offset = "0x1A0C08C", Length = "0xC")]
	[Token(Token = "0x60004DC")]
	private static bool RequiresCompute(Target target) { }

	[Address(RVA = "0x1A0C9A0", Offset = "0x1A0C9A0", Length = "0x4")]
	[Token(Token = "0x60004F0")]
	public void set_name(string value) { }

	[Address(RVA = "0xF26E9C", Offset = "0xF26E9C", Length = "0x150")]
	[Token(Token = "0x60004EA")]
	public void SetData(NativeArray<T> data, int nativeBufferStartIndex, int graphicsBufferStartIndex, int count) { }

	[Address(RVA = "0x1A0C9A4", Offset = "0x1A0C9A4", Length = "0x190")]
	[FreeFunction(Name = "GraphicsBuffer_Bindings::SetName", HasExplicitThis = True)]
	[Token(Token = "0x60004F1")]
	private void SetName(string name) { }

	[Address(RVA = "0x1A0CB34", Offset = "0x1A0CB34", Length = "0x44")]
	[Token(Token = "0x60004FA")]
	private static void SetName_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name) { }

	[Address(RVA = "0xF26FEC", Offset = "0xF26FEC", Length = "0xD0")]
	[Token(Token = "0x60004EF")]
	public void UnlockBufferAfterWrite(int countWritten) { }

}

