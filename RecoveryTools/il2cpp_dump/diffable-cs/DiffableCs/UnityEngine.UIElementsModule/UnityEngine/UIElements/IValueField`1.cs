namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x2000159")]
public interface IValueField
{

	[Token(Token = "0x170001C9")]
	public T value
	{
		[Token(Token = "0x6000A78")]
		 get { } //Length: 0
		[Token(Token = "0x6000A79")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6000A7A")]
	public void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, T startValue) { }

	[Token(Token = "0x6000A78")]
	public T get_value() { }

	[Token(Token = "0x6000A79")]
	public void set_value(T value) { }

	[Token(Token = "0x6000A7B")]
	public void StartDragging() { }

	[Token(Token = "0x6000A7C")]
	public void StopDragging() { }

}

