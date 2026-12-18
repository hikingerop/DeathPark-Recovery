namespace UnityEngine.UIElements;

[Token(Token = "0x200050A")]
internal static class WorldSpaceDataStore
{
	[Token(Token = "0x4001090")]
	private static Dictionary<UInt32, WorldSpaceData> m_WorldSpaceData; //Field offset: 0x0

	[Address(RVA = "0x1BC296C", Offset = "0x1BC296C", Length = "0x8C")]
	[Token(Token = "0x600243C")]
	private static WorldSpaceDataStore() { }

	[Address(RVA = "0x1BC28B0", Offset = "0x1BC28B0", Length = "0xBC")]
	[Token(Token = "0x600243B")]
	public static WorldSpaceData GetWorldSpaceData(VisualElement ve) { }

	[Address(RVA = "0x1BC27F8", Offset = "0x1BC27F8", Length = "0xB8")]
	[Token(Token = "0x600243A")]
	public static void SetWorldSpaceData(VisualElement ve, WorldSpaceData data) { }

}

