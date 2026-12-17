using System;

[Flags]
public enum Enum019
{
	Stateless = 0,
	Stateful = 1,
	ValueTypeBoxing = 2,
	IgnoreProperty = 4,
	IgnoreNotPublic = 8,
	Inline = 0x10,
	IntKey = 0x20
}
