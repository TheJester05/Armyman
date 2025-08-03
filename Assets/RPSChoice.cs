using System;

[Flags]
public enum RPSChoice
{
    None     = 0,
    Rock     = 1 << 0,   // 0001
    Paper    = 1 << 1,   // 0010
    Scissors = 1 << 2    // 0100
}
