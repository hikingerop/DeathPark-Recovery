namespace System.Runtime.Serialization;

[Token(Token = "0x20003B4")]
public interface ISurrogateSelector
{

	[Token(Token = "0x6001CF7")]
	public ISerializationSurrogate GetSurrogate(Type type, StreamingContext context, out ISurrogateSelector selector) { }

}

