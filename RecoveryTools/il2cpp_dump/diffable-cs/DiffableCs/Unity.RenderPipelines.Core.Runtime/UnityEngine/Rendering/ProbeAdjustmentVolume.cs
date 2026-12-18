namespace UnityEngine.Rendering;

[AddComponentMenu("Rendering/Probe Adjustment Volume")]
[ExecuteAlways]
[Token(Token = "0x20000EA")]
public class ProbeAdjustmentVolume : MonoBehaviour, ISerializationCallbackReceiver
{
	[Token(Token = "0x20000EC")]
	internal enum Mode
	{
		InvalidateProbes = 0,
		OverrideValidityThreshold = 1,
		ApplyVirtualOffset = 2,
		OverrideVirtualOffsetSettings = 3,
		OverrideSkyDirection = 4,
		OverrideSampleCount = 5,
		OverrideRenderingLayerMask = 6,
		IntensityScale = 99,
	}

	[Token(Token = "0x20000ED")]
	internal enum RenderingLayerMaskOperation
	{
		Override = 0,
		Add = 1,
		Remove = 2,
	}

	[Token(Token = "0x20000EB")]
	internal enum Shape
	{
		Box = 0,
		Sphere = 1,
	}

	[Token(Token = "0x20000EE")]
	private enum Version
	{
		Initial = 0,
		Mode = 1,
		Count = 2,
	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002E5")]
	[Tooltip("Select the shape used for this Probe Adjustment Volume.")]
	public Shape shape; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Min(0)]
	[Token(Token = "0x40002E6")]
	[Tooltip("Modify the size of this Probe Adjustment Volume. This is unaffected by the GameObject's Transform's Scale property.")]
	public Vector3 size; //Field offset: 0x24
	[FieldOffset(Offset = "0x30")]
	[Min(0)]
	[Token(Token = "0x40002E7")]
	[Tooltip("Modify the radius of this Probe Adjustment Volume. This is unaffected by the GameObject's Transform's Scale property.")]
	public float radius; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40002E8")]
	public Mode mode; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Range(0.0001, 2)]
	[Token(Token = "0x40002E9")]
	[Tooltip("A multiplier applied to the intensity of probes covered by this Probe Adjustment Volume.")]
	public float intensityScale; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Range(0, 0.95)]
	[Token(Token = "0x40002EA")]
	public float overriddenDilationThreshold; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002EB")]
	public Vector3 virtualOffsetRotation; //Field offset: 0x40
	[FieldOffset(Offset = "0x4C")]
	[Min(0)]
	[Token(Token = "0x40002EC")]
	public float virtualOffsetDistance; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Range(0, 1)]
	[Token(Token = "0x40002ED")]
	[Tooltip("Determines how far Unity pushes a probe out of geometry after a ray hit.")]
	public float geometryBias; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Range(0, 0.95)]
	[Token(Token = "0x40002EE")]
	public float virtualOffsetThreshold; //Field offset: 0x54
	[FieldOffset(Offset = "0x58")]
	[Range(-0.05, 0)]
	[Token(Token = "0x40002EF")]
	[Tooltip("Distance from the probe position used to determine the origin of the sampling ray.")]
	public float rayOriginBias; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x40002F0")]
	[Tooltip("The direction for sampling the ambient probe in worldspace when using the Sky Visibility feature.")]
	public Vector3 skyDirection; //Field offset: 0x5C
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40002F1")]
	internal Vector3 skyShadingDirectionRotation; //Field offset: 0x68
	[FieldOffset(Offset = "0x74")]
	[Logarithmic(1, 1024)]
	[Token(Token = "0x40002F2")]
	[Tooltip("Number of samples for direct lighting computations.")]
	public int directSampleCount; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Logarithmic(1, 8192)]
	[Token(Token = "0x40002F3")]
	[Tooltip("Number of samples for indirect lighting computations. This includes environment samples.")]
	public int indirectSampleCount; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Min(0)]
	[Token(Token = "0x40002F4")]
	[Tooltip("Multiplier for the number of samples specified above.")]
	public int sampleCountMultiplier; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Min(0)]
	[Token(Token = "0x40002F5")]
	[Tooltip("Maximum number of bounces for indirect lighting.")]
	public int maxBounces; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Logarithmic(1, 8192)]
	[Token(Token = "0x40002F6")]
	public int skyOcclusionSampleCount; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Range(0, 5)]
	[Token(Token = "0x40002F7")]
	public int skyOcclusionMaxBounces; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40002F8")]
	public RenderingLayerMaskOperation renderingLayerMaskOperation; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40002F9")]
	public byte renderingLayerMask; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[SerializeField]
	[Token(Token = "0x40002FA")]
	private Version version; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Obsolete("Use mode")]
	[Token(Token = "0x40002FB")]
	public bool invalidateProbes; //Field offset: 0x98
	[FieldOffset(Offset = "0x99")]
	[Obsolete("Use mode")]
	[Token(Token = "0x40002FC")]
	public bool overrideDilationThreshold; //Field offset: 0x99

	[Address(RVA = "0x18FB064", Offset = "0x18FB064", Length = "0xC8")]
	[Token(Token = "0x60007B2")]
	public ProbeAdjustmentVolume() { }

	[Address(RVA = "0x18FF604", Offset = "0x18FF604", Length = "0x38")]
	[Token(Token = "0x60007AF")]
	private void Awake() { }

	[Address(RVA = "0x18FF654", Offset = "0x18FF654", Length = "0x14")]
	[Token(Token = "0x60007B1")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x18FF63C", Offset = "0x18FF63C", Length = "0x18")]
	[Token(Token = "0x60007B0")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

