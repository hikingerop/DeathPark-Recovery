namespace UnityEngine.Rendering;

[Obsolete("This class is no longer necessary for APV implementation.")]
[Token(Token = "0x2000137")]
public class ProbeVolumeSceneData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005D4")]
	internal object parentAsset; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[FormerlySerializedAs("sceneBounds")]
	[Obsolete("This data is now serialized directly in the baking set asset")]
	[SerializeField]
	[Token(Token = "0x40005D5")]
	internal SerializedDictionary<String, Bounds> obsoleteSceneBounds; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("hasProbeVolumes")]
	[Obsolete("This data is now serialized directly in the baking set asset")]
	[SerializeField]
	[Token(Token = "0x40005D6")]
	internal SerializedDictionary<String, Boolean> obsoleteHasProbeVolumes; //Field offset: 0x20

	[Address(RVA = "0x1924068", Offset = "0x1924068", Length = "0x28")]
	[Token(Token = "0x60009FB")]
	public ProbeVolumeSceneData(object parentAsset) { }

	[Address(RVA = "0x1924090", Offset = "0x1924090", Length = "0x8")]
	[Obsolete]
	[Token(Token = "0x60009FC")]
	public void SetParentObject(object parent) { }

}

