namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000015")]
internal class ComponentRegistry : IComponentRegistry
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000003")]
	private readonly Dictionary<Int32, IServiceComponent> <ComponentTypeHashToInstance>k__BackingField; //Field offset: 0x10

	[NotNull]
	[Token(Token = "0x17000005")]
	internal Dictionary<Int32, IServiceComponent> ComponentTypeHashToInstance
	{
		[Address(RVA = "0x199B78C", Offset = "0x199B78C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000012")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x199B794", Offset = "0x199B794", Length = "0x80")]
	[Token(Token = "0x6000013")]
	public ComponentRegistry() { }

	[Address(RVA = "0x199B78C", Offset = "0x199B78C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000012")]
	internal Dictionary<Int32, IServiceComponent> get_ComponentTypeHashToInstance() { }

	[Address(RVA = "0xF08014", Offset = "0xF08014", Length = "0x238")]
	[Token(Token = "0x6000015")]
	public override TComponent GetServiceComponent() { }

	[Address(RVA = "0x199B814", Offset = "0x199B814", Length = "0xCC")]
	[Token(Token = "0x6000016")]
	private bool IsComponentTypeRegistered(int componentTypeHash) { }

	[Address(RVA = "0xF0824C", Offset = "0xF0824C", Length = "0x2DC")]
	[Token(Token = "0x6000014")]
	public override void RegisterServiceComponent(TComponent component) { }

	[Address(RVA = "0x199B8E0", Offset = "0x199B8E0", Length = "0x88")]
	[Token(Token = "0x6000017")]
	public override void ResetProvidedComponents(IDictionary<Int32, IServiceComponent> componentTypeHashToInstance) { }

}

