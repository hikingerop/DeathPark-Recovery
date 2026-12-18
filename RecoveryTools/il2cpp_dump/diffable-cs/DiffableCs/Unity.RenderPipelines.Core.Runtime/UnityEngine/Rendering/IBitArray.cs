namespace UnityEngine.Rendering;

[DefaultMember("Item")]
[Token(Token = "0x20001A3")]
public interface IBitArray
{

	[Token(Token = "0x17000183")]
	public bool allFalse
	{
		[Token(Token = "0x6000BFA")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000184")]
	public bool allTrue
	{
		[Token(Token = "0x6000BFB")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000182")]
	public uint capacity
	{
		[Token(Token = "0x6000BF9")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000186")]
	public string humanizedData
	{
		[Token(Token = "0x6000BFE")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000185")]
	public bool Item
	{
		[Token(Token = "0x6000BFC")]
		 get { } //Length: 0
		[Token(Token = "0x6000BFD")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6000BFF")]
	public IBitArray BitAnd(IBitArray other) { }

	[Token(Token = "0x6000C01")]
	public IBitArray BitNot() { }

	[Token(Token = "0x6000C00")]
	public IBitArray BitOr(IBitArray other) { }

	[Token(Token = "0x6000BFA")]
	public bool get_allFalse() { }

	[Token(Token = "0x6000BFB")]
	public bool get_allTrue() { }

	[Token(Token = "0x6000BF9")]
	public uint get_capacity() { }

	[Token(Token = "0x6000BFE")]
	public string get_humanizedData() { }

	[Token(Token = "0x6000BFC")]
	public bool get_Item(uint index) { }

	[Token(Token = "0x6000BFD")]
	public void set_Item(uint index, bool value) { }

}

