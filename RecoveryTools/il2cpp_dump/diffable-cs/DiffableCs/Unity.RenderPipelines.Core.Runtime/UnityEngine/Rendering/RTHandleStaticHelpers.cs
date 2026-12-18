namespace UnityEngine.Rendering;

[Token(Token = "0x2000192")]
public struct RTHandleStaticHelpers
{
	[Token(Token = "0x40007B7")]
	public static RTHandle s_RTHandleWrapper; //Field offset: 0x0

	[Address(RVA = "0x19336F4", Offset = "0x19336F4", Length = "0xC4")]
	[Token(Token = "0x6000B18")]
	public static void SetRTHandleStaticWrapper(RenderTargetIdentifier rtId) { }

	[Address(RVA = "0x19391D0", Offset = "0x19391D0", Length = "0x30")]
	[Token(Token = "0x6000B19")]
	public static void SetRTHandleUserManagedWrapper(ref RTHandle rtWrapper, RenderTargetIdentifier rtId) { }

}

