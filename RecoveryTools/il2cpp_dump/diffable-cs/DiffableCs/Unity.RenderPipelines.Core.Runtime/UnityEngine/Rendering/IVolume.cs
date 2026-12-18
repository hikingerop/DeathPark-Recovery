namespace UnityEngine.Rendering;

[Token(Token = "0x20001E1")]
public interface IVolume
{

	[Token(Token = "0x170001C6")]
	public List<Collider> colliders
	{
		[Token(Token = "0x6000DD3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170001C5")]
	public bool isGlobal
	{
		[Token(Token = "0x6000DD1")]
		 get { } //Length: 0
		[Token(Token = "0x6000DD2")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6000DD3")]
	public List<Collider> get_colliders() { }

	[Token(Token = "0x6000DD1")]
	public bool get_isGlobal() { }

	[Token(Token = "0x6000DD2")]
	public void set_isGlobal(bool value) { }

}

