namespace Unity.Hierarchy;

[NativeHeader("Modules/HierarchyCore/Public/HierarchyNodeTypeHandlerBase.h")]
[NativeHeader("Modules/HierarchyCore/HierarchyNodeTypeHandlerBaseBindings.h")]
[RequiredByNativeCode(GenerateProxy = True)]
[Token(Token = "0x200000A")]
public abstract class HierarchyNodeTypeHandlerBase
{
	[Token(Token = "0x200000B")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A74A84", Offset = "0x1A74A84", Length = "0x14")]
		[Token(Token = "0x600002C")]
		public static IntPtr ConvertToNative(HierarchyNodeTypeHandlerBase handler) { }

	}

	[Token(Token = "0x200000C")]
	private struct ConstructorScope : IDisposable
	{
		[ThreadStatic]
		[Token(Token = "0x400001B")]
		private static IntPtr m_Ptr; //Field offset: 0x80000000
		[ThreadStatic]
		[Token(Token = "0x400001C")]
		private static Hierarchy m_Hierarchy; //Field offset: 0x80000008
		[ThreadStatic]
		[Token(Token = "0x400001D")]
		private static HierarchyCommandList m_CommandList; //Field offset: 0x80000010

		[Token(Token = "0x17000005")]
		private static HierarchyCommandList CommandList
		{
			[Address(RVA = "0x1A74B3C", Offset = "0x1A74B3C", Length = "0x58")]
			[Token(Token = "0x600002F")]
			private set { } //Length: 88
		}

		[Token(Token = "0x17000004")]
		private static Hierarchy Hierarchy
		{
			[Address(RVA = "0x1A74AE4", Offset = "0x1A74AE4", Length = "0x58")]
			[Token(Token = "0x600002E")]
			private set { } //Length: 88
		}

		[Token(Token = "0x17000003")]
		private static IntPtr Ptr
		{
			[Address(RVA = "0x1A74A98", Offset = "0x1A74A98", Length = "0x4C")]
			[Token(Token = "0x600002D")]
			private set { } //Length: 76
		}

		[Address(RVA = "0x1A74218", Offset = "0x1A74218", Length = "0xCC")]
		[Token(Token = "0x6000030")]
		public ConstructorScope(IntPtr nativePtr, Hierarchy hierarchy, HierarchyCommandList cmdList) { }

		[Address(RVA = "0x1A74B94", Offset = "0x1A74B94", Length = "0xB8")]
		[Token(Token = "0x6000031")]
		public override void Dispose() { }

		[Address(RVA = "0x1A74B3C", Offset = "0x1A74B3C", Length = "0x58")]
		[Token(Token = "0x600002F")]
		private static void set_CommandList(HierarchyCommandList value) { }

		[Address(RVA = "0x1A74AE4", Offset = "0x1A74AE4", Length = "0x58")]
		[Token(Token = "0x600002E")]
		private static void set_Hierarchy(Hierarchy value) { }

		[Address(RVA = "0x1A74A98", Offset = "0x1A74A98", Length = "0x4C")]
		[Token(Token = "0x600002D")]
		private static void set_Ptr(IntPtr value) { }

	}

	[Token(Token = "0x400001A")]
	private static readonly Dictionary<Type, Int32> s_NodeTypes; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000017")]
	internal readonly IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000018")]
	private readonly Hierarchy m_Hierarchy; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000019")]
	private readonly HierarchyCommandList m_CommandList; //Field offset: 0x20

	[Address(RVA = "0x1A749F8", Offset = "0x1A749F8", Length = "0x8C")]
	[Token(Token = "0x6000024")]
	private static HierarchyNodeTypeHandlerBase() { }

	[Address(RVA = "0x1A74848", Offset = "0x1A74848", Length = "0x90")]
	[FreeFunction("HierarchyNodeTypeHandlerBaseBindings::ChangesPending", HasExplicitThis = True, IsThreadSafe = True)]
	[Obsolete("ChangesPending is obsolete, it is replaced by adding commands into the hierarchy node type handler's CommandList.", False)]
	[Token(Token = "0x6000022")]
	protected override bool ChangesPending() { }

