namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x200004E")]
internal interface IWrappedDictionary : IDictionary, ICollection, IEnumerable
{

	[Nullable(1)]
	[Token(Token = "0x17000064")]
	public object UnderlyingDictionary
	{
		[NullableContext(1)]
		[Token(Token = "0x6000251")]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	[Token(Token = "0x6000251")]
	public object get_UnderlyingDictionary() { }

}

