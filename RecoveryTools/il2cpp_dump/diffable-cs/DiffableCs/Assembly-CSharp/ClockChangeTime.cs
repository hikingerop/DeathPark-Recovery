//Type is in global namespace

[Token(Token = "0x2000035")]
public class ClockChangeTime : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000139")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400013A")]
	private int _angleHour; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400013B")]
	private int _angleMinute; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400013C")]
	private int _countHours; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400013D")]
	private TimeSpan _startTime; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400013E")]
	public Transform hoursArrow; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400013F")]
	public Transform minutesArrow; //Field offset: 0x40

	[Address(RVA = "0xE162AC", Offset = "0xE162AC", Length = "0x5C")]
	[Token(Token = "0x60000DE")]
	public ClockChangeTime() { }

	[Address(RVA = "0xE15F9C", Offset = "0xE15F9C", Length = "0xC")]
	[Token(Token = "0x60000D9")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE15E1C", Offset = "0xE15E1C", Length = "0x180")]
	[Token(Token = "0x60000DC")]
	private void OnChangeTime() { }

	[Address(RVA = "0xE160D4", Offset = "0xE160D4", Length = "0x144")]
	[Token(Token = "0x60000DB")]
	private void OnDisable() { }

	[Address(RVA = "0xE15FA8", Offset = "0xE15FA8", Length = "0x12C")]
	[Token(Token = "0x60000DA")]
	private void OnEnable() { }

	[Address(RVA = "0xE16218", Offset = "0xE16218", Length = "0x94")]
	[Token(Token = "0x60000DD")]
	private void SetTime(int hours, int minutes) { }

	[Address(RVA = "0xE15E18", Offset = "0xE15E18", Length = "0x4")]
	[Token(Token = "0x60000D8")]
	public void Start() { }

}

