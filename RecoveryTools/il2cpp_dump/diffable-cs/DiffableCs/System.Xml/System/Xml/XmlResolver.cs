namespace System.Xml;

[Token(Token = "0x20000E2")]
public abstract class XmlResolver
{

	[Address(RVA = "0x165C9C8", Offset = "0x165C9C8", Length = "0x8")]
	[Token(Token = "0x6000B8D")]
	protected XmlResolver() { }

	[Token(Token = "0x6000B89")]
	public abstract object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn) { }

	[Address(RVA = "0x165C990", Offset = "0x165C990", Length = "0x38")]
	[Token(Token = "0x6000B8C")]
	public override Task<Object> GetEntityAsync(Uri absoluteUri, string role, Type ofObjectToReturn) { }

	[Address(RVA = "0x165C690", Offset = "0x165C690", Length = "0x1C8")]
	[Token(Token = "0x6000B8A")]
	public override Uri ResolveUri(Uri baseUri, string relativeUri) { }

	[Address(RVA = "0x165C858", Offset = "0x165C858", Length = "0x138")]
	[Token(Token = "0x6000B8B")]
	public override bool SupportsType(Uri absoluteUri, Type type) { }

}

