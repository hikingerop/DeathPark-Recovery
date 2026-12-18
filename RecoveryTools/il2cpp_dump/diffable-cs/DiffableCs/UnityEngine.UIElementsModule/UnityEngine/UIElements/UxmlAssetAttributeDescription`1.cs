namespace UnityEngine.UIElements;

[Token(Token = "0x200048F")]
public class UxmlAssetAttributeDescription : TypedUxmlAttributeDescription<T>
{

	[Address(RVA = "0x1081080", Offset = "0x1081080", Length = "0x8C")]
	[Token(Token = "0x6002241")]
	public UxmlAssetAttributeDescription`1() { }

	[Address(RVA = "0x108110C", Offset = "0x108110C", Length = "0xF4")]
	[Token(Token = "0x6002242")]
	public virtual T GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x1081200", Offset = "0x1081200", Length = "0x10C")]
	[Token(Token = "0x6002243")]
	public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, out T value) { }

}

