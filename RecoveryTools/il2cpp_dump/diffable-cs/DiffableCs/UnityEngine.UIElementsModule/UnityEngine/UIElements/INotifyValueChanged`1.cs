namespace UnityEngine.UIElements;

[Token(Token = "0x20000DD")]
public interface INotifyValueChanged
{

	[Token(Token = "0x170000F8")]
	public T value
	{
		[Token(Token = "0x60006B8")]
		 get { } //Length: 0
		[Token(Token = "0x60006B9")]
		 set { } //Length: 0
	}

	[Token(Token = "0x60006B8")]
	public T get_value() { }

	[Token(Token = "0x60006B9")]
	public void set_value(T value) { }

	[Token(Token = "0x60006BA")]
	public void SetValueWithoutNotify(T newValue) { }

}

