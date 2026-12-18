namespace Unity.Hierarchy;

[DefaultMember("Item")]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyViewModel.h")]
[NativeHeader("Modules/HierarchyCore/HierarchyViewModelBindings.h")]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000028")]
public sealed class HierarchyViewModel : IDisposable
{
	[Token(Token = "0x2000029")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A798CC", Offset = "0x1A798CC", Length = "0x14")]
		[Token(Token = "0x6000116")]
		public static IntPtr ConvertToNative(HierarchyViewModel viewModel) { }

	}

	[Token(Token = "0x200002A")]
	internal struct Enumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400007D")]
		private readonly HierarchyViewModel m_ViewModel; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400007E")]
		private readonly HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400007F")]
		private readonly Int32* m_NodesPtr; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000080")]
		private readonly int m_NodesCount; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000081")]
		private readonly int m_Version; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000082")]
		private int m_Index; //Field offset: 0x20

		[IsReadOnly]
		[Token(Token = "0x17000034")]
		public HierarchyNode Current
		{
			[Address(RVA = "0x1A798E0", Offset = "0x1A798E0", Length = "0xE4")]
			[Token(Token = "0x6000118")]
			 get { } //Length: 228
		}

		[Address(RVA = "0x1A79404", Offset = "0x1A79404", Length = "0x4C")]
		[Token(Token = "0x6000117")]
		internal Enumerator(HierarchyViewModel hierarchyViewModel) { }

		[Address(RVA = "0x1A798E0", Offset = "0x1A798E0", Length = "0xE4")]
		[Token(Token = "0x6000118")]
		public HierarchyNode get_Current() { }

