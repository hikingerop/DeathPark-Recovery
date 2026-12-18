namespace Tayx.Graphy.UI;

[Token(Token = "0x200001B")]
public interface IModifiableState
{

	[Token(Token = "0x600009A")]
	public void SetState(ModuleState newState, bool silentUpdate) { }

}

