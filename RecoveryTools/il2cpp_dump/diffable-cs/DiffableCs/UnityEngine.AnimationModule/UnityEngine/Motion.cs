namespace UnityEngine;

[NativeHeader("Modules/Animation/Motion.h")]
[Token(Token = "0x200001A")]
public class Motion : object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000062")]
	private readonly bool <isAnimatorMotion>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000012")]
	public bool isLooping
	{
		[Address(RVA = "0x19E5E54", Offset = "0x19E5E54", Length = "0x78")]
		[NativeMethod("IsLooping")]
		[Token(Token = "0x600006E")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x19E3E48", Offset = "0x19E3E48", Length = "0x58")]
	[Token(Token = "0x600006D")]
	protected Motion() { }

	[Address(RVA = "0x19E5E54", Offset = "0x19E5E54", Length = "0x78")]
	[NativeMethod("IsLooping")]
	[Token(Token = "0x600006E")]
	public bool get_isLooping() { }

	[Address(RVA = "0x19E5ECC", Offset = "0x19E5ECC", Length = "0x3C")]
	[Token(Token = "0x600006F")]
	private static bool get_isLooping_Injected(IntPtr _unity_self) { }

}

