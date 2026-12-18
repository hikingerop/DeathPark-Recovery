namespace UnityEngine.UIElements;

[Obsolete("UxmlTemplateFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x2000488")]
public class UxmlTemplateFactory : UxmlFactory<VisualElement, UxmlTemplateTraits>
{

	[Token(Token = "0x17000917")]
	public virtual string uxmlName
	{
		[Address(RVA = "0x1BAB6C0", Offset = "0x1BAB6C0", Length = "0x40")]
		[Token(Token = "0x6002232")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000918")]
	public virtual string uxmlQualifiedName
	{
		[Address(RVA = "0x1BAB700", Offset = "0x1BAB700", Length = "0x74")]
		[Token(Token = "0x6002233")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1BAB77C", Offset = "0x1BAB77C", Length = "0x48")]
	[Token(Token = "0x6002235")]
	public UxmlTemplateFactory() { }

	[Address(RVA = "0x1BAB774", Offset = "0x1BAB774", Length = "0x8")]
	[Token(Token = "0x6002234")]
	public virtual VisualElement Create(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x1BAB6C0", Offset = "0x1BAB6C0", Length = "0x40")]
	[Token(Token = "0x6002232")]
	public virtual string get_uxmlName() { }

	[Address(RVA = "0x1BAB700", Offset = "0x1BAB700", Length = "0x74")]
	[Token(Token = "0x6002233")]
	public virtual string get_uxmlQualifiedName() { }

}

