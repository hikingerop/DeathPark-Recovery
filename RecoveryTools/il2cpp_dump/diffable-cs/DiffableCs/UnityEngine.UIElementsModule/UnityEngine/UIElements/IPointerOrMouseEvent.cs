namespace UnityEngine.UIElements;

[Token(Token = "0x2000225")]
internal interface IPointerOrMouseEvent
{

	[Token(Token = "0x170002BF")]
	public int pointerId
	{
		[Token(Token = "0x6000F15")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002C0")]
	public Vector3 position
	{
		[Token(Token = "0x6000F16")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000F15")]
	public int get_pointerId() { }

	[Token(Token = "0x6000F16")]
	public Vector3 get_position() { }

}

