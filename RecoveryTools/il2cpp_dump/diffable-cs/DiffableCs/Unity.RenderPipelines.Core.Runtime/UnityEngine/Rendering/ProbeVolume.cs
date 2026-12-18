namespace UnityEngine.Rendering;

[AddComponentMenu("Rendering/Adaptive Probe Volume")]
[ExecuteAlways]
[Token(Token = "0x200011D")]
public class ProbeVolume : MonoBehaviour
{
	[Token(Token = "0x200011E")]
	internal enum Mode
	{
		Global = 0,
		Scene = 1,
		Local = 2,
	}

	[Token(Token = "0x200011F")]
	private enum Version
	{
		Initial = 0,
		LocalMode = 1,
		InvertOverrideLevels = 2,
		Count = 3,
	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400052A")]
	[Tooltip("When set to Global this Probe Volume considers all renderers with Contribute Global Illumination enabled. Local only considers renderers in the scene.\nThis list updates every time the Scene is saved or the lighting is baked.")]
	public Mode mode; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400052B")]
	public Vector3 size; //Field offset: 0x24
	[FieldOffset(Offset = "0x30")]
	[HideInInspector]
	[Min(0)]
	[Token(Token = "0x400052C")]
	public bool overrideRendererFilters; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[HideInInspector]
	[Min(0)]
	[Token(Token = "0x400052D")]
	public float minRendererVolumeSize; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400052E")]
	public LayerMask objectLayerMask; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[HideInInspector]
	[Token(Token = "0x400052F")]
	public int lowestSubdivLevelOverride; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[HideInInspector]
	[Token(Token = "0x4000530")]
	public int highestSubdivLevelOverride; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[HideInInspector]
	[Token(Token = "0x4000531")]
	public bool overridesSubdivLevels; //Field offset: 0x44
	[FieldOffset(Offset = "0x45")]
	[SerializeField]
	[Token(Token = "0x4000532")]
	internal bool mightNeedRebaking; //Field offset: 0x45
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x4000533")]
	internal Matrix4x4 cachedTransform; //Field offset: 0x48
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[Token(Token = "0x4000534")]
	internal int cachedHashCode; //Field offset: 0x88
	[FieldOffset(Offset = "0x8C")]
	[HideInInspector]
	[Token(Token = "0x4000535")]
	[Tooltip("Whether Unity should fill empty space between renderers with bricks at the highest subdivision level.")]
	public bool fillEmptySpaces; //Field offset: 0x8C
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	[Token(Token = "0x4000536")]
	private Version version; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[Obsolete("Use mode instead")]
	[SerializeField]
	[Token(Token = "0x4000537")]
	public bool globalVolume; //Field offset: 0x94

	[Address(RVA = "0x191D3F4", Offset = "0x191D3F4", Length = "0x54")]
	[Token(Token = "0x600098E")]
	public ProbeVolume() { }

	[Address(RVA = "0x191D3C0", Offset = "0x191D3C0", Length = "0x34")]
	[Token(Token = "0x600098D")]
	private void Awake() { }

}

