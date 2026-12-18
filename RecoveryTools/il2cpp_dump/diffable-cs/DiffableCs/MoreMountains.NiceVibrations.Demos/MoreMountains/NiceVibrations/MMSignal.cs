namespace MoreMountains.NiceVibrations;

[Token(Token = "0x2000023")]
public class MMSignal : MonoBehaviour
{
	[Token(Token = "0x2000024")]
	internal enum SignalType
	{
		DigitalNoise = 0,
		Pulse = 1,
		Sawtooth = 2,
		Sine = 3,
		Square = 4,
		Triangle = 5,
		WhiteNoise = 6,
	}


	[Address(RVA = "0x1120408", Offset = "0x1120408", Length = "0x8")]
	[Token(Token = "0x60000B1")]
	public MMSignal() { }

	[Address(RVA = "0x111BCF4", Offset = "0x111BCF4", Length = "0x1E4")]
	[Token(Token = "0x60000B0")]
	public static float GetValue(float time, SignalType signalType, float phase, float amplitude, float frequency, float offset, bool Invert = false) { }

}

