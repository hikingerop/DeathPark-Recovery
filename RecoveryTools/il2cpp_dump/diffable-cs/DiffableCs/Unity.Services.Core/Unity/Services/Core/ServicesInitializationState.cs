namespace Unity.Services.Core;

[Token(Token = "0x2000005")]
public enum ServicesInitializationState
{
	Uninitialized = 0,
	Initializing = 1,
	Initialized = 2,
}

