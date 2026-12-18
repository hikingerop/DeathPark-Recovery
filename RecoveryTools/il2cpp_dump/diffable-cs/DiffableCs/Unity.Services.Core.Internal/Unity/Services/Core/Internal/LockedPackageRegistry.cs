namespace Unity.Services.Core.Internal;

[Token(Token = "0x200002E")]
internal class LockedPackageRegistry : IPackageRegistry
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000036")]
	private readonly IPackageRegistry <Registry>k__BackingField; //Field offset: 0x10

	[NotNull]
	[Token(Token = "0x17000012")]
	internal IPackageRegistry Registry
	{
		[Address(RVA = "0x199FBB4", Offset = "0x199FBB4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600006B")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000013")]
	public override DependencyTree Tree
	{
		[Address(RVA = "0x199FBBC", Offset = "0x199FBBC", Length = "0xA0")]
		[Token(Token = "0x600006D")]
		 get { } //Length: 160
	}

	[Address(RVA = "0x199BD20", Offset = "0x199BD20", Length = "0x28")]
	[Token(Token = "0x600006C")]
	public LockedPackageRegistry(IPackageRegistry registryToLock) { }

	[Address(RVA = "0x199FBB4", Offset = "0x199FBB4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600006B")]
	internal IPackageRegistry get_Registry() { }

	[Address(RVA = "0x199FBBC", Offset = "0x199FBBC", Length = "0xA0")]
	[Token(Token = "0x600006D")]
	public override DependencyTree get_Tree() { }

	[Address(RVA = "0xF3C18C", Offset = "0xF3C18C", Length = "0x48")]
	[Token(Token = "0x600006F")]
	public override void RegisterDependency(int packageTypeHash) { }

	[Address(RVA = "0xF3C1D4", Offset = "0xF3C1D4", Length = "0x48")]
	[Token(Token = "0x6000070")]
	public override void RegisterOptionalDependency(int packageTypeHash) { }

	[Address(RVA = "0xF3C21C", Offset = "0xF3C21C", Length = "0x48")]
	[Token(Token = "0x600006E")]
	public override CoreRegistration RegisterPackage(TPackage package) { }

	[Address(RVA = "0xF3C264", Offset = "0xF3C264", Length = "0x48")]
	[Token(Token = "0x6000071")]
	public override void RegisterProvision(int packageTypeHash) { }

}

