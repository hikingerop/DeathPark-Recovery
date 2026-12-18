namespace GooglePlayGames.OurUtils;

[Token(Token = "0x200006F")]
public class NearbyHelperObject : MonoBehaviour
{
	[Token(Token = "0x400010C")]
	private static NearbyHelperObject instance; //Field offset: 0x0
	[Token(Token = "0x400010D")]
	private static double mAdvertisingRemaining; //Field offset: 0x8
	[Token(Token = "0x400010E")]
	private static double mDiscoveryRemaining; //Field offset: 0x10
	[Token(Token = "0x400010F")]
	private static INearbyConnectionClient mClient; //Field offset: 0x18

	[Address(RVA = "0x10F0268", Offset = "0x10F0268", Length = "0x8")]
	[Token(Token = "0x600020F")]
	public NearbyHelperObject() { }

	[Address(RVA = "0x10F0394", Offset = "0x10F0394", Length = "0x6C")]
	[Token(Token = "0x600020C")]
	public void Awake() { }

	[Address(RVA = "0x10E4F2C", Offset = "0x10E4F2C", Length = "0x174")]
	[Token(Token = "0x6000208")]
	public static void CreateObject(INearbyConnectionClient client) { }

	[Address(RVA = "0x10F0400", Offset = "0x10F0400", Length = "0x98")]
	[Token(Token = "0x600020D")]
	public void OnDisable() { }

	[Address(RVA = "0x10EA0A8", Offset = "0x10EA0A8", Length = "0x64")]
	[Token(Token = "0x600020A")]
	public static void StartAdvertisingTimer(Nullable<TimeSpan> span) { }

	[Address(RVA = "0x10EA118", Offset = "0x10EA118", Length = "0x64")]
	[Token(Token = "0x600020B")]
	public static void StartDiscoveryTimer(Nullable<TimeSpan> span) { }

	[Address(RVA = "0x10F0270", Offset = "0x10F0270", Length = "0x124")]
	[Token(Token = "0x6000209")]
	private static double ToSeconds(Nullable<TimeSpan> span) { }

	[Address(RVA = "0x10F0498", Offset = "0x10F0498", Length = "0x20C")]
	[Token(Token = "0x600020E")]
	public void Update() { }

}

