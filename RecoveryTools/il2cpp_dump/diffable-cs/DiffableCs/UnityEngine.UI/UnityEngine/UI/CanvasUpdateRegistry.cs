namespace UnityEngine.UI;

[Token(Token = "0x200000A")]
public class CanvasUpdateRegistry
{
	[Token(Token = "0x400001D")]
	private static CanvasUpdateRegistry s_Instance; //Field offset: 0x0
	[Token(Token = "0x4000021")]
	private const string m_CullingUpdateProfilerString = "ClipperRegistry.Cull"; //Field offset: 0x0
	[Token(Token = "0x4000024")]
	private static readonly Comparison<ICanvasElement> s_SortLayoutFunction; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001E")]
	private bool m_PerformingLayoutUpdate; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x400001F")]
	private bool m_PerformingGraphicUpdate; //Field offset: 0x11
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000020")]
	private String[] m_CanvasUpdateProfilerStrings; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000022")]
	private readonly IndexedSet<ICanvasElement> m_LayoutRebuildQueue; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000023")]
	private readonly IndexedSet<ICanvasElement> m_GraphicRebuildQueue; //Field offset: 0x28

	[Token(Token = "0x1700000A")]
	public static CanvasUpdateRegistry instance
	{
		[Address(RVA = "0x1B0BA18", Offset = "0x1B0BA18", Length = "0xA0")]
		[Token(Token = "0x6000022")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x1B0D20C", Offset = "0x1B0D20C", Length = "0x94")]
	[Token(Token = "0x6000036")]
	private static CanvasUpdateRegistry() { }

	[Address(RVA = "0x1B0B844", Offset = "0x1B0B844", Length = "0x1D4")]
	[Token(Token = "0x6000021")]
	protected CanvasUpdateRegistry() { }

	[Address(RVA = "0x1B0BB88", Offset = "0x1B0BB88", Length = "0x2D8")]
	[Token(Token = "0x6000024")]
	private void CleanInvalidItems() { }

	[Address(RVA = "0x1B0CE1C", Offset = "0x1B0CE1C", Length = "0x70")]
	[Token(Token = "0x600002F")]
	public static void DisableCanvasElementForRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0BA18", Offset = "0x1B0BA18", Length = "0xA0")]
	[Token(Token = "0x6000022")]
	public static CanvasUpdateRegistry get_instance() { }

	[Address(RVA = "0x1B0CFF0", Offset = "0x1B0CFF0", Length = "0x164")]
	[Token(Token = "0x6000033")]
	private void InternalDisableCanvasElementForGraphicRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0CE8C", Offset = "0x1B0CE8C", Length = "0x164")]
	[Token(Token = "0x6000032")]
	private void InternalDisableCanvasElementForLayoutRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0C9B4", Offset = "0x1B0C9B4", Length = "0xD0")]
	[Token(Token = "0x600002D")]
	private bool InternalRegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0C85C", Offset = "0x1B0C85C", Length = "0x98")]
	[Token(Token = "0x600002A")]
	private bool InternalRegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0CCB8", Offset = "0x1B0CCB8", Length = "0x164")]
	[Token(Token = "0x6000031")]
	private void InternalUnRegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0CB54", Offset = "0x1B0CB54", Length = "0x164")]
	[Token(Token = "0x6000030")]
	private void InternalUnRegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0D1B0", Offset = "0x1B0D1B0", Length = "0x5C")]
	[Token(Token = "0x6000035")]
	public static bool IsRebuildingGraphics() { }

	[Address(RVA = "0x1B0D154", Offset = "0x1B0D154", Length = "0x5C")]
	[Token(Token = "0x6000034")]
	public static bool IsRebuildingLayout() { }

	[Address(RVA = "0x1B0BAB8", Offset = "0x1B0BAB8", Length = "0xD0")]
	[Token(Token = "0x6000023")]
	private bool ObjectValidForUpdate(ICanvasElement element) { }

	[Address(RVA = "0x1B0C5E8", Offset = "0x1B0C5E8", Length = "0xBC")]
	[Token(Token = "0x6000026")]
	private static int ParentCount(Transform child) { }

	[Address(RVA = "0x1B0BE60", Offset = "0x1B0BE60", Length = "0x604")]
	[Token(Token = "0x6000025")]
	private void PerformUpdate() { }

	[Address(RVA = "0x1B0C954", Offset = "0x1B0C954", Length = "0x60")]
	[Token(Token = "0x600002B")]
	public static void RegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0C7FC", Offset = "0x1B0C7FC", Length = "0x60")]
	[Token(Token = "0x6000028")]
	public static void RegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0C6A4", Offset = "0x1B0C6A4", Length = "0x158")]
	[Token(Token = "0x6000027")]
	private static int SortLayoutList(ICanvasElement x, ICanvasElement y) { }

	[Address(RVA = "0x1B0CA84", Offset = "0x1B0CA84", Length = "0x60")]
	[Token(Token = "0x600002C")]
	public static bool TryRegisterCanvasElementForGraphicRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0C8F4", Offset = "0x1B0C8F4", Length = "0x60")]
	[Token(Token = "0x6000029")]
	public static bool TryRegisterCanvasElementForLayoutRebuild(ICanvasElement element) { }

	[Address(RVA = "0x1B0CAE4", Offset = "0x1B0CAE4", Length = "0x70")]
	[Token(Token = "0x600002E")]
	public static void UnRegisterCanvasElementForRebuild(ICanvasElement element) { }

}

