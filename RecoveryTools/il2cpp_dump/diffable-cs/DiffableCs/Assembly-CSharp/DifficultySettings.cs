//Type is in global namespace

[Token(Token = "0x2000237")]
public static class DifficultySettings
{

	[Address(RVA = "0xE84108", Offset = "0xE84108", Length = "0xB0")]
	[Token(Token = "0x6000BB3")]
	public static float GetCoinsCoeff() { }

	[Address(RVA = "0xE83F08", Offset = "0xE83F08", Length = "0xB0")]
	[Token(Token = "0x6000BB0")]
	public static int GetPlayerLives() { }

	[Address(RVA = "0xE83FB8", Offset = "0xE83FB8", Length = "0xB0")]
	[Token(Token = "0x6000BB1")]
	public static int GetPlayerSaves() { }

	[Address(RVA = "0xE83A68", Offset = "0xE83A68", Length = "0x170")]
	[Token(Token = "0x6000BAE")]
	public static EnemySettings GetSettings(EnemySettings settings) { }

	[Address(RVA = "0xE83CB8", Offset = "0xE83CB8", Length = "0x170")]
	[Token(Token = "0x6000BAF")]
	public static PlayerSettings GetSettings(PlayerSettings settings) { }

	[Address(RVA = "0xE84068", Offset = "0xE84068", Length = "0xA0")]
	[Token(Token = "0x6000BB2")]
	public static bool UseHints() { }

}

