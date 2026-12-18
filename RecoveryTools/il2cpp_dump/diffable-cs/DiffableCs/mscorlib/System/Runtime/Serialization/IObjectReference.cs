namespace System.Runtime.Serialization;

[Token(Token = "0x20003AB")]
public interface IObjectReference
{

	[Token(Token = "0x6001CD7")]
	public object GetRealObject(StreamingContext context) { }

}

