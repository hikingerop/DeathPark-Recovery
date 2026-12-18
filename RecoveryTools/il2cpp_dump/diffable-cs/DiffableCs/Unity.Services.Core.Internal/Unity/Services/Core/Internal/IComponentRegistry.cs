namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000016")]
internal interface IComponentRegistry
{

	[Token(Token = "0x6000019")]
	public TComponent GetServiceComponent() { }

	[Token(Token = "0x6000018")]
	public void RegisterServiceComponent(TComponent component) { }

	[Token(Token = "0x600001A")]
	public void ResetProvidedComponents(IDictionary<Int32, IServiceComponent> componentTypeHashToInstance) { }

}

