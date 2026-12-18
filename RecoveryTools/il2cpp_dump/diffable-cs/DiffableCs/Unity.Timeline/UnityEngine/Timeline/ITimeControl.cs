namespace UnityEngine.Timeline;

[Token(Token = "0x2000059")]
public interface ITimeControl
{

	[Token(Token = "0x60002F5")]
	public void OnControlTimeStart() { }

	[Token(Token = "0x60002F6")]
	public void OnControlTimeStop() { }

	[Token(Token = "0x60002F4")]
	public void SetTime(double time) { }

}

