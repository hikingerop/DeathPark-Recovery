namespace Unity.Hierarchy;

[DefaultMember("Item")]
[NativeHeader("Modules/HierarchyCore/HierarchyFlattenedBindings.h")]
[NativeHeader("Modules/HierarchyCore/Public/HierarchyFlattened.h")]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200001A")]
public sealed class HierarchyFlattened : IDisposable
{
	[Token(Token = "0x200001B")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A771C0", Offset = "0x1A771C0", Length = "0x14")]
		[Token(Token = "0x60000A3")]
		public static IntPtr ConvertToNative(HierarchyFlattened hierarchyFlattened) { }

	}

	[Token(Token = "0x200001C")]
	internal struct Enumerator
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400003B")]
		private readonly HierarchyFlattened m_HierarchyFlattened; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003C")]
		private readonly HierarchyFlattenedNode* m_NodesPtr; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003D")]
		private readonly int m_NodesCount; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400003E")]
		private readonly int m_Version; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400003F")]
		private int m_Index; //Field offset: 0x18

		[IsReadOnly]
		[Token(Token = "0x17000013")]
		public HierarchyFlattenedNode Current
		{
			[Address(RVA = "0x1A771D4", Offset = "0x1A771D4", Length = "0x84")]
			[Token(Token = "0x60000A5")]
			 get { } //Length: 132
		}

		[Address(RVA = "0x1A76F54", Offset = "0x1A76F54", Length = "0x48")]
		[Token(Token = "0x60000A4")]
		internal Enumerator(HierarchyFlattened hierarchyFlattened) { }

		[Address(RVA = "0x1A771D4", Offset = "0x1A771D4", Length = "0x84")]
		[Token(Token = "0x60000A5")]
		public HierarchyFlattenedNode get_Current() { }

		[Address(RVA = "0x1A77258", Offset = "0x1A77258", Length = "0x20")]
		[Token(Token = "0x60000A6")]
		public bool MoveNext() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000035")]
	private IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000036")]
	private readonly Hierarchy m_Hierarchy; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000037")]
	private IntPtr m_NodesPtr; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000038")]
	private int m_NodesCount; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000039")]
	private int m_Version; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400003A")]
	private readonly bool m_IsOwner; //Field offset: 0x30

