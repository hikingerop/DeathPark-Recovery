namespace Unity.Collections.LowLevel.Unsafe;

[DebuggerTypeProxy(typeof(UnsafeHashMapDebuggerTypeProxy`2))]
[DefaultMember("Item")]
[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int), typeof(int)})]
[Token(Token = "0x2000042")]
public struct UnsafeHashMap : IDisposable, IEnumerable<KVPair`2<TKey, TValue>>, IEnumerable
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000094")]
	internal HashMapHelper<TKey> m_Data; //Field offset: 0x0

	[Token(Token = "0x17000015")]
	public bool IsCreated
	{
		[Address(RVA = "0x107F880", Offset = "0x107F880", Length = "0x34")]
		[IsReadOnly]
		[Token(Token = "0x600007F")]
		 get { } //Length: 52
	}

	[Address(RVA = "0x107F7F8", Offset = "0x107F7F8", Length = "0x88")]
	[Token(Token = "0x600007E")]
	public override void Dispose() { }

	[Address(RVA = "0x107F880", Offset = "0x107F880", Length = "0x34")]
	[IsReadOnly]
	[Token(Token = "0x600007F")]
	public bool get_IsCreated() { }

	[Address(RVA = "0x107F8B4", Offset = "0x107F8B4", Length = "0x34")]
	[Token(Token = "0x6000080")]
	private override IEnumerator<KVPair`2<TKey, TValue>> System.Collections.Generic.IEnumerable<Unity.Collections.KVPair<TKey,TValue>>.GetEnumerator() { }

	[Address(RVA = "0x107F8E8", Offset = "0x107F8E8", Length = "0x34")]
	[Token(Token = "0x6000081")]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

