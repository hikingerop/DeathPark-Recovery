namespace System.ComponentModel.Design;

[Token(Token = "0x2000172")]
public interface IDesignerHost : IServiceProvider
{

	[Token(Token = "0x60008FE")]
	public IDesigner GetDesigner(IComponent component) { }

}

