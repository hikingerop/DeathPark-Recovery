namespace UnityEngine;

[Flags]
[NativeHeader("Runtime/Export/Graphics/GraphicsBuffer.bindings.h")]
[Token(Token = "0x20000E2")]
public enum ComputeBufferType
{
	Default = 0,
	Raw = 1,
	Append = 2,
	Counter = 4,
	Constant = 8,
	Structured = 16,
	DrawIndirect = 256,
	IndirectArguments = 256,
	GPUMemory = 512,
}

