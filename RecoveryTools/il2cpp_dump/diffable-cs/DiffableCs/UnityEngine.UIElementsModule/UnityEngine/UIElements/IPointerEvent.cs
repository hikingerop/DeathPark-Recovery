namespace UnityEngine.UIElements;

[Token(Token = "0x2000223")]
public interface IPointerEvent
{

	[Token(Token = "0x170002BB")]
	public bool actionKey
	{
		[Token(Token = "0x6000F0F")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002AF")]
	public float altitudeAngle
	{
		[Token(Token = "0x6000F03")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002BA")]
	public bool altKey
	{
		[Token(Token = "0x6000F0E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B0")]
	public float azimuthAngle
	{
		[Token(Token = "0x6000F04")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A6")]
	public int button
	{
		[Token(Token = "0x6000EFA")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002AC")]
	public int clickCount
	{
		[Token(Token = "0x6000F00")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B9")]
	public bool commandKey
	{
		[Token(Token = "0x6000F0D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B8")]
	public bool ctrlKey
	{
		[Token(Token = "0x6000F0C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002AA")]
	public Vector3 deltaPosition
	{
		[Token(Token = "0x6000EFE")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002AB")]
	public float deltaTime
	{
		[Token(Token = "0x6000EFF")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A5")]
	public bool isPrimary
	{
		[Token(Token = "0x6000EF9")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A9")]
	public Vector3 localPosition
	{
		[Token(Token = "0x6000EFD")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B6")]
	public EventModifiers modifiers
	{
		[Token(Token = "0x6000F0A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B3")]
	public PenStatus penStatus
	{
		[Token(Token = "0x6000F07")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A3")]
	public int pointerId
	{
		[Token(Token = "0x6000EF7")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A4")]
	public string pointerType
	{
		[Token(Token = "0x6000EF8")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A8")]
	public Vector3 position
	{
		[Token(Token = "0x6000EFC")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002A7")]
	public int pressedButtons
	{
		[Token(Token = "0x6000EFB")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002AD")]
	public float pressure
	{
		[Token(Token = "0x6000F01")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B4")]
	public Vector2 radius
	{
		[Token(Token = "0x6000F08")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B5")]
	public Vector2 radiusVariance
	{
		[Token(Token = "0x6000F09")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B7")]
	public bool shiftKey
	{
		[Token(Token = "0x6000F0B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002AE")]
	public float tangentialPressure
	{
		[Token(Token = "0x6000F02")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B2")]
	public Vector2 tilt
	{
		[Token(Token = "0x6000F06")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170002B1")]
	public float twist
	{
		[Token(Token = "0x6000F05")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000F0F")]
	public bool get_actionKey() { }

	[Token(Token = "0x6000F03")]
	public float get_altitudeAngle() { }

	[Token(Token = "0x6000F0E")]
	public bool get_altKey() { }

	[Token(Token = "0x6000F04")]
	public float get_azimuthAngle() { }

	[Token(Token = "0x6000EFA")]
	public int get_button() { }

	[Token(Token = "0x6000F00")]
	public int get_clickCount() { }

	[Token(Token = "0x6000F0D")]
	public bool get_commandKey() { }

	[Token(Token = "0x6000F0C")]
	public bool get_ctrlKey() { }

	[Token(Token = "0x6000EFE")]
	public Vector3 get_deltaPosition() { }

	[Token(Token = "0x6000EFF")]
	public float get_deltaTime() { }

	[Token(Token = "0x6000EF9")]
	public bool get_isPrimary() { }

	[Token(Token = "0x6000EFD")]
	public Vector3 get_localPosition() { }

	[Token(Token = "0x6000F0A")]
	public EventModifiers get_modifiers() { }

	[Token(Token = "0x6000F07")]
	public PenStatus get_penStatus() { }

	[Token(Token = "0x6000EF7")]
	public int get_pointerId() { }

	[Token(Token = "0x6000EF8")]
	public string get_pointerType() { }

	[Token(Token = "0x6000EFC")]
	public Vector3 get_position() { }

	[Token(Token = "0x6000EFB")]
	public int get_pressedButtons() { }

	[Token(Token = "0x6000F01")]
	public float get_pressure() { }

	[Token(Token = "0x6000F08")]
	public Vector2 get_radius() { }

	[Token(Token = "0x6000F09")]
	public Vector2 get_radiusVariance() { }

	[Token(Token = "0x6000F0B")]
	public bool get_shiftKey() { }

	[Token(Token = "0x6000F02")]
	public float get_tangentialPressure() { }

	[Token(Token = "0x6000F06")]
	public Vector2 get_tilt() { }

	[Token(Token = "0x6000F05")]
	public float get_twist() { }

}

