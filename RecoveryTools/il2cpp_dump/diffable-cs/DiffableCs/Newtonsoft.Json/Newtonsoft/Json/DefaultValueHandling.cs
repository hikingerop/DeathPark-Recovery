namespace Newtonsoft.Json;

[Flags]
[Token(Token = "0x200000E")]
public enum DefaultValueHandling
{
	Include = 0,
	Ignore = 1,
	Populate = 2,
	IgnoreAndPopulate = 3,
}

