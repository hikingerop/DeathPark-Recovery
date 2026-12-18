//Type is in global namespace

[CreateAssetMenu(fileName = "PlayerManager", menuName = "Managers/Player manager")]
[Token(Token = "0x20001DB")]
public class PlayerManager : ScriptableObject
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000779")]
	private Player _player; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400077A")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400077B")]
	public GameObject playerPrefab; //Field offset: 0x28

	[Address(RVA = "0xE6C1F8", Offset = "0xE6C1F8", Length = "0x8")]
	[Token(Token = "0x6000976")]
	public PlayerManager() { }

	[Address(RVA = "0xE69914", Offset = "0xE69914", Length = "0x268")]
	[Token(Token = "0x6000954")]
	public Player Create(PlayerStartPoint startPoint, LocationType settingsType, bool isActive = true) { }

	[Address(RVA = "0xE69C58", Offset = "0xE69C58", Length = "0x60")]
	[Token(Token = "0x6000957")]
	public bool Exists() { }

	[Address(RVA = "0xE69C50", Offset = "0xE69C50", Length = "0x8")]
	[Token(Token = "0x6000956")]
	public Player GetPlayer() { }

	[Address(RVA = "0xE69CB8", Offset = "0xE69CB8", Length = "0x74")]
	[Token(Token = "0x6000958")]
	public Vector3 GetPosition() { }

	[Address(RVA = "0xE6A170", Offset = "0xE6A170", Length = "0x18")]
	[Token(Token = "0x6000961")]
	public Nullable<PlayerStartPoint> GetSavePoint() { }

	[Address(RVA = "0xE69D68", Offset = "0xE69D68", Length = "0xBC")]
	[Token(Token = "0x600095C")]
	public void Move(Vector3 destination) { }

	[Address(RVA = "0xE69E24", Offset = "0xE69E24", Length = "0x98")]
	[Token(Token = "0x600095D")]
	public void MoveToObject(GameObject gameObject) { }

	[Address(RVA = "0xE6C0D4", Offset = "0xE6C0D4", Length = "0x14")]
	[Token(Token = "0x6000970")]
	private void OffFlashlight() { }

	[Address(RVA = "0xE6A19C", Offset = "0xE6A19C", Length = "0xC")]
	[Token(Token = "0x6000963")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE6ACCC", Offset = "0xE6ACCC", Length = "0xB48")]
	[Token(Token = "0x6000965")]
	private void OnDisable() { }

	[Address(RVA = "0xE6A1A8", Offset = "0xE6A1A8", Length = "0xB24")]
	[Token(Token = "0x6000964")]
	private void OnEnable() { }

	[Address(RVA = "0xE6C0C0", Offset = "0xE6C0C0", Length = "0x14")]
	[Token(Token = "0x600096F")]
	private void OnFlashlight() { }

	[Address(RVA = "0xE6C0E8", Offset = "0xE6C0E8", Length = "0x18")]
	[Token(Token = "0x6000971")]
	private void OnLockControl(bool isLock) { }

	[Address(RVA = "0xE6C114", Offset = "0xE6C114", Length = "0xAC")]
	[Token(Token = "0x6000973")]
	private void OnPlayerAttack() { }

	[Address(RVA = "0xE6BAD0", Offset = "0xE6BAD0", Length = "0x5C8")]
	[Token(Token = "0x600096C")]
	private void OnPlayerDies() { }

	[Address(RVA = "0xE6BAA8", Offset = "0xE6BAA8", Length = "0x14")]
	[Token(Token = "0x600096A")]
	private void OnPlayerHiding() { }

	[Address(RVA = "0xE6B814", Offset = "0xE6B814", Length = "0x9C")]
	[Token(Token = "0x6000966")]
	private void OnPlayerMovement(PlayerMovementEventParam eventParam) { }

	[Address(RVA = "0xE6C098", Offset = "0xE6C098", Length = "0x18")]
	[Token(Token = "0x600096D")]
	private void OnPlayerRespawn() { }

	[Address(RVA = "0xE6B8B0", Offset = "0xE6B8B0", Length = "0xA4")]
	[Token(Token = "0x6000967")]
	private void OnPlayerRotation(PlayerRotationEventParam eventParam) { }

	[Address(RVA = "0xE6B954", Offset = "0xE6B954", Length = "0x14")]
	[Token(Token = "0x6000968")]
	private void OnPlayerSitDown() { }

	[Address(RVA = "0xE6B968", Offset = "0xE6B968", Length = "0x140")]
	[Token(Token = "0x6000969")]
	private void OnPlayerStandUp() { }

	[Address(RVA = "0xE6BABC", Offset = "0xE6BABC", Length = "0x14")]
	[Token(Token = "0x600096B")]
	private void OnPlayerUnhiding() { }

	[Address(RVA = "0xE6C1C0", Offset = "0xE6C1C0", Length = "0x18")]
	[Token(Token = "0x6000974")]
	private void OnSetWeapon(WeaponType type) { }

	[Address(RVA = "0xE6C1D8", Offset = "0xE6C1D8", Length = "0x20")]
	[Token(Token = "0x6000975")]
	private void OnVisibleWeapon(bool isVisible) { }

	[Address(RVA = "0xE69B7C", Offset = "0xE69B7C", Length = "0xB4")]
	[Token(Token = "0x6000955")]
	public void Remove() { }

	[Address(RVA = "0xE6A188", Offset = "0xE6A188", Length = "0x14")]
	[Token(Token = "0x6000962")]
	public void RemoveWeapon() { }

	[Address(RVA = "0xE69EBC", Offset = "0xE69EBC", Length = "0xD8")]
	[Token(Token = "0x600095E")]
	public void Rotate(Vector3 rotation) { }

	[Address(RVA = "0xE69F94", Offset = "0xE69F94", Length = "0xAC")]
	[Token(Token = "0x600095F")]
	public void RotateOnClown(Enemy clown, float speed = 0) { }

	[Address(RVA = "0xE69C30", Offset = "0xE69C30", Length = "0x20")]
	[Token(Token = "0x6000959")]
	public void SetActive(bool isActive) { }

	[Address(RVA = "0xE69D2C", Offset = "0xE69D2C", Length = "0x20")]
	[Token(Token = "0x600095A")]
	public void SetActiveOnlyCamera(bool isActive) { }

	[Address(RVA = "0xE69D4C", Offset = "0xE69D4C", Length = "0x1C")]
	[Token(Token = "0x600095B")]
	public void SetActiveShelter(bool isActive) { }

	[Address(RVA = "0xE6C0B0", Offset = "0xE6C0B0", Length = "0x10")]
	[Token(Token = "0x600096E")]
	private void SetPossibleShelter(Shelter shelter) { }

	[Address(RVA = "0xE6C100", Offset = "0xE6C100", Length = "0x14")]
	[Token(Token = "0x6000972")]
	private void SetSavePoint(Nullable<PlayerStartPoint> savePoint) { }

	[Address(RVA = "0xE6A040", Offset = "0xE6A040", Length = "0x130")]
	[Token(Token = "0x6000960")]
	public bool СheckVisible(GameObject target) { }

}

