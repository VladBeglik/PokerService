using System;

namespace Poker.Domain;

[Flags]
public enum BlindType
{
    None = 0,
    Button = 1 << 0,
    SmallBlind = 1 << 1,
    BigBlind = 1 << 2,
}
