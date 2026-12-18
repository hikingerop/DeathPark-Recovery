namespace Quality;

[Token(Token = "0x20002BE")]
public class QualitySettings : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x4000B6C")]
	private static bool <RealtimeLigh>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x4000B6D")]
	private static bool <RealtimeShadows>k__BackingField; //Field offset: 0x1
	[CompilerGenerated]
	[Token(Token = "0x4000B6E")]
	private static bool <FlashlightShadows>k__BackingField; //Field offset: 0x2
	[CompilerGenerated]
	[Token(Token = "0x4000B6F")]
	private static int <FogParticles>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[Token(Token = "0x4000B70")]
	private static float <FogDistance>k__BackingField; //Field offset: 0x8
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B60")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000B61")]
	public int fpsLow; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000B62")]
	public int fpsMedium; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000B63")]
	public int fpsHigh; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000B64")]
	public List<Material> allMobileXMaterials; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B65")]
	public List<Material> standardMaterials; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B66")]
	public List<Material> standardSpecularMaterials; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B67")]
	public List<Material> highQualityStandardMaterials; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B68")]
	public List<Material> highQualityStandardSpecularMaterials; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000B69")]
	public Shader standard; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000B6A")]
	public Shader standardSpecular; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000B6B")]
	public Shader mobile; //Field offset: 0x68

	[Token(Token = "0x170002CA")]
	public private static bool FlashlightShadows
	{
		[Address(RVA = "0xEA1334", Offset = "0xEA1334", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000F20")]
		 get { } //Length: 72
		[Address(RVA = "0xEA137C", Offset = "0xEA137C", Length = "0x50")]
		[CompilerGenerated]
		[Token(Token = "0x6000F21")]
		private set { } //Length: 80
	}

	[Token(Token = "0x170002CC")]
	public private static float FogDistance
	{
		[Address(RVA = "0xEA1460", Offset = "0xEA1460", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000F24")]
		 get { } //Length: 72
		[Address(RVA = "0xEA14A8", Offset = "0xEA14A8", Length = "0x54")]
		[CompilerGenerated]
		[Token(Token = "0x6000F25")]
		private set { } //Length: 84
	}

	[Token(Token = "0x170002CB")]
	public private static int FogParticles
	{
		[Address(RVA = "0xEA13CC", Offset = "0xEA13CC", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000F22")]
		 get { } //Length: 72
		[Address(RVA = "0xEA1414", Offset = "0xEA1414", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000F23")]
		private set { } //Length: 76
	}

	[Token(Token = "0x170002C8")]
	public private static bool RealtimeLigh
	{
		[Address(RVA = "0xEA1204", Offset = "0xEA1204", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1C")]
		 get { } //Length: 72
		[Address(RVA = "0xEA124C", Offset = "0xEA124C", Length = "0x50")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1D")]
		private set { } //Length: 80
	}

	[Token(Token = "0x170002C9")]
	public private static bool RealtimeShadows
	{
		[Address(RVA = "0xEA129C", Offset = "0xEA129C", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1E")]
		 get { } //Length: 72
		[Address(RVA = "0xEA12E4", Offset = "0xEA12E4", Length = "0x50")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1F")]
		private set { } //Length: 80
	}

	[Address(RVA = "0xEA1D3C", Offset = "0xEA1D3C", Length = "0x8")]
	[Token(Token = "0x6000F2B")]
	public QualitySettings() { }

	[Address(RVA = "0xEA1B84", Offset = "0xEA1B84", Length = "0x1B8")]
	[Token(Token = "0x6000F2A")]
	private void ChangeShader(List<Material> materials, Shader shader) { }

	[Address(RVA = "0xEA1334", Offset = "0xEA1334", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000F20")]
	public static bool get_FlashlightShadows() { }

	[Address(RVA = "0xEA1460", Offset = "0xEA1460", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000F24")]
	public static float get_FogDistance() { }

	[Address(RVA = "0xEA13CC", Offset = "0xEA13CC", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000F22")]
	public static int get_FogParticles() { }

	[Address(RVA = "0xEA1204", Offset = "0xEA1204", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1C")]
	public static bool get_RealtimeLigh() { }

	[Address(RVA = "0xEA129C", Offset = "0xEA129C", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1E")]
	public static bool get_RealtimeShadows() { }

	[Address(RVA = "0xEA14FC", Offset = "0xEA14FC", Length = "0xC")]
	[Token(Token = "0x6000F26")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xEA1678", Offset = "0xEA1678", Length = "0x188")]
	[Token(Token = "0x6000F28")]
	private void OnDisable() { }

	[Address(RVA = "0xEA1508", Offset = "0xEA1508", Length = "0x170")]
	[Token(Token = "0x6000F27")]
	private void OnEnable() { }

	[Address(RVA = "0xEA137C", Offset = "0xEA137C", Length = "0x50")]
	[CompilerGenerated]
	[Token(Token = "0x6000F21")]
	private static void set_FlashlightShadows(bool value) { }

	[Address(RVA = "0xEA14A8", Offset = "0xEA14A8", Length = "0x54")]
	[CompilerGenerated]
	[Token(Token = "0x6000F25")]
	private static void set_FogDistance(float value) { }

	[Address(RVA = "0xEA1414", Offset = "0xEA1414", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000F23")]
	private static void set_FogParticles(int value) { }

	[Address(RVA = "0xEA124C", Offset = "0xEA124C", Length = "0x50")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1D")]
	private static void set_RealtimeLigh(bool value) { }

	[Address(RVA = "0xEA12E4", Offset = "0xEA12E4", Length = "0x50")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1F")]
	private static void set_RealtimeShadows(bool value) { }

	[Address(RVA = "0xEA1800", Offset = "0xEA1800", Length = "0x384")]
	[Token(Token = "0x6000F29")]
	private void UpdateQuality() { }

}

