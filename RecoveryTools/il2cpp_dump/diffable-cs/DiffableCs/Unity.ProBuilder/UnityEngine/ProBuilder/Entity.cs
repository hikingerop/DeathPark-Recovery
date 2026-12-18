namespace UnityEngine.ProBuilder;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.probuilder@latest")]
[Token(Token = "0x2000022")]
internal sealed class Entity : MonoBehaviour
{
	[Token(Token = "0x4000077")]
	private const string k_HelpUrl = "https://docs.unity3d.com/Packages/com.unity.probuilder@latest"; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("_entityType")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000078")]
	private EntityType m_EntityType; //Field offset: 0x20

	[Token(Token = "0x1700002A")]
	public EntityType entityType
	{
		[Address(RVA = "0x17F9120", Offset = "0x17F9120", Length = "0x8")]
		[Token(Token = "0x60000D7")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17F91EC", Offset = "0x17F91EC", Length = "0x8")]
	[Token(Token = "0x60000DA")]
	public Entity() { }

	[Address(RVA = "0x17F9128", Offset = "0x17F9128", Length = "0xBC")]
	[Token(Token = "0x60000D8")]
	public void Awake() { }

	[Address(RVA = "0x17F9120", Offset = "0x17F9120", Length = "0x8")]
	[Token(Token = "0x60000D7")]
	public EntityType get_entityType() { }

	[Address(RVA = "0x17F91E4", Offset = "0x17F91E4", Length = "0x8")]
	[Token(Token = "0x60000D9")]
	public void SetEntity(EntityType t) { }

}

