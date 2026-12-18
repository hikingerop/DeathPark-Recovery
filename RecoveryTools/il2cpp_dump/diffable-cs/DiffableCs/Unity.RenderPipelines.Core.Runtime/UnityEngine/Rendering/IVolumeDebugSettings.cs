namespace UnityEngine.Rendering;

[Token(Token = "0x20000D0")]
public interface IVolumeDebugSettings
{

	[Token(Token = "0x170000A6")]
	public IEnumerable<Camera> cameras
	{
		[Token(Token = "0x60006E5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000A5")]
	public Camera selectedCamera
	{
		[Token(Token = "0x60006E4")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000A7")]
	public int selectedCameraIndex
	{
		[Token(Token = "0x60006E6")]
		 get { } //Length: 0
		[Token(Token = "0x60006E7")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170000A9")]
	public LayerMask selectedCameraLayerMask
	{
		[Token(Token = "0x60006E9")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000AA")]
	public Vector3 selectedCameraPosition
	{
		[Token(Token = "0x60006EA")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000A8")]
	public VolumeStack selectedCameraVolumeStack
	{
		[Token(Token = "0x60006E8")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000A4")]
	public int selectedComponent
	{
		[Token(Token = "0x60006E2")]
		 get { } //Length: 0
		[Token(Token = "0x60006E3")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170000AB")]
	public Type selectedComponentType
	{
		[Token(Token = "0x60006EB")]
		 get { } //Length: 0
		[Token(Token = "0x60006EC")]
		 set { } //Length: 0
	}

	[Token(Token = "0x60006E5")]
	public IEnumerable<Camera> get_cameras() { }

	[Token(Token = "0x60006E4")]
	public Camera get_selectedCamera() { }

	[Token(Token = "0x60006E6")]
	public int get_selectedCameraIndex() { }

	[Token(Token = "0x60006E9")]
	public LayerMask get_selectedCameraLayerMask() { }

	[Token(Token = "0x60006EA")]
	public Vector3 get_selectedCameraPosition() { }

	[Token(Token = "0x60006E8")]
	public VolumeStack get_selectedCameraVolumeStack() { }

	[Token(Token = "0x60006E2")]
	public int get_selectedComponent() { }

	[Token(Token = "0x60006EB")]
	public Type get_selectedComponentType() { }

	[Token(Token = "0x60006ED")]
	public Volume[] GetVolumes() { }

	[Token(Token = "0x60006F0")]
	public float GetVolumeWeight(Volume volume) { }

	[Token(Token = "0x60006EF")]
	public bool RefreshVolumes(Volume[] newVolumes) { }

	[Token(Token = "0x60006E7")]
	public void set_selectedCameraIndex(int value) { }

	[Token(Token = "0x60006E3")]
	public void set_selectedComponent(int value) { }

	[Token(Token = "0x60006EC")]
	public void set_selectedComponentType(Type value) { }

	[Token(Token = "0x60006EE")]
	public bool VolumeHasInfluence(Volume volume) { }

}

