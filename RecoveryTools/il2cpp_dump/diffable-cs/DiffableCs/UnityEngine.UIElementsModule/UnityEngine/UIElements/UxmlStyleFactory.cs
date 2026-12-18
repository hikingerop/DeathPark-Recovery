namespace UnityEngine.UIElements;

[Obsolete("UxmlStyleFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
[Token(Token = "0x2000486")]
public class UxmlStyleFactory : UxmlFactory<VisualElement, UxmlStyleTraits>
{

	[Token(Token = "0x17000915")]
	public virtual string uxmlName
	{
		[Address(RVA = "0x1BAB4C8", Offset = "0x1BAB4C8", Length = "0x40")]
		[Token(Token = "0x600222D")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000916")]
	public virtual string uxmlQualifiedName
	{
		[Address(RVA = "0x1BAB508", Offset = "0x1BAB508", Length = "0x74")]
		[Token(Token = "0x600222E")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1BAB584", Offset = "0x1BAB584", Length = "0x48")]
	[Token(Token = "0x6002230")]
	public UxmlStyleFactory() { }

	[Address(RVA = "0x1BAB57C", Offset = "0x1BAB57C", Length = "0x8")]
	[Token(Token = "0x600222F")]
	public virtual VisualElement Create(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x1BAB4C8", Offset = "0x1BAB4C8", Length = "0x40")]
	[Token(Token = "0x600222D")]
	public virtual string get_uxmlName() { }

	[Address(RVA = "0x1BAB508", Offset = "0x1BAB508", Length = "0x74")]
	[Token(Token = "0x600222E")]
	public virtual string get_uxmlQualifiedName() { }

}

