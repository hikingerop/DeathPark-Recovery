namespace System.Data;

[Token(Token = "0x2000076")]
public class PropertyCollection : Hashtable, ICloneable
{

	[Address(RVA = "0x149C348", Offset = "0x149C348", Length = "0x8")]
	[Token(Token = "0x600064A")]
	public PropertyCollection() { }

	[Address(RVA = "0x149C350", Offset = "0x149C350", Length = "0x8")]
	[Token(Token = "0x600064B")]
	protected PropertyCollection(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x149C358", Offset = "0x149C358", Length = "0x2CC")]
	[Token(Token = "0x600064C")]
	public virtual object Clone() { }

}

