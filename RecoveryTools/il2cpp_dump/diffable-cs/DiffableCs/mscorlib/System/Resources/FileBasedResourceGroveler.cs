namespace System.Resources;

[Token(Token = "0x2000490")]
internal class FileBasedResourceGroveler : IResourceGroveler
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001216")]
	private ResourceManagerMediator _mediator; //Field offset: 0x10

	[Address(RVA = "0x11DEFA8", Offset = "0x11DEFA8", Length = "0x28")]
	[Token(Token = "0x60020E6")]
	public FileBasedResourceGroveler(ResourceManagerMediator mediator) { }

}

