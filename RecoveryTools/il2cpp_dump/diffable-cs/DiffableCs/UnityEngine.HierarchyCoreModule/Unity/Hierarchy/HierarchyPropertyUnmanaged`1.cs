namespace Unity.Hierarchy;

[IsReadOnly]
[Token(Token = "0x200000F")]
public struct HierarchyPropertyUnmanaged : IEquatable<HierarchyPropertyUnmanaged`1<T>>, IHierarchyProperty<T>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000022")]
	private readonly Hierarchy m_Hierarchy; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000023")]
	internal readonly HierarchyPropertyId m_Property; //Field offset: 0x0

	[Address(RVA = "0xFF9338", Offset = "0xFF9338", Length = "0xC8")]
	[Token(Token = "0x6000038")]
	internal HierarchyPropertyUnmanaged`1(Hierarchy hierarchy, in HierarchyPropertyId property) { }

	[Address(RVA = "0xFF96E0", Offset = "0xFF96E0", Length = "0x44")]
	[ExcludeFromDocs]
	[Token(Token = "0x600003B")]
	public override bool Equals(HierarchyPropertyUnmanaged<T> other) { }

	[Address(RVA = "0xFF9730", Offset = "0xFF9730", Length = "0x118")]
	[ExcludeFromDocs]
	[Token(Token = "0x600003D")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0xFF9848", Offset = "0xFF9848", Length = "0xC")]
	[ExcludeFromDocs]
	[Token(Token = "0x600003E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0xFF94F8", Offset = "0xFF94F8", Length = "0x1E8")]
	[Token(Token = "0x600003A")]
	public T GetValue(in HierarchyNode node) { }

	[Address(RVA = "0xFF9400", Offset = "0xFF9400", Length = "0xF8")]
	[Token(Token = "0x6000039")]
	public void SetValue(in HierarchyNode node, T value) { }

	[Address(RVA = "0xFF9724", Offset = "0xFF9724", Length = "0xC")]
	[ExcludeFromDocs]
	[Token(Token = "0x600003C")]
	public virtual string ToString() { }

	[Address(RVA = "0xFF9854", Offset = "0xFF9854", Length = "0xE4")]
	[Token(Token = "0x600003F")]
	private override T Unity.Hierarchy.IHierarchyProperty<T>.GetValue(in HierarchyNode node) { }

	[Address(RVA = "0xFF9938", Offset = "0xFF9938", Length = "0xE8")]
	[Token(Token = "0x6000040")]
	private override void Unity.Hierarchy.IHierarchyProperty<T>.SetValue(in HierarchyNode node, T value) { }

}

