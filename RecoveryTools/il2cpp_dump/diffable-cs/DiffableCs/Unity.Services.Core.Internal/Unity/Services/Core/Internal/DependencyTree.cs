namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000020")]
internal class DependencyTree
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000027")]
	public readonly Dictionary<Int32, IInitializablePackage> PackageTypeHashToInstance; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000028")]
	public readonly Dictionary<Int32, Int32> ComponentTypeHashToPackageTypeHash; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000029")]
	public readonly Dictionary<Int32, List`1<Int32>> PackageTypeHashToComponentTypeHashDependencies; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400002A")]
	public readonly Dictionary<Int32, IServiceComponent> ComponentTypeHashToInstance; //Field offset: 0x28

	[Address(RVA = "0x199BB1C", Offset = "0x199BB1C", Length = "0x150")]
	[Token(Token = "0x6000047")]
	internal DependencyTree() { }

	[Address(RVA = "0x199D358", Offset = "0x199D358", Length = "0x40")]
	[Token(Token = "0x6000048")]
	internal DependencyTree(Dictionary<Int32, IInitializablePackage> packageToInstance, Dictionary<Int32, Int32> componentToPackage, Dictionary<Int32, List`1<Int32>> packageToComponentDependencies, Dictionary<Int32, IServiceComponent> componentToInstance) { }

}

