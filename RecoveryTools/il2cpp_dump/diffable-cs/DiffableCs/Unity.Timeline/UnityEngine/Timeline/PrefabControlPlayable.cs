namespace UnityEngine.Timeline;

[Token(Token = "0x200005C")]
public class PrefabControlPlayable : PlayableBehaviour
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000155")]
	private GameObject m_Instance; //Field offset: 0x10

	[Token(Token = "0x170000CB")]
	public GameObject prefabInstance
	{
		[Address(RVA = "0x19C1DE8", Offset = "0x19C1DE8", Length = "0x8")]
		[Token(Token = "0x6000302")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19C2338", Offset = "0x19C2338", Length = "0x8")]
	[Token(Token = "0x6000308")]
	public PrefabControlPlayable() { }

	[Address(RVA = "0x19C1A20", Offset = "0x19C1A20", Length = "0x144")]
	[Token(Token = "0x6000301")]
	public static ScriptPlayable<PrefabControlPlayable> Create(PlayableGraph graph, GameObject prefabGameObject, Transform parentTransform) { }

	[Address(RVA = "0x19C1DE8", Offset = "0x19C1DE8", Length = "0x8")]
	[Token(Token = "0x6000302")]
	public GameObject get_prefabInstance() { }

	[Address(RVA = "0x19C1B64", Offset = "0x19C1B64", Length = "0x284")]
	[Token(Token = "0x6000303")]
	public GameObject Initialize(GameObject prefabGameObject, Transform parentTransform) { }

	[Address(RVA = "0x19C2290", Offset = "0x19C2290", Length = "0xA8")]
	[Token(Token = "0x6000306")]
	public virtual void OnBehaviourPause(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C2208", Offset = "0x19C2208", Length = "0x88")]
	[Token(Token = "0x6000305")]
	public virtual void OnBehaviourPlay(Playable playable, FrameData info) { }

	[Address(RVA = "0x19C212C", Offset = "0x19C212C", Length = "0xDC")]
	[Token(Token = "0x6000304")]
	public virtual void OnPlayableDestroy(Playable playable) { }

	[Address(RVA = "0x19C1DF0", Offset = "0x19C1DF0", Length = "0x33C")]
	[Token(Token = "0x6000307")]
	private static void SetHideFlagsRecursive(GameObject gameObject) { }

}

