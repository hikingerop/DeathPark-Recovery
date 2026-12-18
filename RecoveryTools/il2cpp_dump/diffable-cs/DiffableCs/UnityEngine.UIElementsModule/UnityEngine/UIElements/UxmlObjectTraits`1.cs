namespace UnityEngine.UIElements;

[Obsolete("UxmlObjectTraits<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x20004B0")]
internal abstract class UxmlObjectTraits : BaseUxmlTraits
{

	[Address(RVA = "0x10843E8", Offset = "0x10843E8", Length = "0x8")]
	[Token(Token = "0x60022AB")]
	protected UxmlObjectTraits`1() { }

	[Address(RVA = "0x10843E4", Offset = "0x10843E4", Length = "0x4")]
	[Token(Token = "0x60022AA")]
	public override void Init(ref T obj, IUxmlAttributes bag, CreationContext cc) { }

}

