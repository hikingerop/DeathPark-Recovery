namespace Newtonsoft.Json.Serialization;

[NullableContext(1)]
[Token(Token = "0x20000AE")]
public interface IReferenceResolver
{

	[Token(Token = "0x6000462")]
	public void AddReference(object context, string reference, object value) { }

	[Token(Token = "0x6000460")]
	public string GetReference(object context, object value) { }

	[Token(Token = "0x6000461")]
	public bool IsReferenced(object context, object value) { }

	[Token(Token = "0x600045F")]
	public object ResolveReference(object context, string reference) { }

}

