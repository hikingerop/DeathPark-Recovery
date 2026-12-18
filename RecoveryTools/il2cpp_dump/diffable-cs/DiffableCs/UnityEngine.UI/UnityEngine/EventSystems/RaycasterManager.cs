namespace UnityEngine.EventSystems;

[Token(Token = "0x20000C3")]
public static class RaycasterManager
{
	[Token(Token = "0x4000345")]
	private static readonly List<BaseRaycaster> s_Raycasters; //Field offset: 0x0

	[Address(RVA = "0x1D0E334", Offset = "0x1D0E334", Length = "0x8C")]
	[Token(Token = "0x6000745")]
	private static RaycasterManager() { }

	[Address(RVA = "0x1D0E13C", Offset = "0x1D0E13C", Length = "0xD0")]
	[Token(Token = "0x6000742")]
	internal static void AddRaycaster(BaseRaycaster baseRaycaster) { }

	[Address(RVA = "0x1D0E20C", Offset = "0x1D0E20C", Length = "0x58")]
	[Token(Token = "0x6000743")]
	public static List<BaseRaycaster> GetRaycasters() { }

	[Address(RVA = "0x1D0E264", Offset = "0x1D0E264", Length = "0xD0")]
	[Token(Token = "0x6000744")]
	internal static void RemoveRaycasters(BaseRaycaster baseRaycaster) { }

}

