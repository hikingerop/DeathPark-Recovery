namespace Unity.Services.Core.Internal;

[Token(Token = "0x200002D")]
internal interface IPackageRegistry
{

	[CanBeNull]
	[Token(Token = "0x17000011")]
	public DependencyTree Tree
	{
		[Token(Token = "0x6000066")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000066")]
	public DependencyTree get_Tree() { }

	[Token(Token = "0x6000068")]
	public void RegisterDependency(int packageTypeHash) { }

	[Token(Token = "0x6000069")]
	public void RegisterOptionalDependency(int packageTypeHash) { }

	[Token(Token = "0x6000067")]
	public CoreRegistration RegisterPackage(TPackage package) { }

	[Token(Token = "0x600006A")]
	public void RegisterProvision(int packageTypeHash) { }

}

