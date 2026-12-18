namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/Director/AnimationPlayableOutput.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationPlayableOutput.bindings.h")]
[NativeHeader("Modules/Animation/Animator.h")]
[NativeHeader("Runtime/Director/Core/HPlayableGraph.h")]
[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationPlayableOutputBindings", StaticAccessorType::DoubleColon (2))]
[Token(Token = "0x2000028")]
public struct AnimationPlayableOutput : IPlayableOutput
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400006D")]
	private PlayableOutputHandle m_Handle; //Field offset: 0x0

	[Token(Token = "0x17000013")]
	public static AnimationPlayableOutput Null
	{
		[Address(RVA = "0x19E82E4", Offset = "0x19E82E4", Length = "0x7C")]
		[Token(Token = "0x60000B4")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x19E8360", Offset = "0x19E8360", Length = "0xF0")]
	[Token(Token = "0x60000B3")]
	internal AnimationPlayableOutput(PlayableOutputHandle handle) { }

	[Address(RVA = "0x19E606C", Offset = "0x19E606C", Length = "0x60")]
	[Token(Token = "0x60000B2")]
	public static AnimationPlayableOutput Create(PlayableGraph graph, string name, Animator target) { }

	[Address(RVA = "0x19E82E4", Offset = "0x19E82E4", Length = "0x7C")]
	[Token(Token = "0x60000B4")]
	public static AnimationPlayableOutput get_Null() { }

	[Address(RVA = "0x19E8454", Offset = "0x19E8454", Length = "0xC")]
	[Token(Token = "0x60000B5")]
	public override PlayableOutputHandle GetHandle() { }

	[Address(RVA = "0x19E84E4", Offset = "0x19E84E4", Length = "0x4")]
	[Token(Token = "0x60000B8")]
	public Animator GetTarget() { }

	[Address(RVA = "0x19E84E8", Offset = "0x19E84E8", Length = "0x6C")]
	[NativeThrows]
	[Token(Token = "0x60000BA")]
	private static Animator InternalGetTarget(ref PlayableOutputHandle handle) { }

	[Address(RVA = "0x19E85E0", Offset = "0x19E85E0", Length = "0x3C")]
	[Token(Token = "0x60000BC")]
	private static IntPtr InternalGetTarget_Injected(ref PlayableOutputHandle handle) { }

	[Address(RVA = "0x19E8554", Offset = "0x19E8554", Length = "0x8C")]
	[NativeThrows]
	[Token(Token = "0x60000BB")]
	private static void InternalSetTarget(ref PlayableOutputHandle handle, Animator target) { }

	[Address(RVA = "0x19E861C", Offset = "0x19E861C", Length = "0x44")]
	[Token(Token = "0x60000BD")]
	private static void InternalSetTarget_Injected(ref PlayableOutputHandle handle, IntPtr target) { }

	[Address(RVA = "0x19E8460", Offset = "0x19E8460", Length = "0x84")]
	[Token(Token = "0x60000B7")]
	public static AnimationPlayableOutput op_Explicit(PlayableOutput output) { }

	[Address(RVA = "0x19E60CC", Offset = "0x19E60CC", Length = "0x30")]
	[Token(Token = "0x60000B6")]
	public static PlayableOutput op_Implicit(AnimationPlayableOutput output) { }

	[Address(RVA = "0x19E8450", Offset = "0x19E8450", Length = "0x4")]
	[Token(Token = "0x60000B9")]
	public void SetTarget(Animator value) { }

}

