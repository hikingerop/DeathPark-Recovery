namespace Newtonsoft.Json.Utilities;

[Token(Token = "0x2000043")]
internal interface IWrappedCollection : IList, ICollection, IEnumerable
{

	[Nullable(1)]
	[Token(Token = "0x1700005A")]
	public object UnderlyingCollection
	{
		[NullableContext(1)]
		[Token(Token = "0x60001F4")]
		 get { } //Length: 0
	}

	[NullableContext(1)]
	[Token(Token = "0x60001F4")]
	public object get_UnderlyingCollection() { }

}

