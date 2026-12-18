namespace UnityEngine.UIElements;

[Obsolete("UxmlAttributeOverridesFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x200048A")]
public class UxmlAttributeOverridesFactory : UxmlFactory<VisualElement, UxmlAttributeOverridesTraits>
{

	[Token(Token = "0x17000919")]
	public virtual string uxmlName
	{
		[Address(RVA = "0x1BAB8C0", Offset = "0x1BAB8C0", Length = "0x40")]
		[Token(Token = "0x6002237")]
		 get { } //Length: 64
	}

	[Token(Token = "0x1700091A")]
	public virtual string uxmlQualifiedName
	{
		[Address(RVA = "0x1BAB900", Offset = "0x1BAB900", Length = "0x74")]
		[Token(Token = "0x6002238")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1BAB97C", Offset = "0x1BAB97C", Length = "0x48")]
	[Token(Token = "0x600223A")]
	public UxmlAttributeOverridesFactory() { }

	[Address(RVA = "0x1BAB974", Offset = "0x1BAB974", Length = "0x8")]
	[Token(Token = "0x6002239")]
	public virtual VisualElement Create(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x1BAB8C0", Offset = "0x1BAB8C0", Length = "0x40")]
	[Token(Token = "0x6002237")]
	public virtual string get_uxmlName() { }

	[Address(RVA = "0x1BAB900", Offset = "0x1BAB900", Length = "0x74")]
	[Token(Token = "0x6002238")]
	public virtual string get_uxmlQualifiedName() { }

}

