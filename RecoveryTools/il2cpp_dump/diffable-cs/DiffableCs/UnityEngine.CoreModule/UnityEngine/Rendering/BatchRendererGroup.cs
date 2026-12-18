namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Math/Matrix4x4.h")]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000354")]
public class BatchRendererGroup
{
	[Token(Token = "0x2000356")]
	internal sealed class OnFinishedCulling : MulticastDelegate
	{

		[Address(RVA = "0x1A6AFFC", Offset = "0x1A6AFFC", Length = "0x8C")]
		[Token(Token = "0x6001274")]
		public OnFinishedCulling(object object, IntPtr method) { }

		[Address(RVA = "0x1A6B088", Offset = "0x1A6B088", Length = "0x14")]
		[Token(Token = "0x6001275")]
		public override void Invoke(IntPtr customCullingResult) { }

	}

	[Token(Token = "0x2000355")]
	internal sealed class OnPerformCulling : MulticastDelegate
	{

		[Address(RVA = "0x1A6AE80", Offset = "0x1A6AE80", Length = "0x104")]
		[Token(Token = "0x6001272")]
		public OnPerformCulling(object object, IntPtr method) { }

		[Address(RVA = "0x1A6AF84", Offset = "0x1A6AF84", Length = "0x78")]
		[Token(Token = "0x6001273")]
		public override JobHandle Invoke(BatchRendererGroup rendererGroup, BatchCullingContext cullingContext, BatchCullingOutput cullingOutput, IntPtr userContext) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ADC")]
	private IntPtr m_GroupHandle; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000ADD")]
	private OnPerformCulling m_PerformCulling; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000ADE")]
	private OnFinishedCulling m_FinishedCulling; //Field offset: 0x20

	[Address(RVA = "0x1A6ADB8", Offset = "0x1A6ADB8", Length = "0xC8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001271")]
	private static void InvokeOnFinishedCulling(BatchRendererGroup group, IntPtr customCullingResult) { }

	[Address(RVA = "0x1A6AB68", Offset = "0x1A6AB68", Length = "0x250")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001270")]
	private static void InvokeOnPerformCulling(BatchRendererGroup group, ref BatchRendererCullingOutput context, ref LODParameters lodParameters, IntPtr userContext) { }

}

