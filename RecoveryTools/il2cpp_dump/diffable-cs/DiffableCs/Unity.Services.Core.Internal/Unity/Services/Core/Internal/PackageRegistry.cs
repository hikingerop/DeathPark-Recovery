namespace Unity.Services.Core.Internal;

[Token(Token = "0x200002F")]
internal class PackageRegistry : IPackageRegistry
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000037")]
	private DependencyTree <Tree>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000014")]
	public override DependencyTree Tree
	{
		[Address(RVA = "0x199FC5C", Offset = "0x199FC5C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000072")]
		 get { } //Length: 8
		[Address(RVA = "0x199FC64", Offset = "0x199FC64", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000073")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x199BC6C", Offset = "0x199BC6C", Length = "0x28")]
	[Token(Token = "0x6000074")]
	public PackageRegistry(DependencyTree tree) { }

	[Address(RVA = "0x199FC6C", Offset = "0x199FC6C", Length = "0xDC")]
	[Token(Token = "0x6000079")]
	private void AddComponentDependencyToPackage(int componentTypeHash, int packageTypeHash) { }

	[Address(RVA = "0x199FC5C", Offset = "0x199FC5C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000072")]
	public override DependencyTree get_Tree() { }

	[Address(RVA = "0xF426F8", Offset = "0xF426F8", Length = "0x81C")]
	[Token(Token = "0x6000076")]
	public override void RegisterDependency(int packageTypeHash) { }

	[Address(RVA = "0xF42F14", Offset = "0xF42F14", Length = "0x108")]
	[Token(Token = "0x6000077")]
	public override void RegisterOptionalDependency(int packageTypeHash) { }

	[Address(RVA = "0xF4301C", Offset = "0xF4301C", Length = "0x1EC")]
	[Token(Token = "0x6000075")]
	public override CoreRegistration RegisterPackage(TPackage package) { }

	[Address(RVA = "0xF43208", Offset = "0xF43208", Length = "0xBC")]
	[Token(Token = "0x6000078")]
	public override void RegisterProvision(int packageTypeHash) { }

	[Address(RVA = "0x199FC64", Offset = "0x199FC64", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000073")]
	public override void set_Tree(DependencyTree value) { }

}

