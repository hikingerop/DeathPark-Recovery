namespace LipingShare.LCLib.Asn1Processor;

[Token(Token = "0x2000002")]
public enum Asn1EndOfIndefiniteLengthNodeType
{
	EndOfStream = 0,
	EndOfNodeFooter = 1,
	NotEnd = 2,
}

