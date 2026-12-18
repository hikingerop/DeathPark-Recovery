namespace UnityEngine.Purchasing.Interfaces;

[NullableContext(2)]
[Token(Token = "0x200008B")]
internal interface IGoogleLastKnownProductService
{

	[Token(Token = "0x17000013")]
	public string LastKnownOldProductId
	{
		[Token(Token = "0x600026D")]
		 get { } //Length: 0
		[Token(Token = "0x600026E")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000014")]
	public string LastKnownProductId
	{
		[Token(Token = "0x600026F")]
		 get { } //Length: 0
		[Token(Token = "0x6000270")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000015")]
	public Nullable<GooglePlayReplacementMode> LastKnownReplacementMode
	{
		[Token(Token = "0x6000271")]
		 get { } //Length: 0
		[Token(Token = "0x6000272")]
		 set { } //Length: 0
	}

	[Token(Token = "0x600026D")]
	public string get_LastKnownOldProductId() { }

	[Token(Token = "0x600026F")]
	public string get_LastKnownProductId() { }

	[Token(Token = "0x6000271")]
	public Nullable<GooglePlayReplacementMode> get_LastKnownReplacementMode() { }

	[Token(Token = "0x600026E")]
	public void set_LastKnownOldProductId(string value) { }

	[Token(Token = "0x6000270")]
	public void set_LastKnownProductId(string value) { }

	[Token(Token = "0x6000272")]
	public void set_LastKnownReplacementMode(Nullable<GooglePlayReplacementMode> value) { }

}