	[Address(RVA = "0x1A748D8", Offset = "0x1A748D8", Length = "0x3C")]
	[Token(Token = "0x600002A")]
	private static bool ChangesPending_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A74018", Offset = "0x1A74018", Length = "0x200")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000018")]
	private static IntPtr CreateNodeTypeHandlerFromType(IntPtr nativePtr, Type handlerType, IntPtr hierarchyPtr, IntPtr cmdListPtr) { }

	[Address(RVA = "0x1A739FC", Offset = "0x1A739FC", Length = "0x4")]
	[Token(Token = "0x6000010")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1A73F18", Offset = "0x1A73F18", Length = "0xF4")]
	[Token(Token = "0x6000016")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.HierarchyModule"})]
	internal static HierarchyNodeTypeHandlerBase FromIntPtr(IntPtr handlePtr) { }

	[Address(RVA = "0x1A73B88", Offset = "0x1A73B88", Length = "0xA8")]
	[NativeMethod(IsThreadSafe = True, ThrowsException = True)]
	[Token(Token = "0x6000012")]
	public override HierarchyNodeFlags GetDefaultNodeFlags(in HierarchyNode node, HierarchyNodeFlags defaultFlags = 0) { }

	[Address(RVA = "0x1A73C30", Offset = "0x1A73C30", Length = "0x54")]
	[Token(Token = "0x6000026")]
	private static HierarchyNodeFlags GetDefaultNodeFlags_Injected(IntPtr _unity_self, in HierarchyNode node, HierarchyNodeFlags defaultFlags) { }

	[Address(RVA = "0x1A73A00", Offset = "0x1A73A00", Length = "0x144")]
	[NativeMethod(IsThreadSafe = True)]
	[Token(Token = "0x6000011")]
	public override string GetNodeTypeName() { }

	[Address(RVA = "0x1A73B44", Offset = "0x1A73B44", Length = "0x44")]
	[Token(Token = "0x6000025")]
	private static void GetNodeTypeName_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A739F8", Offset = "0x1A739F8", Length = "0x4")]
	[Token(Token = "0x600000F")]
	protected override void Initialize() { }

	[Address(RVA = "0x1A74914", Offset = "0x1A74914", Length = "0xA0")]
	[FreeFunction("HierarchyNodeTypeHandlerBaseBindings::IntegrateChanges", HasExplicitThis = True, IsThreadSafe = True)]
	[Obsolete("IntegrateChanges is obsolete, it is replaced by adding commands into the hierarchy node type handler's CommandList.", False)]
	[Token(Token = "0x6000023")]
	protected override bool IntegrateChanges(HierarchyCommandList cmdList) { }

	[Address(RVA = "0x1A749B4", Offset = "0x1A749B4", Length = "0x44")]
	[Token(Token = "0x600002B")]
	private static bool IntegrateChanges_Injected(IntPtr _unity_self, IntPtr cmdList) { }

	[Address(RVA = "0x1A7400C", Offset = "0x1A7400C", Length = "0xC")]
	[Token(Token = "0x6000017")]
	internal void Internal_SearchBegin(HierarchySearchQueryDescriptor query) { }

	[Address(RVA = "0x1A74664", Offset = "0x1A74664", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001E")]
	private static bool InvokeChangesPending(IntPtr handlePtr) { }

	[Address(RVA = "0x1A744D0", Offset = "0x1A744D0", Length = "0xA4")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001B")]
	private static void InvokeDispose(IntPtr handlePtr) { }

	[Address(RVA = "0x1A745E0", Offset = "0x1A745E0", Length = "0x84")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001D")]
	private static HierarchyNodeFlags InvokeGetDefaultNodeFlags(IntPtr handlePtr, in HierarchyNode node, HierarchyNodeFlags defaultFlags) { }

	[Address(RVA = "0x1A74574", Offset = "0x1A74574", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001C")]
	private static string InvokeGetNodeTypeName(IntPtr handlePtr) { }

	[Address(RVA = "0x1A74464", Offset = "0x1A74464", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001A")]
	private static void InvokeInitialize(IntPtr handlePtr) { }

	[Address(RVA = "0x1A746D0", Offset = "0x1A746D0", Length = "0x90")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001F")]
	private static bool InvokeIntegrateChanges(IntPtr handlePtr, IntPtr cmdListPtr) { }

	[Address(RVA = "0x1A747DC", Offset = "0x1A747DC", Length = "0x6C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000021")]
	private static void InvokeSearchEnd(IntPtr handlePtr) { }

	[Address(RVA = "0x1A74760", Offset = "0x1A74760", Length = "0x7C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000020")]
	private static bool InvokeSearchMatch(IntPtr handlePtr, in HierarchyNode node) { }

	[Address(RVA = "0x1A73C84", Offset = "0x1A73C84", Length = "0xA0")]
	[FreeFunction("HierarchyNodeTypeHandlerBaseBindings::SearchBegin", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000013")]
	protected override void SearchBegin(HierarchySearchQueryDescriptor query) { }

	[Address(RVA = "0x1A73D24", Offset = "0x1A73D24", Length = "0x44")]
	[Token(Token = "0x6000027")]
	private static void SearchBegin_Injected(IntPtr _unity_self, HierarchySearchQueryDescriptor query) { }

	[Address(RVA = "0x1A73E4C", Offset = "0x1A73E4C", Length = "0x90")]
	[FreeFunction("HierarchyNodeTypeHandlerBaseBindings::SearchEnd", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000015")]
	protected override void SearchEnd() { }

	[Address(RVA = "0x1A73EDC", Offset = "0x1A73EDC", Length = "0x3C")]
	[Token(Token = "0x6000029")]
	private static void SearchEnd_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A73D68", Offset = "0x1A73D68", Length = "0xA0")]
	[FreeFunction("HierarchyNodeTypeHandlerBaseBindings::SearchMatch", HasExplicitThis = True, IsThreadSafe = True)]
	[Token(Token = "0x6000014")]
	protected override bool SearchMatch(in HierarchyNode node) { }

	[Address(RVA = "0x1A73E08", Offset = "0x1A73E08", Length = "0x44")]
	[Token(Token = "0x6000028")]
	private static bool SearchMatch_Injected(IntPtr _unity_self, in HierarchyNode node) { }

	[Address(RVA = "0x1A742E4", Offset = "0x1A742E4", Length = "0x180")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000019")]
	private static bool TryGetStaticNodeType(Type handlerType, out int nodeType) { }

}

