namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/Public/Hierarchy.h")]
[NativeHeader("Modules/HierarchyCore/HierarchyBindings.h")]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyNodeTypeHandlerBase.h")]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x2000016")]
public sealed class Hierarchy : IDisposable
{
	[Token(Token = "0x2000017")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A76690", Offset = "0x1A76690", Length = "0x14")]
		[Token(Token = "0x600007D")]
		public static IntPtr ConvertToNative(Hierarchy hierarchy) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002F")]
	private IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000030")]
	private readonly IntPtr m_RootPtr; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000031")]
	private readonly IntPtr m_VersionPtr; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000032")]
	private readonly bool m_IsOwner; //Field offset: 0x28

	[Token(Token = "0x17000008")]
	public bool IsCreated
	{
		[Address(RVA = "0x1A75598", Offset = "0x1A75598", Length = "0x10")]
		[Token(Token = "0x600004D")]
		 get { } //Length: 16
	}

	[IsReadOnly]
	[Token(Token = "0x17000009")]
	public HierarchyNode Root
	{
		[Address(RVA = "0x1A755A8", Offset = "0x1A755A8", Length = "0xC")]
		[Token(Token = "0x600004E")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700000A")]
	public bool UpdateNeeded
	{
		[Address(RVA = "0x1A755B4", Offset = "0x1A755B4", Length = "0x50")]
		[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
		[Token(Token = "0x600004F")]
		 get { } //Length: 80
	}

	[Token(Token = "0x1700000B")]
	internal int Version
	{
		[Address(RVA = "0x1A75640", Offset = "0x1A75640", Length = "0x1C")]
		[Token(Token = "0x6000050")]
		internal get { } //Length: 28
	}

	[Address(RVA = "0x1A7565C", Offset = "0x1A7565C", Length = "0x88")]
	[Token(Token = "0x6000051")]
	public Hierarchy() { }

	[Address(RVA = "0x1A75738", Offset = "0x1A75738", Length = "0x40")]
	[Token(Token = "0x6000052")]
	private Hierarchy(IntPtr nativePtr, IntPtr rootPtr, IntPtr versionPtr) { }

	[Address(RVA = "0x1A75994", Offset = "0x1A75994", Length = "0x4")]
	[Token(Token = "0x6000058")]
	public HierarchyNode Add(in HierarchyNode parent) { }

	[Address(RVA = "0x1A75998", Offset = "0x1A75998", Length = "0x70")]
	[FreeFunction("HierarchyBindings::AddNode", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000067")]
	private HierarchyNode AddNode(in HierarchyNode parent) { }

	[Address(RVA = "0x1A761B4", Offset = "0x1A761B4", Length = "0x54")]
	[Token(Token = "0x6000078")]
	private static void AddNode_Injected(IntPtr _unity_self, in HierarchyNode parent, out HierarchyNode ret) { }

	[Address(RVA = "0x1A756E4", Offset = "0x1A756E4", Length = "0x54")]
	[FreeFunction("HierarchyBindings::Create", IsThreadSafe = True)]
	[Token(Token = "0x6000063")]
	private static IntPtr Create(IntPtr handlePtr, out IntPtr rootPtr, out IntPtr versionPtr) { }

	[Address(RVA = "0x1A76610", Offset = "0x1A76610", Length = "0x80")]
	[RequiredByNativeCode]
	[Token(Token = "0x600006C")]
	private static IntPtr CreateHierarchy(IntPtr nativePtr, IntPtr rootPtr, IntPtr versionPtr) { }

	[Address(RVA = "0x1A758B8", Offset = "0x1A758B8", Length = "0x3C")]
	[FreeFunction("HierarchyBindings::Destroy", IsThreadSafe = True)]
	[Token(Token = "0x6000064")]
	private static void Destroy(IntPtr nativePtr) { }

	[Address(RVA = "0x1A75800", Offset = "0x1A75800", Length = "0x54")]
	[Token(Token = "0x6000055")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1A75854", Offset = "0x1A75854", Length = "0x64")]
	[Token(Token = "0x6000054")]
	public override void Dispose() { }

	[Address(RVA = "0x1A75D30", Offset = "0x1A75D30", Length = "0x34")]
	[Token(Token = "0x600005C")]
	public HierarchyNodeChildren EnumerateChildren(in HierarchyNode node) { }

	[Address(RVA = "0x1A75D64", Offset = "0x1A75D64", Length = "0x58")]
	[FreeFunction("HierarchyBindings::EnumerateChildrenPtr", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000068")]
	private IntPtr EnumerateChildrenPtr(in HierarchyNode node) { }

	[Address(RVA = "0x1A76208", Offset = "0x1A76208", Length = "0x44")]
	[Token(Token = "0x6000079")]
	private static IntPtr EnumerateChildrenPtr_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A758F4", Offset = "0x1A758F4", Length = "0x4")]
	[Token(Token = "0x6000056")]
	public HierarchyNodeTypeHandlerBaseEnumerable EnumerateNodeTypeHandlersBase() { }

	[Address(RVA = "0x1A758F8", Offset = "0x1A758F8", Length = "0x58")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000057")]
	public bool Exists(in HierarchyNode node) { }

	[Address(RVA = "0x1A75950", Offset = "0x1A75950", Length = "0x44")]
	[Token(Token = "0x600006E")]
	private static bool Exists_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A75778", Offset = "0x1A75778", Length = "0x88")]
	[Token(Token = "0x6000053")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A7605C", Offset = "0x1A7605C", Length = "0xD8")]
	[Token(Token = "0x6000062")]
	internal static Hierarchy FromIntPtr(IntPtr handlePtr) { }

	[Address(RVA = "0x1A75598", Offset = "0x1A75598", Length = "0x10")]
	[Token(Token = "0x600004D")]
	public bool get_IsCreated() { }

	[Address(RVA = "0x1A755A8", Offset = "0x1A755A8", Length = "0xC")]
	[Token(Token = "0x600004E")]
	public HierarchyNode get_Root() { }

	[Address(RVA = "0x1A755B4", Offset = "0x1A755B4", Length = "0x50")]
	[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
	[Token(Token = "0x600004F")]
	public bool get_UpdateNeeded() { }

	[Address(RVA = "0x1A75604", Offset = "0x1A75604", Length = "0x3C")]
	[Token(Token = "0x600006D")]
	private static bool get_UpdateNeeded_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A75640", Offset = "0x1A75640", Length = "0x1C")]
	[Token(Token = "0x6000050")]
	internal int get_Version() { }

	[Address(RVA = "0x1A75B88", Offset = "0x1A75B88", Length = "0x154")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600005B")]
	public HierarchyNode[] GetChildren(in HierarchyNode node) { }

	[Address(RVA = "0x1A75CDC", Offset = "0x1A75CDC", Length = "0x54")]
	[Token(Token = "0x6000071")]
	private static void GetChildren_Injected(IntPtr _unity_self, in HierarchyNode node, out BlittableArrayWrapper ret) { }

	[Address(RVA = "0x1A75DBC", Offset = "0x1A75DBC", Length = "0x58")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600005D")]
	public int GetChildrenCount(in HierarchyNode node) { }

	[Address(RVA = "0x1A75E14", Offset = "0x1A75E14", Length = "0x44")]
	[Token(Token = "0x6000072")]
	private static int GetChildrenCount_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A74E50", Offset = "0x1A74E50", Length = "0x50")]
	[FreeFunction("HierarchyBindings::GetNodeTypeHandlersBaseCount", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000065")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal int GetNodeTypeHandlersBaseCount() { }

	[Address(RVA = "0x1A76134", Offset = "0x1A76134", Length = "0x3C")]
	[Token(Token = "0x6000076")]
	private static int GetNodeTypeHandlersBaseCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A74EA0", Offset = "0x1A74EA0", Length = "0xD8")]
	[FreeFunction("HierarchyBindings::GetNodeTypeHandlersBaseSpan", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000066")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal int GetNodeTypeHandlersBaseSpan(Span<IntPtr> outHandlers) { }

	[Address(RVA = "0x1A76170", Offset = "0x1A76170", Length = "0x44")]
	[Token(Token = "0x6000077")]
	private static int GetNodeTypeHandlersBaseSpan_Injected(IntPtr _unity_self, ref ManagedSpanWrapper outHandlers) { }

	[Address(RVA = "0x1A7624C", Offset = "0x1A7624C", Length = "0x1B0")]
	[FreeFunction("HierarchyBindings::GetOrCreateProperty", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000069")]
	private HierarchyPropertyId GetOrCreateProperty(string name, in HierarchyPropertyDescriptor descriptor) { }

	[Address(RVA = "0x1A763FC", Offset = "0x1A763FC", Length = "0x5C")]
	[Token(Token = "0x600007A")]
	private static void GetOrCreateProperty_Injected(IntPtr _unity_self, ref ManagedSpanWrapper name, in HierarchyPropertyDescriptor descriptor, out HierarchyPropertyId ret) { }

	[Address(RVA = "0xF29AD0", Offset = "0xF29AD0", Length = "0xAC")]
	[Token(Token = "0x6000060")]
	public HierarchyPropertyUnmanaged<T> GetOrCreatePropertyUnmanaged(string name, HierarchyPropertyStorageType type = 1) { }

	[Address(RVA = "0x1A75AC4", Offset = "0x1A75AC4", Length = "0x70")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600005A")]
	public HierarchyNode GetParent(in HierarchyNode node) { }

	[Address(RVA = "0x1A75B34", Offset = "0x1A75B34", Length = "0x54")]
	[Token(Token = "0x6000070")]
	private static void GetParent_Injected(IntPtr _unity_self, in HierarchyNode node, out HierarchyNode ret) { }

	[Address(RVA = "0x1A76544", Offset = "0x1A76544", Length = "0x70")]
	[FreeFunction("HierarchyBindings::GetPropertyRaw", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600006B")]
	internal Void* GetPropertyRaw(in HierarchyPropertyId property, in HierarchyNode node, out int size) { }

	[Address(RVA = "0x1A765B4", Offset = "0x1A765B4", Length = "0x5C")]
	[Token(Token = "0x600007C")]
	private static Void* GetPropertyRaw_Injected(IntPtr _unity_self, in HierarchyPropertyId property, in HierarchyNode node, out int size) { }

	[Address(RVA = "0x1A75A08", Offset = "0x1A75A08", Length = "0x68")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000059")]
	public bool SetParent(in HierarchyNode node, in HierarchyNode parent) { }

	[Address(RVA = "0x1A75A70", Offset = "0x1A75A70", Length = "0x54")]
	[Token(Token = "0x600006F")]
	private static bool SetParent_Injected(IntPtr _unity_self, in HierarchyNode node, in HierarchyNode parent) { }

	[Address(RVA = "0x1A76458", Offset = "0x1A76458", Length = "0x80")]
	[FreeFunction("HierarchyBindings::SetPropertyRaw", HasExplicitThis = True, IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600006A")]
	internal void SetPropertyRaw(in HierarchyPropertyId property, in HierarchyNode node, Void* ptr, int size) { }

	[Address(RVA = "0x1A764D8", Offset = "0x1A764D8", Length = "0x6C")]
	[Token(Token = "0x600007B")]
	private static void SetPropertyRaw_Injected(IntPtr _unity_self, in HierarchyPropertyId property, in HierarchyNode node, Void* ptr, int size) { }

	[Address(RVA = "0x1A75E58", Offset = "0x1A75E58", Length = "0x68")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600005E")]
	public void SetSortIndex(in HierarchyNode node, int sortIndex) { }

	[Address(RVA = "0x1A75EC0", Offset = "0x1A75EC0", Length = "0x54")]
	[Token(Token = "0x6000073")]
	private static void SetSortIndex_Injected(IntPtr _unity_self, in HierarchyNode node, int sortIndex) { }

	[Address(RVA = "0x1A75F14", Offset = "0x1A75F14", Length = "0x68")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x600005F")]
	public void SortChildren(in HierarchyNode node, bool recurse = false) { }

	[Address(RVA = "0x1A75F7C", Offset = "0x1A75F7C", Length = "0x54")]
	[Token(Token = "0x6000074")]
	private static void SortChildren_Injected(IntPtr _unity_self, in HierarchyNode node, bool recurse) { }

	[Address(RVA = "0x1A75FD0", Offset = "0x1A75FD0", Length = "0x50")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000061")]
	public void Update() { }

	[Address(RVA = "0x1A76020", Offset = "0x1A76020", Length = "0x3C")]
	[Token(Token = "0x6000075")]
	private static void Update_Injected(IntPtr _unity_self) { }

}

