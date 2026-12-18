//Type is in global namespace

[CreateAssetMenu(fileName = "EnemyManager", menuName = "Managers/Enemy manager")]
[Token(Token = "0x20001AA")]
public class EnemyManager : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40006CE")]
	private Enemy _enemy; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40006CF")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40006D0")]
	public GameObject enemyPrefab; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40006D1")]
	public GameObject pennywisePrefab; //Field offset: 0x30

	[Address(RVA = "0xE5BDA4", Offset = "0xE5BDA4", Length = "0x8")]
	[Token(Token = "0x6000836")]
	public EnemyManager() { }

	[Address(RVA = "0xE5B100", Offset = "0xE5B100", Length = "0x1C0")]
	[Token(Token = "0x6000829")]
	public Enemy Create(EnemyStartPoint startPoint, LocationType settingsType) { }

	[Address(RVA = "0xE5B370", Offset = "0xE5B370", Length = "0x1FC")]
	[Token(Token = "0x600082B")]
	public Enemy CreateForCutscene(Transform pointRespawn, LocationType settingsType = 0) { }

	[Address(RVA = "0xE5B56C", Offset = "0xE5B56C", Length = "0x198")]
	[Token(Token = "0x600082C")]
	public Enemy CreateForCutscene(EnemyStartPoint startPoint, LocationType settingsType = 0) { }

	[Address(RVA = "0xE5B2C0", Offset = "0xE5B2C0", Length = "0xB0")]
	[Token(Token = "0x600082A")]
	private GameObject GetCurrentSkin() { }

	[Address(RVA = "0xE5B7AC", Offset = "0xE5B7AC", Length = "0x8")]
	[Token(Token = "0x600082E")]
	public Enemy GetEnemy() { }

	[Address(RVA = "0xE5B004", Offset = "0xE5B004", Length = "0xFC")]
	[Token(Token = "0x6000828")]
	public bool Off() { }

	[Address(RVA = "0xE5B7DC", Offset = "0xE5B7DC", Length = "0xC")]
	[Token(Token = "0x6000831")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE5BC64", Offset = "0xE5BC64", Length = "0x13C")]
	[Token(Token = "0x6000834")]
	private void OnChangeActive(bool isActive) { }

	[Address(RVA = "0xE5BA18", Offset = "0xE5BA18", Length = "0x24C")]
	[Token(Token = "0x6000833")]
	private void OnDisable() { }

	[Address(RVA = "0xE5B7E8", Offset = "0xE5B7E8", Length = "0x230")]
	[Token(Token = "0x6000832")]
	private void OnEnable() { }

	[Address(RVA = "0xE5BDA0", Offset = "0xE5BDA0", Length = "0x4")]
	[Token(Token = "0x6000835")]
	private void OnPlayerDies() { }

	[Address(RVA = "0xE5B704", Offset = "0xE5B704", Length = "0xA8")]
	[Token(Token = "0x600082D")]
	public void Remove() { }

	[Address(RVA = "0xE5B7C8", Offset = "0xE5B7C8", Length = "0x14")]
	[Token(Token = "0x6000830")]
	public void Scream() { }

	[Address(RVA = "0xE5B7B4", Offset = "0xE5B7B4", Length = "0x14")]
	[Token(Token = "0x600082F")]
	public void SetDestination(Vector3 target) { }

}

