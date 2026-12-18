namespace UnityEngine.UIElements;

[Token(Token = "0x2000251")]
public interface IFocusRing
{

	[Token(Token = "0x600101C")]
	public FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e) { }

	[Token(Token = "0x600101D")]
	public Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction) { }

}

