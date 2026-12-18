namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x2000588")]
internal class LayoutManager : IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x2000589")]
	private sealed class <>c
	{
		[Token(Token = "0x40013DC")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40013DD")]
		public static EventHandler <>9__7_0; //Field offset: 0x8

		[Address(RVA = "0x1BEF5B4", Offset = "0x1BEF5B4", Length = "0x5C")]
		[Token(Token = "0x6002711")]
		private static <>c() { }

		[Address(RVA = "0x1BEF610", Offset = "0x1BEF610", Length = "0x8")]
		[Token(Token = "0x6002712")]
		public <>c() { }

		[Address(RVA = "0x1BEF618", Offset = "0x1BEF618", Length = "0x74")]
		[Token(Token = "0x6002713")]
		internal void <Initialize>b__7_0(object _, EventArgs __) { }

	}

	[Token(Token = "0x40013CE")]
	private static bool s_Initialized; //Field offset: 0x0
	[Token(Token = "0x40013CF")]
	private static bool s_AppDomainUnloadRegistered; //Field offset: 0x1
	[Token(Token = "0x40013D0")]
	private static LayoutManager s_SharedInstance; //Field offset: 0x8
	[Token(Token = "0x40013D1")]
	private static readonly List<LayoutManager> s_Managers; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40013D2")]
	private readonly int m_Index; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40013D3")]
	private LayoutDataStore m_Nodes; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40013D4")]
	private LayoutDataStore m_Configs; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40013D5")]
	private readonly object m_SyncRoot; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40013D6")]
	private readonly Stack<LayoutHandle> m_NodesToFree; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40013D7")]
	private readonly LayoutHandle m_DefaultConfig; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40013D8")]
	private readonly ManagedObjectStore<LayoutMeasureFunction> m_ManagedMeasureFunctions; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40013D9")]
	private readonly ManagedObjectStore<LayoutBaselineFunction> m_ManagedBaselineFunctions; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40013DA")]
	private readonly ManagedObjectStore<WeakReference`1<VisualElement>> m_ManagedOwners; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40013DB")]
	private int m_HighMark; //Field offset: 0x68

	[Token(Token = "0x170009D4")]
	private static int DefaultCapacity
	{
		[Address(RVA = "0x1BEDFA0", Offset = "0x1BEDFA0", Length = "0x8")]
		[Token(Token = "0x60026FE")]
		private get { } //Length: 8
	}

	[Token(Token = "0x170009D3")]
	public static LayoutManager SharedManager
	{
		[Address(RVA = "0x1BEDAD4", Offset = "0x1BEDAD4", Length = "0x58")]
		[Token(Token = "0x60026FA")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1BEDB2C", Offset = "0x1BEDB2C", Length = "0x8C")]
	[Token(Token = "0x60026FB")]
	private static LayoutManager() { }

	[Address(RVA = "0x1BEDD54", Offset = "0x1BEDD54", Length = "0x68")]
	[Token(Token = "0x6002700")]
	public LayoutManager(Allocator allocator) { }

	[Address(RVA = "0x1BEE080", Offset = "0x1BEE080", Length = "0x378")]
	[Token(Token = "0x6002701")]
	public LayoutManager(Allocator allocator, int initialNodeCapacity) { }

	[Address(RVA = "0x1BEE6C0", Offset = "0x1BEE6C0", Length = "0x9C")]
	[Token(Token = "0x6002705")]
	public LayoutConfig CreateConfig() { }

	[Address(RVA = "0x1BEE97C", Offset = "0x1BEE97C", Length = "0x34")]
	[Token(Token = "0x6002707")]
	public LayoutNode CreateNode() { }

	[Address(RVA = "0x1BEE9B0", Offset = "0x1BEE9B0", Length = "0x25C")]
	[Token(Token = "0x6002708")]
	private LayoutNode CreateNodeInternal(LayoutHandle configHandle) { }

	[Address(RVA = "0x1BEE848", Offset = "0x1BEE848", Length = "0x38")]
	[Token(Token = "0x6002706")]
	public void DestroyConfig(ref LayoutConfig config) { }

	[Address(RVA = "0x1BEEFA4", Offset = "0x1BEEFA4", Length = "0x1F8")]
	[Token(Token = "0x600270A")]
	public void DestroyNode(ref LayoutNode node) { }

	[Address(RVA = "0x1BEDE48", Offset = "0x1BEDE48", Length = "0x158")]
	[Token(Token = "0x6002702")]
	public override void Dispose() { }

	[Address(RVA = "0x1BEEE98", Offset = "0x1BEEE98", Length = "0x10C")]
	[Token(Token = "0x600270B")]
	private void FreeNode(LayoutHandle handle) { }

	[Address(RVA = "0x1BEDFA0", Offset = "0x1BEDFA0", Length = "0x8")]
	[Token(Token = "0x60026FE")]
	private static int get_DefaultCapacity() { }

	[Address(RVA = "0x1BEDAD4", Offset = "0x1BEDAD4", Length = "0x58")]
	[Token(Token = "0x60026FA")]
	public static LayoutManager get_SharedManager() { }

	[Address(RVA = "0x1BEE7F0", Offset = "0x1BEE7F0", Length = "0x1C")]
	[Token(Token = "0x6002703")]
	private LayoutDataAccess GetAccess() { }

	[Address(RVA = "0x1BEF51C", Offset = "0x1BEF51C", Length = "0x98")]
	[Token(Token = "0x6002710")]
	public LayoutBaselineFunction GetBaselineFunction(LayoutHandle handle) { }

	[Address(RVA = "0x1BEE81C", Offset = "0x1BEE81C", Length = "0x24")]
	[Token(Token = "0x6002704")]
	public LayoutConfig GetDefaultConfig() { }

	[Address(RVA = "0x1BEDFA8", Offset = "0x1BEDFA8", Length = "0xD8")]
	[Token(Token = "0x60026FF")]
	internal static LayoutManager GetManager(int index) { }

	[Address(RVA = "0x1BEF1EC", Offset = "0x1BEF1EC", Length = "0x98")]
	[Token(Token = "0x600270C")]
	public LayoutMeasureFunction GetMeasureFunction(LayoutHandle handle) { }

	[Address(RVA = "0x1BEF324", Offset = "0x1BEF324", Length = "0x108")]
	[Token(Token = "0x600270E")]
	public VisualElement GetOwner(LayoutHandle handle) { }

	[Address(RVA = "0x1BEDBB8", Offset = "0x1BEDBB8", Length = "0x19C")]
	[Token(Token = "0x60026FC")]
	private static void Initialize() { }

	[Address(RVA = "0x1BEF284", Offset = "0x1BEF284", Length = "0xA0")]
	[Token(Token = "0x600270D")]
	public void SetMeasureFunction(LayoutHandle handle, LayoutMeasureFunction value) { }

	[Address(RVA = "0x1BEF42C", Offset = "0x1BEF42C", Length = "0xF0")]
	[Token(Token = "0x600270F")]
	public void SetOwner(LayoutHandle handle, VisualElement value) { }

	[Address(RVA = "0x1BEDDBC", Offset = "0x1BEDDBC", Length = "0x8C")]
	[Token(Token = "0x60026FD")]
	private static void Shutdown() { }

	[Address(RVA = "0x1BEEC0C", Offset = "0x1BEEC0C", Length = "0x148")]
	[Token(Token = "0x6002709")]
	private void TryFreeNodes() { }

}

