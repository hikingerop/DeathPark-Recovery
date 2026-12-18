namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200024A")]
public sealed class RenderGraphObjectPool
{
	[Token(Token = "0x200024C")]
	private class SharedObjectPool : SharedObjectPoolBase
	{
		[CompilerGenerated]
		[Token(Token = "0x200024D")]
		private sealed class <>c
		{
			[Token(Token = "0x4000A51")]
			public static readonly <>c<T> <>9; //Field offset: 0x0
			[Token(Token = "0x4000A52")]
			public static Func<T> <>9__1_0; //Field offset: 0x0

			[Address(RVA = "0xF66E38", Offset = "0xF66E38", Length = "0xD8")]
			[Token(Token = "0x600101D")]
			private static <>c() { }

			[Address(RVA = "0xF66F10", Offset = "0xF66F10", Length = "0x8")]
			[Token(Token = "0x600101E")]
			public <>c() { }

			[Address(RVA = "0xF66F18", Offset = "0xF66F18", Length = "0x24")]
			[Token(Token = "0x600101F")]
			internal T <AllocatePool>b__1_0() { }

		}

		[Token(Token = "0x4000A50")]
		private static readonly ObjectPool<T> s_Pool; //Field offset: 0x0

		[Address(RVA = "0x104D7C4", Offset = "0x104D7C4", Length = "0xAC")]
		[Token(Token = "0x600101C")]
		private static SharedObjectPool`1() { }

		[Address(RVA = "0x104D7BC", Offset = "0x104D7BC", Length = "0x8")]
		[Token(Token = "0x600101B")]
		public SharedObjectPool`1() { }

		[Address(RVA = "0x104D1F4", Offset = "0x104D1F4", Length = "0x358")]
		[Token(Token = "0x6001017")]
		private static ObjectPool<T> AllocatePool() { }

		[Address(RVA = "0x104D54C", Offset = "0x104D54C", Length = "0x70")]
		[Token(Token = "0x6001018")]
		public virtual void Clear() { }

		[Address(RVA = "0x104D5BC", Offset = "0x104D5BC", Length = "0xAC")]
		[Token(Token = "0x6001019")]
		public static T Get() { }

		[Address(RVA = "0x104D668", Offset = "0x104D668", Length = "0x154")]
		[Token(Token = "0x600101A")]
		public static void Release(T toRelease) { }

	}

	[Token(Token = "0x200024B")]
	private class SharedObjectPoolBase
	{

		[Address(RVA = "0x196E8B0", Offset = "0x196E8B0", Length = "0x8")]
		[Token(Token = "0x6001015")]
		public SharedObjectPoolBase() { }

		[Address(RVA = "0x196E8B8", Offset = "0x196E8B8", Length = "0x4")]
		[Token(Token = "0x6001016")]
		public override void Clear() { }

	}

	[Token(Token = "0x4000A4C")]
	private static DynamicArray<SharedObjectPoolBase> s_AllocatedPools; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A4D")]
	private Dictionary<ValueTuple`2<Type, Int32>, Stack`1<Object>> m_ArrayPool; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A4E")]
	private List<ValueTuple`2<Object, ValueTuple`2<Type, Int32>>> m_AllocatedArrays; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A4F")]
	private List<MaterialPropertyBlock> m_AllocatedMaterialPropertyBlocks; //Field offset: 0x20

	[Address(RVA = "0x196E824", Offset = "0x196E824", Length = "0x8C")]
	[Token(Token = "0x6001014")]
	private static RenderGraphObjectPool() { }

	[Address(RVA = "0x196DF78", Offset = "0x196DF78", Length = "0x10C")]
	[Token(Token = "0x600100C")]
	internal RenderGraphObjectPool() { }

	[Address(RVA = "0x196E634", Offset = "0x196E634", Length = "0x1F0")]
	[Token(Token = "0x6001013")]
	internal void Cleanup() { }

	[Address(RVA = "0xF4E8B0", Offset = "0xF4E8B0", Length = "0x4C")]
	[Token(Token = "0x6001011")]
	internal T Get() { }

	[Address(RVA = "0xF4E8FC", Offset = "0xF4E8FC", Length = "0x31C")]
	[Token(Token = "0x600100D")]
	public T[] GetTempArray(int size) { }

	[Address(RVA = "0x196E084", Offset = "0x196E084", Length = "0xAC")]
	[Token(Token = "0x600100E")]
	public MaterialPropertyBlock GetTempMaterialPropertyBlock() { }

	[Address(RVA = "0x196E5C0", Offset = "0x196E5C0", Length = "0x74")]
	[Token(Token = "0x6001010")]
	internal bool IsEmpty() { }

	[Address(RVA = "0xF4EC18", Offset = "0xF4EC18", Length = "0x5C")]
	[Token(Token = "0x6001012")]
	internal void Release(T value) { }

	[Address(RVA = "0x196E130", Offset = "0x196E130", Length = "0x490")]
	[Token(Token = "0x600100F")]
	internal void ReleaseAllTempAlloc() { }

}