	[Token(Token = "0x1700000D")]
	public int Count
	{
		[Address(RVA = "0x1A769B4", Offset = "0x1A769B4", Length = "0x8")]
		[Token(Token = "0x6000087")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000F")]
	public Hierarchy Hierarchy
	{
		[Address(RVA = "0x1A76A48", Offset = "0x1A76A48", Length = "0x8")]
		[Token(Token = "0x6000089")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700000C")]
	public bool IsCreated
	{
		[Address(RVA = "0x1A769A4", Offset = "0x1A769A4", Length = "0x10")]
		[Token(Token = "0x6000086")]
		 get { } //Length: 16
	}

	[IsReadOnly]
	[Token(Token = "0x17000012")]
	public HierarchyFlattenedNode Item
	{
		[Address(RVA = "0x1A76D54", Offset = "0x1A76D54", Length = "0x7C")]
		[Token(Token = "0x6000091")]
		 get { } //Length: 124
	}

	[Token(Token = "0x17000010")]
	internal HierarchyFlattenedNode* NodesPtr
	{
		[Address(RVA = "0x1A753C4", Offset = "0x1A753C4", Length = "0xC")]
		[Token(Token = "0x600008A")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x1700000E")]
	public bool UpdateNeeded
	{
		[Address(RVA = "0x1A769BC", Offset = "0x1A769BC", Length = "0x50")]
		[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
		[Token(Token = "0x6000088")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000011")]
	internal int Version
	{
		[Address(RVA = "0x1A76A50", Offset = "0x1A76A50", Length = "0x8")]
		[Token(Token = "0x600008B")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x1A76A58", Offset = "0x1A76A58", Length = "0xB4")]
	[Token(Token = "0x600008C")]
	public HierarchyFlattened(Hierarchy hierarchy) { }

	[Address(RVA = "0x1A76B84", Offset = "0x1A76B84", Length = "0x54")]
	[Token(Token = "0x600008D")]
	private HierarchyFlattened(IntPtr nativePtr, Hierarchy hierarchy, IntPtr nodesPtr, int nodesCount, int version) { }

	[Address(RVA = "0x1A73218", Offset = "0x1A73218", Length = "0x58")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000093")]
	public bool Contains(in HierarchyNode node) { }

	[Address(RVA = "0x1A76E14", Offset = "0x1A76E14", Length = "0x44")]
	[Token(Token = "0x600009F")]
	private static bool Contains_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A76B0C", Offset = "0x1A76B0C", Length = "0x78")]
	[FreeFunction("HierarchyFlattenedBindings::Create", IsThreadSafe = True)]
	[Token(Token = "0x6000099")]
	private static IntPtr Create(IntPtr handlePtr, Hierarchy hierarchy, out IntPtr nodesPtr, out int nodesCount, out int version) { }

	[Address(RVA = "0x1A77074", Offset = "0x1A77074", Length = "0x6C")]
	[Token(Token = "0x60000A2")]
	private static IntPtr Create_Injected(IntPtr handlePtr, IntPtr hierarchy, out IntPtr nodesPtr, out int nodesCount, out int version) { }

	[Address(RVA = "0x1A770E0", Offset = "0x1A770E0", Length = "0xA8")]
	[RequiredByNativeCode]
	[Token(Token = "0x600009B")]
	private static IntPtr CreateHierarchyFlattened(IntPtr nativePtr, IntPtr hierarchyPtr, IntPtr nodesPtr, int nodesCount, int version) { }

	[Address(RVA = "0x1A76D18", Offset = "0x1A76D18", Length = "0x3C")]
	[FreeFunction("HierarchyFlattenedBindings::Destroy", IsThreadSafe = True)]
	[Token(Token = "0x600009A")]
	private static void Destroy(IntPtr nativePtr) { }

	[Address(RVA = "0x1A76C60", Offset = "0x1A76C60", Length = "0x54")]
	[Token(Token = "0x6000090")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x1A76CB4", Offset = "0x1A76CB4", Length = "0x64")]
	[Token(Token = "0x600008F")]
	public override void Dispose() { }

	[Address(RVA = "0x1A76E58", Offset = "0x1A76E58", Length = "0x18")]
	[Token(Token = "0x6000094")]
	public HierarchyFlattenedNodeChildren EnumerateChildren(in HierarchyNode node) { }

	[Address(RVA = "0x1A76BD8", Offset = "0x1A76BD8", Length = "0x88")]
	[Token(Token = "0x600008E")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A76F9C", Offset = "0x1A76F9C", Length = "0xD8")]
	[Token(Token = "0x6000098")]
	internal static HierarchyFlattened FromIntPtr(IntPtr handlePtr) { }

	[Address(RVA = "0x1A769B4", Offset = "0x1A769B4", Length = "0x8")]
	[Token(Token = "0x6000087")]
	public int get_Count() { }

	[Address(RVA = "0x1A76A48", Offset = "0x1A76A48", Length = "0x8")]
	[Token(Token = "0x6000089")]
	public Hierarchy get_Hierarchy() { }

	[Address(RVA = "0x1A769A4", Offset = "0x1A769A4", Length = "0x10")]
	[Token(Token = "0x6000086")]
	public bool get_IsCreated() { }

	[Address(RVA = "0x1A76D54", Offset = "0x1A76D54", Length = "0x7C")]
	[Token(Token = "0x6000091")]
	public HierarchyFlattenedNode get_Item(int index) { }

	[Address(RVA = "0x1A753C4", Offset = "0x1A753C4", Length = "0xC")]
	[Token(Token = "0x600008A")]
	internal HierarchyFlattenedNode* get_NodesPtr() { }

	[Address(RVA = "0x1A769BC", Offset = "0x1A769BC", Length = "0x50")]
	[NativeMethod("UpdateNeeded", IsThreadSafe = True)]
	[Token(Token = "0x6000088")]
	public bool get_UpdateNeeded() { }

	[Address(RVA = "0x1A76A0C", Offset = "0x1A76A0C", Length = "0x3C")]
	[Token(Token = "0x600009D")]
	private static bool get_UpdateNeeded_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A76A50", Offset = "0x1A76A50", Length = "0x8")]
	[Token(Token = "0x600008B")]
	internal int get_Version() { }

	[Address(RVA = "0x1A73270", Offset = "0x1A73270", Length = "0x58")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000095")]
	public int GetChildrenCount(in HierarchyNode node) { }

	[Address(RVA = "0x1A76E70", Offset = "0x1A76E70", Length = "0x44")]
	[Token(Token = "0x60000A0")]
	private static int GetChildrenCount_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A76F40", Offset = "0x1A76F40", Length = "0x14")]
	[Token(Token = "0x6000097")]
	public Enumerator GetEnumerator() { }

	[Address(RVA = "0x1A73654", Offset = "0x1A73654", Length = "0x58")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000092")]
	public int IndexOf(in HierarchyNode node) { }

	[Address(RVA = "0x1A76DD0", Offset = "0x1A76DD0", Length = "0x44")]
	[Token(Token = "0x600009E")]
	private static int IndexOf_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A76EB4", Offset = "0x1A76EB4", Length = "0x50")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000096")]
	public void Update() { }

	[Address(RVA = "0x1A76F04", Offset = "0x1A76F04", Length = "0x3C")]
	[Token(Token = "0x60000A1")]
	private static void Update_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A77188", Offset = "0x1A77188", Length = "0x38")]
	[RequiredByNativeCode]
	[Token(Token = "0x600009C")]
	private static void UpdateHierarchyFlattened(IntPtr handlePtr, IntPtr nodesPtr, int nodesCount, int version) { }

}

