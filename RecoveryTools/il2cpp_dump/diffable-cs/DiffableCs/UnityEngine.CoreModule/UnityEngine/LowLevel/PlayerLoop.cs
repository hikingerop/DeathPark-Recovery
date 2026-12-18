namespace UnityEngine.LowLevel;

[MovedFrom("UnityEngine.Experimental.LowLevel")]
[Token(Token = "0x20001FD")]
public class PlayerLoop
{

	[Address(RVA = "0x1A46BC0", Offset = "0x1A46BC0", Length = "0x70")]
	[Token(Token = "0x6000D7A")]
	public static PlayerLoopSystem GetCurrentPlayerLoop() { }

	[Address(RVA = "0x1A46C30", Offset = "0x1A46C30", Length = "0x28")]
	[NativeMethod(IsFreeFunction = True)]
	[Token(Token = "0x6000D7E")]
	private static PlayerLoopSystemInternal[] GetCurrentPlayerLoopInternal() { }

	[Address(RVA = "0x1A46C58", Offset = "0x1A46C58", Length = "0x190")]
	[Token(Token = "0x6000D7D")]
	private static PlayerLoopSystem InternalToPlayerLoopSystem(PlayerLoopSystemInternal[] internalSys, ref int offset) { }

	[Address(RVA = "0x1A46ED4", Offset = "0x1A46ED4", Length = "0x150")]
	[Token(Token = "0x6000D7C")]
	private static int PlayerLoopSystemToInternal(PlayerLoopSystem sys, ref List<PlayerLoopSystemInternal>& internalSys) { }

	[Address(RVA = "0x1A46DE8", Offset = "0x1A46DE8", Length = "0xEC")]
	[Token(Token = "0x6000D7B")]
	public static void SetPlayerLoop(PlayerLoopSystem loop) { }

	[Address(RVA = "0x1A47024", Offset = "0x1A47024", Length = "0x3C")]
	[NativeMethod(IsFreeFunction = True)]
	[Token(Token = "0x6000D7F")]
	private static void SetPlayerLoopInternal(PlayerLoopSystemInternal[] loop) { }

}

