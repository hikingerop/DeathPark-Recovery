namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000018")]
public sealed class CorePackageRegistry
{
	[CompilerGenerated]
	[Token(Token = "0x4000005")]
	private static CorePackageRegistry <Instance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000006")]
	private IPackageRegistry <Registry>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000007")]
	public internal static CorePackageRegistry Instance
	{
		[Address(RVA = "0x199B9E4", Offset = "0x199B9E4", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000020")]
		 get { } //Length: 72
		[Address(RVA = "0x199BA2C", Offset = "0x199BA2C", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000021")]
		internal set { } //Length: 76
	}

	[Token(Token = "0x17000008")]
	internal IPackageRegistry Registry
	{
		[Address(RVA = "0x199BA78", Offset = "0x199BA78", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000022")]
		internal get { } //Length: 8
		[Address(RVA = "0x199BA80", Offset = "0x199BA80", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000023")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x199BA88", Offset = "0x199BA88", Length = "0x94")]
	[Token(Token = "0x6000024")]
	internal CorePackageRegistry() { }

	[Address(RVA = "0x199B9E4", Offset = "0x199B9E4", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000020")]
	public static CorePackageRegistry get_Instance() { }

	[Address(RVA = "0x199BA78", Offset = "0x199BA78", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000022")]
	internal IPackageRegistry get_Registry() { }

	[Address(RVA = "0x199BC94", Offset = "0x199BC94", Length = "0x8C")]
	[Token(Token = "0x6000026")]
	internal void Lock() { }

	[Address(RVA = "0xF0AD48", Offset = "0xF0AD48", Length = "0x14C")]
	[Token(Token = "0x6000025")]
	public CoreRegistration Register(TPackage package) { }

	[Address(RVA = "0x199BA2C", Offset = "0x199BA2C", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000021")]
	internal static void set_Instance(CorePackageRegistry value) { }

	[Address(RVA = "0x199BA80", Offset = "0x199BA80", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000023")]
	internal void set_Registry(IPackageRegistry value) { }

}

