namespace UnityEngine.UIElements;

[Token(Token = "0x200028D")]
public interface IPanel : IDisposable
{

	[Token(Token = "0x1700033E")]
	public ContextType contextType
	{
		[Token(Token = "0x600116E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700033D")]
	public EventDispatcher dispatcher
	{
		[Token(Token = "0x600116D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700033F")]
	public FocusController focusController
	{
		[Token(Token = "0x600116F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700033C")]
	public VisualElement visualTree
	{
		[Token(Token = "0x600116C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600116E")]
	public ContextType get_contextType() { }

	[Token(Token = "0x600116D")]
	public EventDispatcher get_dispatcher() { }

	[Token(Token = "0x600116F")]
	public FocusController get_focusController() { }

	[Token(Token = "0x600116C")]
	public VisualElement get_visualTree() { }

}