		[Address(RVA = "0x1A799C4", Offset = "0x1A799C4", Length = "0x83C")]
		[Token(Token = "0x6000119")]
		public bool MoveNext() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000075")]
	private IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000076")]
	private readonly Hierarchy m_Hierarchy; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000077")]
	private readonly HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000078")]
	private IntPtr m_NodesPtr; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000079")]
	private int m_NodesCount; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400007A")]
	private int m_Version; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400007B")]
	private readonly bool m_IsOwner; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400007C")]
	private IHierarchySearchQueryParser <QueryParser>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x1700002D")]
	public int Count
	{
		[Address(RVA = "0x1A7895C", Offset = "0x1A7895C", Length = "0x8")]
		[Token(Token = "0x60000EB")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002F")]
	public HierarchyFlattened HierarchyFlattened
	{
		[Address(RVA = "0x1A789F0", Offset = "0x1A789F0", Length = "0x8")]
		[Token(Token = "0x60000ED")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700002C")]
	public bool IsCreated
	{
		[Address(RVA = "0x1A7894C", Offset = "0x1A7894C", Length = "0x10")]
		[Token(Token = "0x60000EA")]
		 get { } //Length: 16
	}

	[IsReadOnly]
	[Token(Token = "0x17000033")]
	public HierarchyNode Item
	{
		[Address(RVA = "0x1A78E58", Offset = "0x1A78E58", Length = "0xE8")]
		[Token(Token = "0x60000F6")]
		 get { } //Length: 232
	}

	[Token(Token = "0x17000032")]
	internal HierarchySearchQueryDescriptor Query
	{
		[Address(RVA = "0x1A78A08", Offset = "0x1A78A08", Length = "0x50")]
		[NativeMethod(IsThreadSafe = True)]
		[Token(Token = "0x60000F0")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
		internal get { } //Length: 80
	}

	[Token(Token = "0x17000031")]
	internal IHierarchySearchQueryParser QueryParser
	{
		[Address(RVA = "0x1A78A00", Offset = "0x1A78A00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60000EF")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.HierarchyModule"})]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700002E")]
	public bool UpdateNeeded
	{
		[Address(RVA = "0x1A78964", Offset = "0x1A78964", Length = "0x50")]
		[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
		[Token(Token = "0x60000EC")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000030")]
	internal int Version
	{
		[Address(RVA = "0x1A789F8", Offset = "0x1A789F8", Length = "0x8")]
		[Token(Token = "0x60000EE")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1A78C30", Offset = "0x1A78C30", Length = "0xAC")]
	[Token(Token = "0x60000F2")]
	private HierarchyViewModel(IntPtr nativePtr, HierarchyFlattened hierarchyFlattened, IntPtr nodesPtr, int nodesCount, int version) { }

	[Address(RVA = "0x1A78A94", Offset = "0x1A78A94", Length = "0x11C")]
	[Token(Token = "0x60000F1")]
	public HierarchyViewModel(HierarchyFlattened hierarchyFlattened, HierarchyNodeFlags defaultFlags = 0) { }

	[Address(RVA = "0x1A79250", Offset = "0x1A79250", Length = "0x4")]
	[Token(Token = "0x60000FD")]
	public void ClearFlags(in HierarchyNode node, HierarchyNodeFlags flags, bool recurse = false) { }

	[Address(RVA = "0x1A79254", Offset = "0x1A79254", Length = "0x70")]
	[FreeFunction("HierarchyViewModelBindings::ClearFlagsNode", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000107")]
	private void ClearFlagsNode(in HierarchyNode node, HierarchyNodeFlags flags, bool recurse = false) { }

	[Address(RVA = "0x1A79690", Offset = "0x1A79690", Length = "0x5C")]
	[Token(Token = "0x6000115")]
	private static void ClearFlagsNode_Injected(IntPtr _unity_self, in HierarchyNode node, HierarchyNodeFlags flags, bool recurse) { }

	[Address(RVA = "0x1A78FDC", Offset = "0x1A78FDC", Length = "0x58")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x60000F8")]
	public bool Contains(in HierarchyNode node) { }

	[Address(RVA = "0x1A79034", Offset = "0x1A79034", Length = "0x44")]
	[Token(Token = "0x600010E")]
	private static bool Contains_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A78BB0", Offset = "0x1A78BB0", Length = "0x80")]
	[FreeFunction("HierarchyViewModelBindings::Create", IsThreadSafe = True)]
	[Token(Token = "0x6000102")]
	private static IntPtr Create(IntPtr handlePtr, HierarchyFlattened hierarchyFlattened, HierarchyNodeFlags defaultFlags, out IntPtr nodesPtr, out int nodesCount, out int version) { }

	[Address(RVA = "0x1A79528", Offset = "0x1A79528", Length = "0x74")]
	[Token(Token = "0x6000111")]
	private static IntPtr Create_Injected(IntPtr handlePtr, IntPtr hierarchyFlattened, HierarchyNodeFlags defaultFlags, out IntPtr nodesPtr, out int nodesCount, out int version) { }

	[Address(RVA = "0x1A796EC", Offset = "0x1A796EC", Length = "0xA8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000108")]
	private static IntPtr CreateHierarchyViewModel(IntPtr nativePtr, IntPtr flattenedPtr, IntPtr nodesPtr, int nodesCount, int version) { }

	[Address(RVA = "0x1A78E1C", Offset = "0x1A78E1C", Length = "0x3C")]
	[FreeFunction("HierarchyViewModelBindings::Destroy", IsThreadSafe = True)]
	[Token(Token = "0x6000103")]
	private static void Destroy(IntPtr nativePtr) { }

	[Address(RVA = "0x1A78DB8", Offset = "0x1A78DB8", Length = "0x64")]
	[Token(Token = "0x60000F4")]
	public override void Dispose() { }

	[Address(RVA = "0x1A78D64", Offset = "0x1A78D64", Length = "0x54")]
	[Token(Token = "0x60000F5")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1A792C4", Offset = "0x1A792C4", Length = "0x9C")]
	[Token(Token = "0x60000FE")]
	public HierarchyViewNodesEnumerable EnumerateNodesWithAllFlags(HierarchyNodeFlags flags) { }

	[Address(RVA = "0x1A78CDC", Offset = "0x1A78CDC", Length = "0x88")]
	[Token(Token = "0x60000F3")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A79450", Offset = "0x1A79450", Length = "0xD8")]
	[Token(Token = "0x6000101")]
	internal static HierarchyViewModel FromIntPtr(IntPtr handlePtr) { }

	[Address(RVA = "0x1A7895C", Offset = "0x1A7895C", Length = "0x8")]
	[Token(Token = "0x60000EB")]
	public int get_Count() { }

	[Address(RVA = "0x1A789F0", Offset = "0x1A789F0", Length = "0x8")]
	[Token(Token = "0x60000ED")]
	public HierarchyFlattened get_HierarchyFlattened() { }

	[Address(RVA = "0x1A7894C", Offset = "0x1A7894C", Length = "0x10")]
	[Token(Token = "0x60000EA")]
	public bool get_IsCreated() { }

	[Address(RVA = "0x1A78E58", Offset = "0x1A78E58", Length = "0xE8")]
	[Token(Token = "0x60000F6")]
	public HierarchyNode get_Item(int index) { }

	[Address(RVA = "0x1A78A08", Offset = "0x1A78A08", Length = "0x50")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x60000F0")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal HierarchySearchQueryDescriptor get_Query() { }

	[Address(RVA = "0x1A78A58", Offset = "0x1A78A58", Length = "0x3C")]
	[Token(Token = "0x600010C")]
	private static HierarchySearchQueryDescriptor get_Query_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A78964", Offset = "0x1A78964", Length = "0x50")]
	[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
	[Token(Token = "0x60000EC")]
	public bool get_UpdateNeeded() { }

	[Address(RVA = "0x1A789B4", Offset = "0x1A789B4", Length = "0x3C")]
	[Token(Token = "0x600010B")]
	private static bool get_UpdateNeeded_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A789F8", Offset = "0x1A789F8", Length = "0x8")]
	[Token(Token = "0x60000EE")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal int get_Version() { }

	[Address(RVA = "0x1A79078", Offset = "0x1A79078", Length = "0x58")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x60000F9")]
	public int GetChildrenCount(in HierarchyNode node) { }

	[Address(RVA = "0x1A790D0", Offset = "0x1A790D0", Length = "0x44")]
	[Token(Token = "0x600010F")]
	private static int GetChildrenCount_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A793EC", Offset = "0x1A793EC", Length = "0x18")]
	[Token(Token = "0x6000100")]
	public Enumerator GetEnumerator() { }

	[Address(RVA = "0x1A791E4", Offset = "0x1A791E4", Length = "0x4")]
	[Token(Token = "0x60000FC")]
	public bool HasAllFlags(in HierarchyNode node, HierarchyNodeFlags flags) { }

	[Address(RVA = "0x1A791E8", Offset = "0x1A791E8", Length = "0x68")]
	[FreeFunction("HierarchyViewModelBindings::HasAllFlagsNode", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000106")]
	private bool HasAllFlagsNode(in HierarchyNode node, HierarchyNodeFlags flags) { }

	[Address(RVA = "0x1A7963C", Offset = "0x1A7963C", Length = "0x54")]
	[Token(Token = "0x6000114")]
	private static bool HasAllFlagsNode_Injected(IntPtr _unity_self, in HierarchyNode node, HierarchyNodeFlags flags) { }

	[Address(RVA = "0x1A78F40", Offset = "0x1A78F40", Length = "0x58")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x60000F7")]
	public int IndexOf(in HierarchyNode node) { }

	[Address(RVA = "0x1A78F98", Offset = "0x1A78F98", Length = "0x44")]
	[Token(Token = "0x600010D")]
	private static int IndexOf_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A797CC", Offset = "0x1A797CC", Length = "0x100")]
	[RequiredByNativeCode]
	[Token(Token = "0x600010A")]
	private static void SearchBegin(IntPtr handlePtr) { }

	[Address(RVA = "0x1A78A00", Offset = "0x1A78A00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60000EF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.HierarchyModule"})]
	internal void set_QueryParser(IHierarchySearchQueryParser value) { }

	[Address(RVA = "0x1A79170", Offset = "0x1A79170", Length = "0x4")]
	[Token(Token = "0x60000FB")]
	public void SetFlags(in HierarchyNode node, HierarchyNodeFlags flags, bool recurse = false) { }

	[Address(RVA = "0x1A79114", Offset = "0x1A79114", Length = "0x4")]
	[Token(Token = "0x60000FA")]
	public void SetFlags(HierarchyNodeFlags flags) { }

	[Address(RVA = "0x1A79118", Offset = "0x1A79118", Length = "0x58")]
	[FreeFunction("HierarchyViewModelBindings::SetFlagsAll", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000104")]
	private void SetFlagsAll(HierarchyNodeFlags flags) { }

	[Address(RVA = "0x1A7959C", Offset = "0x1A7959C", Length = "0x44")]
	[Token(Token = "0x6000112")]
	private static void SetFlagsAll_Injected(IntPtr _unity_self, HierarchyNodeFlags flags) { }

	[Address(RVA = "0x1A79174", Offset = "0x1A79174", Length = "0x70")]
	[FreeFunction("HierarchyViewModelBindings::SetFlagsNode", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000105")]
	private void SetFlagsNode(in HierarchyNode node, HierarchyNodeFlags flags, bool recurse = false) { }

	[Address(RVA = "0x1A795E0", Offset = "0x1A795E0", Length = "0x5C")]
	[Token(Token = "0x6000113")]
	private static void SetFlagsNode_Injected(IntPtr _unity_self, in HierarchyNode node, HierarchyNodeFlags flags, bool recurse) { }

	[Address(RVA = "0x1A79360", Offset = "0x1A79360", Length = "0x50")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x60000FF")]
	public void Update() { }

	[Address(RVA = "0x1A793B0", Offset = "0x1A793B0", Length = "0x3C")]
	[Token(Token = "0x6000110")]
	private static void Update_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A79794", Offset = "0x1A79794", Length = "0x38")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000109")]
	private static void UpdateHierarchyViewModel(IntPtr handlePtr, IntPtr nodesPtr, int nodesCount, int version) { }

}

