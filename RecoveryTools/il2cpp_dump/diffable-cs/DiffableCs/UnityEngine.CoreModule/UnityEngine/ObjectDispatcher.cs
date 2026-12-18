namespace UnityEngine;

[NativeHeader("Runtime/Misc/ObjectDispatcher.h")]
[RequiredByNativeCode]
[StaticAccessor("GetObjectDispatcher()", StaticAccessorType::Dot (0))]
[Token(Token = "0x2000131")]
internal sealed class ObjectDispatcher
{
	[CompilerGenerated]
	[Token(Token = "0x2000132")]
	private sealed class <>c
	{
		[Token(Token = "0x4000563")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1A27D98", Offset = "0x1A27D98", Length = "0x5C")]
		[Token(Token = "0x600090B")]
		private static <>c() { }

		[Address(RVA = "0x1A27DF4", Offset = "0x1A27DF4", Length = "0x8")]
		[Token(Token = "0x600090C")]
		public <>c() { }

		[Address(RVA = "0x1A27DFC", Offset = "0x1A27DFC", Length = "0xCC")]
		[Token(Token = "0x600090D")]
		internal void <.cctor>b__64_0(Object[] changed, IntPtr changedID, IntPtr destroyedID, int changedCount, int destroyedCount, Action<TypeDispatchData> callback) { }

		[Address(RVA = "0x1A27EC8", Offset = "0x1A27EC8", Length = "0x1B0")]
		[Token(Token = "0x600090E")]
		internal void <.cctor>b__64_1(IntPtr transformed, IntPtr parents, IntPtr localToWorldMatrices, IntPtr positions, IntPtr rotations, IntPtr scales, int count, Action<TransformDispatchData> callback) { }

	}

	[Token(Token = "0x4000561")]
	private static Action<Object[], IntPtr, IntPtr, Int32, Int32, Action`1<TypeDispatchData>> s_TypeDispatch; //Field offset: 0x0
	[Token(Token = "0x4000562")]
	private static Action<IntPtr, IntPtr, IntPtr, IntPtr, IntPtr, IntPtr, Int32, Action`1<TransformDispatchData>> s_TransformDispatch; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000560")]
	private IntPtr m_Ptr; //Field offset: 0x10

	[Address(RVA = "0x1A27C70", Offset = "0x1A27C70", Length = "0x128")]
	[Token(Token = "0x600090A")]
	private static ObjectDispatcher() { }

}

