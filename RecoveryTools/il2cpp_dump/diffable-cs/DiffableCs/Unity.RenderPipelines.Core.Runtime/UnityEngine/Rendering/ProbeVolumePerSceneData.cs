namespace UnityEngine.Rendering;

[AddComponentMenu(null)]
[ExecuteAlways]
[Token(Token = "0x2000133")]
public class ProbeVolumePerSceneData : MonoBehaviour
{
	[Token(Token = "0x2000134")]
	public struct ObsoletePerScenarioData
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005CD")]
		public int sceneHash; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005CE")]
		public TextAsset cellDataAsset; //Field offset: 0x8
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005CF")]
		public TextAsset cellOptionalDataAsset; //Field offset: 0x10

	}

	[Token(Token = "0x2000135")]
	private struct ObsoleteSerializablePerScenarioDataItem
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005D0")]
		public string scenario; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40005D1")]
		public ObsoletePerScenarioData data; //Field offset: 0x8

	}

	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("bakingSet")]
	[SerializeField]
	[Token(Token = "0x40005C7")]
	internal ProbeVolumeBakingSet serializedBakingSet; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x40005C8")]
	internal string sceneGUID; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[FormerlySerializedAs("asset")]
	[SerializeField]
	[Token(Token = "0x40005C9")]
	internal ObsoleteProbeVolumeAsset obsoleteAsset; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[FormerlySerializedAs("cellSharedDataAsset")]
	[SerializeField]
	[Token(Token = "0x40005CA")]
	internal TextAsset obsoleteCellSharedDataAsset; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[FormerlySerializedAs("cellSupportDataAsset")]
	[SerializeField]
	[Token(Token = "0x40005CB")]
	internal TextAsset obsoleteCellSupportDataAsset; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[FormerlySerializedAs("serializedScenarios")]
	[SerializeField]
	[Token(Token = "0x40005CC")]
	private List<ObsoleteSerializablePerScenarioDataItem> obsoleteSerializedScenarios; //Field offset: 0x48

	[Token(Token = "0x17000128")]
	public ProbeVolumeBakingSet bakingSet
	{
		[Address(RVA = "0x1922CDC", Offset = "0x1922CDC", Length = "0x8")]
		[Token(Token = "0x60009EB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x192314C", Offset = "0x192314C", Length = "0x98")]
	[Token(Token = "0x60009F4")]
	public ProbeVolumePerSceneData() { }

	[Address(RVA = "0x1922CE4", Offset = "0x1922CE4", Length = "0x18")]
	[Token(Token = "0x60009EC")]
	internal void Clear() { }

	[Address(RVA = "0x1922CDC", Offset = "0x1922CDC", Length = "0x8")]
	[Token(Token = "0x60009EB")]
	public ProbeVolumeBakingSet get_bakingSet() { }

	[Address(RVA = "0x1923008", Offset = "0x1923008", Length = "0xAC")]
	[Token(Token = "0x60009F2")]
	internal void Initialize() { }

	[Address(RVA = "0x1922F60", Offset = "0x1922F60", Length = "0xA4")]
	[Token(Token = "0x60009F0")]
	private void OnDisable() { }

	[Address(RVA = "0x1922EC4", Offset = "0x1922EC4", Length = "0x9C")]
	[Token(Token = "0x60009EF")]
	private void OnEnable() { }

	[Address(RVA = "0x1923004", Offset = "0x1923004", Length = "0x4")]
	[Token(Token = "0x60009F1")]
	private void OnValidate() { }

	[Address(RVA = "0x1922DE0", Offset = "0x1922DE0", Length = "0xE4")]
	[Token(Token = "0x60009ED")]
	internal void QueueSceneLoading() { }

	[Address(RVA = "0x1922CFC", Offset = "0x1922CFC", Length = "0xE4")]
	[Token(Token = "0x60009EE")]
	internal void QueueSceneRemoval() { }

	[Address(RVA = "0x19230B4", Offset = "0x19230B4", Length = "0x98")]
	[Token(Token = "0x60009F3")]
	internal bool ResolveCellData() { }

}

