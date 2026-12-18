namespace UnityEngine.UIElements;

[Obsolete("UxmlRootElementFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x2000484")]
public class UxmlRootElementFactory : UxmlFactory<VisualElement, UxmlRootElementTraits>
{

	[Token(Token = "0x17000913")]
	public virtual string uxmlName
	{
		[Address(RVA = "0x1BAB2E4", Offset = "0x1BAB2E4", Length = "0x40")]
		[Token(Token = "0x6002228")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000914")]
	public virtual string uxmlQualifiedName
	{
		[Address(RVA = "0x1BAB324", Offset = "0x1BAB324", Length = "0x74")]
		[Token(Token = "0x6002229")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1BAB3A0", Offset = "0x1BAB3A0", Length = "0x48")]
	[Token(Token = "0x600222B")]
	public UxmlRootElementFactory() { }

	[Address(RVA = "0x1BAB398", Offset = "0x1BAB398", Length = "0x8")]
	[Token(Token = "0x600222A")]
	public virtual VisualElement Create(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x1BAB2E4", Offset = "0x1BAB2E4", Length = "0x40")]
	[Token(Token = "0x6002228")]
	public virtual string get_uxmlName() { }

	[Address(RVA = "0x1BAB324", Offset = "0x1BAB324", Length = "0x74")]
	[Token(Token = "0x6002229")]
	public virtual string get_uxmlQualifiedName() { }

}

