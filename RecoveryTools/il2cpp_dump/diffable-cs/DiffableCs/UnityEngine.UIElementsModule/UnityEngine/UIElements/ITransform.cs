namespace UnityEngine.UIElements;

[Token(Token = "0x200026F")]
public interface ITransform
{

	[Token(Token = "0x17000330")]
	public Vector3 position
	{
		[Token(Token = "0x600111E")]
		 get { } //Length: 0
		[Token(Token = "0x600111F")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000331")]
	public Vector3 scale
	{
		[Token(Token = "0x6001120")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600111E")]
	public Vector3 get_position() { }

	[Token(Token = "0x6001120")]
	public Vector3 get_scale() { }

	[Token(Token = "0x600111F")]
	public void set_position(Vector3 value) { }

}

