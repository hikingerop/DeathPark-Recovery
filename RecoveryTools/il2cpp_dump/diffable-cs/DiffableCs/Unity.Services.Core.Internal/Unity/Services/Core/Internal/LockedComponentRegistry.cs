namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000017")]
internal class LockedComponentRegistry : IComponentRegistry
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000004")]
	private readonly IComponentRegistry <Registry>k__BackingField; //Field offset: 0x10

	[NotNull]
	[Token(Token = "0x17000006")]
	internal IComponentRegistry Registry
	{
		[Address(RVA = "0x199B968", Offset = "0x199B968", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600001B")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x199B970", Offset = "0x199B970", Length = "0x28")]
	[Token(Token = "0x600001C")]
	public LockedComponentRegistry(IComponentRegistry registryToLock) { }

	[Address(RVA = "0x199B968", Offset = "0x199B968", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600001B")]
	internal IComponentRegistry get_Registry() { }

	[Address(RVA = "0xF3C010", Offset = "0xF3C010", Length = "0x134")]
	[Token(Token = "0x600001E")]
	public override TComponent GetServiceComponent() { }

	[Address(RVA = "0xF3C144", Offset = "0xF3C144", Length = "0x48")]
	[Token(Token = "0x600001D")]
	public override void RegisterServiceComponent(TComponent component) { }

	[Address(RVA = "0x199B998", Offset = "0x199B998", Length = "0x4C")]
	[Token(Token = "0x600001F")]
	public override void ResetProvidedComponents(IDictionary<Int32, IServiceComponent> componentTypeHashToInstance) { }

}

