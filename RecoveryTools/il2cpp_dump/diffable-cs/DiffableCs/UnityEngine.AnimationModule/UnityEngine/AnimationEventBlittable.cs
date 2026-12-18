namespace UnityEngine;

[RequiredByNativeCode]
[Token(Token = "0x2000008")]
internal struct AnimationEventBlittable : IDisposable
{
	[ThreadStatic]
	[Token(Token = "0x4000012")]
	private static GCHandlePool s_handlePool; //Field offset: 0x80000000
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000007")]
	internal float m_Time; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000008")]
	internal IntPtr m_FunctionName; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000009")]
	internal IntPtr m_StringParameter; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000A")]
	internal IntPtr m_ObjectReferenceParameter; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000B")]
	internal float m_FloatParameter; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400000C")]
	internal int m_IntParameter; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000D")]
	internal int m_MessageOptions; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400000E")]
	internal AnimationEventSource m_Source; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400000F")]
	internal IntPtr m_StateSender; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000010")]
	internal AnimatorStateInfo m_AnimatorStateInfo; //Field offset: 0x38
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000011")]
	internal AnimatorClipInfo m_AnimatorClipInfo; //Field offset: 0x5C

	[Address(RVA = "0x19E3BC4", Offset = "0x19E3BC4", Length = "0xFC")]
	[Token(Token = "0x600001C")]
	public override void Dispose() { }

	[Address(RVA = "0x19E38D4", Offset = "0x19E38D4", Length = "0x34")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001A")]
	internal static AnimationEvent PointerToAnimationEvent(IntPtr animationEventBlittable) { }

	[Address(RVA = "0x19E3908", Offset = "0x19E3908", Length = "0x258")]
	[Token(Token = "0x600001B")]
	internal static AnimationEvent ToAnimationEvent(AnimationEventBlittable animationEventBlittable) { }

}

