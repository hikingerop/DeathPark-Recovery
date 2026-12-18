namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000023")]
internal struct DependencyTreeInitializeOrderSorter
{
	[Token(Token = "0x2000024")]
	private enum ExplorationMark
	{
		None = 0,
		Viewed = 1,
		Sorted = 2,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400002B")]
	public readonly DependencyTree Tree; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400002C")]
	public readonly ICollection<Int32> Target; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400002D")]
	private Dictionary<Int32, ExplorationMark> m_PackageTypeHashExplorationHistory; //Field offset: 0x10

	[Address(RVA = "0x199E9D4", Offset = "0x199E9D4", Length = "0xC")]
	[Token(Token = "0x6000051")]
	public DependencyTreeInitializeOrderSorter(DependencyTree tree, ICollection<Int32> target) { }

	[Address(RVA = "0x199F5F0", Offset = "0x199F5F0", Length = "0xF0")]
	[Token(Token = "0x600005A")]
	private IEnumerable<Int32> GetDependencyTypeHashesFor(int packageTypeHash) { }

	[Address(RVA = "0x199F068", Offset = "0x199F068", Length = "0x58")]
	[Token(Token = "0x6000058")]
	private IReadOnlyCollection<Int32> GetPackageTypeHashes() { }

	[Address(RVA = "0x199F994", Offset = "0x199F994", Length = "0xF0")]
	[Token(Token = "0x6000059")]
	private int GetPackageTypeHashFor(int componentTypeHash) { }

	[Address(RVA = "0x199F580", Offset = "0x199F580", Length = "0x70")]
	[Token(Token = "0x6000057")]
	private void MarkPackage(int packageTypeHash, ExplorationMark mark) { }

	[Address(RVA = "0x199F3C8", Offset = "0x199F3C8", Length = "0x1B8")]
	[Token(Token = "0x6000054")]
	private void RemoveUnprovidedOptionalDependencies(IList<Int32> dependencyTypeHashes) { }

	[Address(RVA = "0x199EE9C", Offset = "0x199EE9C", Length = "0x1CC")]
	[Token(Token = "0x6000053")]
	private void RemoveUnprovidedOptionalDependenciesFromTree() { }

	[Address(RVA = "0x199E9E0", Offset = "0x199E9E0", Length = "0x4BC")]
	[Token(Token = "0x6000052")]
	public void SortRegisteredPackagesIntoTarget() { }

	[Address(RVA = "0x199F0C0", Offset = "0x199F0C0", Length = "0x308")]
	[Token(Token = "0x6000055")]
	private void SortTreeThrough(int packageTypeHash) { }

	[Address(RVA = "0x199F6E0", Offset = "0x199F6E0", Length = "0x2B0")]
	[Token(Token = "0x6000056")]
	private void SortTreeThrough(IEnumerable<Int32> dependencyTypeHashes) { }

}

