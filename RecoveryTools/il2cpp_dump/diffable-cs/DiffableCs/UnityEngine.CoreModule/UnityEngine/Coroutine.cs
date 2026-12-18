namespace UnityEngine;

[NativeHeader("Runtime/Mono/Coroutine.h")]
[RequiredByNativeCode]
[Token(Token = "0x200016C")]
public sealed class Coroutine : YieldInstruction
{
	[Token(Token = "0x200016D")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A2F888", Offset = "0x1A2F888", Length = "0x14")]
		[Token(Token = "0x6000A17")]
		public static IntPtr ConvertToNative(Coroutine coroutine) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005C0")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1A2F794", Offset = "0x1A2F794", Length = "0x8")]
	[Token(Token = "0x6000A14")]
	private Coroutine() { }

	[Address(RVA = "0x1A2F79C", Offset = "0x1A2F79C", Length = "0xB0")]
	[Token(Token = "0x6000A15")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A2F84C", Offset = "0x1A2F84C", Length = "0x3C")]
	[FreeFunction("Coroutine::CleanupCoroutineGC", True)]
	[Token(Token = "0x6000A16")]
	private static void ReleaseCoroutine(IntPtr ptr) { }

}

