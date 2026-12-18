namespace System.ComponentModel.Design;

[Token(Token = "0x2000175")]
public interface IReferenceService
{

	[Token(Token = "0x6000903")]
	public string GetName(object reference) { }

	[Token(Token = "0x6000902")]
	public object GetReference(string name) { }

	[Token(Token = "0x6000904")]
	public Object[] GetReferences(Type baseType) { }

}

