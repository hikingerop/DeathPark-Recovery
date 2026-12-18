namespace UnityEngine.LowLevel;

[MovedFrom("UnityEngine.Experimental.LowLevel")]
[Token(Token = "0x20001FB")]
public struct PlayerLoopSystem
{
	[Token(Token = "0x20001FC")]
	internal sealed class UpdateFunction : MulticastDelegate
	{

		[Address(RVA = "0x1A46B24", Offset = "0x1A46B24", Length = "0x88")]
		[Token(Token = "0x6000D78")]
		public UpdateFunction(object object, IntPtr method) { }

		[Address(RVA = "0x1A46BAC", Offset = "0x1A46BAC", Length = "0x14")]
		[Token(Token = "0x6000D79")]
		public override void Invoke() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006D7")]
	public Type type; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40006D8")]
	public PlayerLoopSystem[] subSystemList; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006D9")]
	public UpdateFunction updateDelegate; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006DA")]
	public IntPtr updateFunction; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006DB")]
	public IntPtr loopConditionFunction; //Field offset: 0x20

	[Address(RVA = "0x1A46B08", Offset = "0x1A46B08", Length = "0x1C")]
	[Token(Token = "0x6000D77")]
	public virtual string ToString() { }

}

