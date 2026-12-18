namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200025F")]
internal abstract class RenderGraphResourcePool : IRenderGraphResourcePool
{
	[CompilerGenerated]
	[Token(Token = "0x2000261")]
	private sealed class <>c
	{
		[Token(Token = "0x4000A8C")]
		public static readonly <>c<Type> <>9; //Field offset: 0x0
		[Token(Token = "0x4000A8D")]
		public static Comparison<ResourceLogInfo<Type>> <>9__15_0; //Field offset: 0x0

		[Address(RVA = "0xF66894", Offset = "0xF66894", Length = "0xD8")]
		[Token(Token = "0x60010A7")]
		private static <>c() { }

		[Address(RVA = "0xF6696C", Offset = "0xF6696C", Length = "0x8")]
		[Token(Token = "0x60010A8")]
		public <>c() { }

		[Address(RVA = "0xF66974", Offset = "0xF66974", Length = "0x10")]
		[Token(Token = "0x60010A9")]
		internal int <LogResources>b__15_0(ResourceLogInfo<Type> a, ResourceLogInfo<Type> b) { }

	}

	[Token(Token = "0x2000260")]
	private struct ResourceLogInfo
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A8A")]
		public string name; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000A8B")]
		public long size; //Field offset: 0x0

	}

	[Token(Token = "0x4000A88")]
	private const int kStaleResourceLifetime = 10; //Field offset: 0x0
	[Token(Token = "0x4000A89")]
	private static List<Int32> s_ToRemoveList; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A86")]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"resource", "frameIndex"})]
	protected Dictionary<Int32, SortedList`2<Int32, ValueTuple`2<Type, Int32>>> m_ResourcePool; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A87")]
	private List<ValueTuple`2<Int32, Type>> m_FrameAllocatedResources; //Field offset: 0x0

	[Address(RVA = "0x10474B0", Offset = "0x10474B0", Length = "0xE0")]
	[Token(Token = "0x60010A6")]
	private static RenderGraphResourcePool`1() { }

	[Address(RVA = "0x1047410", Offset = "0x1047410", Length = "0xA0")]
	[Token(Token = "0x60010A5")]
	protected RenderGraphResourcePool`1() { }

	[Address(RVA = "0x1046230", Offset = "0x1046230", Length = "0x4")]
	[Token(Token = "0x60010A2")]
	public virtual void CheckFrameAllocation(bool onException, int frameIndex) { }

	[Address(RVA = "0x1045B20", Offset = "0x1045B20", Length = "0x4F8")]
	[Token(Token = "0x600109F")]
	public virtual void Cleanup() { }

	[Token(Token = "0x6001099")]
	protected abstract string GetResourceName(in Type res) { }

	[Token(Token = "0x600109A")]
	protected abstract long GetResourceSize(in Type res) { }

	[Token(Token = "0x600109B")]
	protected abstract string GetResourceTypeName() { }

	[Token(Token = "0x600109C")]
	protected abstract int GetSortIndex(Type res) { }

	[Address(RVA = "0x1046234", Offset = "0x1046234", Length = "0xB58")]
	[Token(Token = "0x60010A3")]
	public virtual void LogResources(RenderGraphLogger logger) { }

	[Address(RVA = "0x1046D8C", Offset = "0x1046D8C", Length = "0x684")]
	[Token(Token = "0x60010A4")]
	public virtual void PurgeUnusedResources(int currentFrameIndex) { }

	[Address(RVA = "0x1046018", Offset = "0x1046018", Length = "0x10C")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010A0")]
	public void RegisterFrameAllocation(int hash, Type value) { }

	[Token(Token = "0x6001098")]
	protected abstract void ReleaseInternalResource(Type res) { }

	[Address(RVA = "0x10458B4", Offset = "0x10458B4", Length = "0x138")]
	[Token(Token = "0x600109D")]
	public void ReleaseResource(int hash, Type resource, int currentFrameIndex) { }

	[Address(RVA = "0x10459EC", Offset = "0x10459EC", Length = "0x134")]
	[Token(Token = "0x600109E")]
	public bool TryGetResource(int hashCode, out Type resource) { }

	[Address(RVA = "0x1046124", Offset = "0x1046124", Length = "0x10C")]
	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	[Token(Token = "0x60010A1")]
	public void UnregisterFrameAllocation(int hash, Type value) { }

}

