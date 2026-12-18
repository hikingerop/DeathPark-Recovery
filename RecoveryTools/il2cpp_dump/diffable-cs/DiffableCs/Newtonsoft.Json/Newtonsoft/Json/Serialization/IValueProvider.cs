namespace Newtonsoft.Json.Serialization;

[NullableContext(1)]
[Token(Token = "0x20000B1")]
public interface IValueProvider
{

	[Token(Token = "0x6000468")]
	public object GetValue(object target) { }

	[Token(Token = "0x6000467")]
	public void SetValue(object target, object value) { }

}

