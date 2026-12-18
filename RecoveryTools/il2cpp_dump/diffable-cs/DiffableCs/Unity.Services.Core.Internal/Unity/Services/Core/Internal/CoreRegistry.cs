namespace Unity.Services.Core.Internal;

[Token(Token = "0x200001A")]
public sealed class CoreRegistry
{
	[CompilerGenerated]
	[Token(Token = "0x4000009")]
	private static CoreRegistry <Instance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400000A")]
	private readonly string <InstanceId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400000B")]
	private ServicesType <Type>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000C")]
	private InitializationOptions <Options>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000D")]
	private IPackageRegistry <PackageRegistry>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400000E")]
	private IComponentRegistry <ComponentRegistry>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400000F")]
	private IServiceRegistry <ServiceRegistry>k__BackingField; //Field offset: 0x38

	[NotNull]
	[Token(Token = "0x1700000D")]
	internal IComponentRegistry ComponentRegistry
	{
		[Address(RVA = "0x199BE10", Offset = "0x199BE10", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000032")]
		internal get { } //Length: 8
		[Address(RVA = "0x199BE18", Offset = "0x199BE18", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000033")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000009")]
	public internal static CoreRegistry Instance
	{
		[Address(RVA = "0x199BD54", Offset = "0x199BD54", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600002B")]
		 get { } //Length: 72
		[Address(RVA = "0x199BD9C", Offset = "0x199BD9C", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x600002C")]
		internal set { } //Length: 76
	}

	[Token(Token = "0x1700000B")]
	internal InitializationOptions Options
	{
		[Address(RVA = "0x199BDF8", Offset = "0x199BDF8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002F")]
		internal get { } //Length: 8
	}

	[NotNull]
	[Token(Token = "0x1700000C")]
	internal IPackageRegistry PackageRegistry
	{
		[Address(RVA = "0x199BE00", Offset = "0x199BE00", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000030")]
		internal get { } //Length: 8
		[Address(RVA = "0x199BE08", Offset = "0x199BE08", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000031")]
		private set { } //Length: 8
	}

	[NotNull]
	[Token(Token = "0x1700000E")]
	private IServiceRegistry ServiceRegistry
	{
		[Address(RVA = "0x199BE20", Offset = "0x199BE20", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000034")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700000A")]
	internal ServicesType Type
	{
		[Address(RVA = "0x199BDE8", Offset = "0x199BDE8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002D")]
		internal get { } //Length: 8
		[Address(RVA = "0x199BDF0", Offset = "0x199BDF0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600002E")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x199BE28", Offset = "0x199BE28", Length = "0xB0")]
	[Token(Token = "0x6000035")]
	internal CoreRegistry(IPackageRegistry packageRegistry, ServicesType type = 0, string instanceId = null) { }

	[Address(RVA = "0x199BE10", Offset = "0x199BE10", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000032")]
	internal IComponentRegistry get_ComponentRegistry() { }

	[Address(RVA = "0x199BD54", Offset = "0x199BD54", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600002B")]
	public static CoreRegistry get_Instance() { }

	[Address(RVA = "0x199BDF8", Offset = "0x199BDF8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002F")]
	internal InitializationOptions get_Options() { }

	[Address(RVA = "0x199BE00", Offset = "0x199BE00", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000030")]
	internal IPackageRegistry get_PackageRegistry() { }

	[Address(RVA = "0x199BDE8", Offset = "0x199BDE8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002D")]
	internal ServicesType get_Type() { }

	[Address(RVA = "0xF0B0D4", Offset = "0xF0B0D4", Length = "0x134")]
	[Token(Token = "0x6000038")]
	public TComponent GetServiceComponent() { }

	[Address(RVA = "0x199BF58", Offset = "0x199BF58", Length = "0x8C")]
	[Token(Token = "0x6000039")]
	internal void LockComponentRegistration() { }

	[Address(RVA = "0xF0B208", Offset = "0xF0B208", Length = "0x14C")]
	[Token(Token = "0x6000036")]
	public CoreRegistration RegisterPackage(TPackage package) { }

	[Address(RVA = "0xF0B354", Offset = "0xF0B354", Length = "0x148")]
	[Token(Token = "0x6000037")]
	public void RegisterServiceComponent(TComponent component) { }

	[Address(RVA = "0x199BE18", Offset = "0x199BE18", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000033")]
	private void set_ComponentRegistry(IComponentRegistry value) { }

	[Address(RVA = "0x199BD9C", Offset = "0x199BD9C", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x600002C")]
	internal static void set_Instance(CoreRegistry value) { }

	[Address(RVA = "0x199BE08", Offset = "0x199BE08", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000031")]
	private void set_PackageRegistry(IPackageRegistry value) { }

	[Address(RVA = "0x199BE20", Offset = "0x199BE20", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000034")]
	private void set_ServiceRegistry(IServiceRegistry value) { }

	[Address(RVA = "0x199BDF0", Offset = "0x199BDF0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600002E")]
	private void set_Type(ServicesType value) { }

}

