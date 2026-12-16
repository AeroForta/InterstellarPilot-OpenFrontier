using System;

namespace OpenFrontier.IP.Engine
{
	[Flags]
	public enum ShipHullType
	{
		None = 0,
		Scout = 1,
		Fighter = 2,
		Frigate = 4,
		Destroyer = 8,
		Cruiser = 16,
		Battleship = 32,
        BattleCruiser = 64,
        Dreadnought = 128,
        Station = 256,
		Other = 512
	}
    public static class ShipHullExtensions
    {
        public const ShipHullType Any = (ShipHullType)0xFFFF;
        // Or: public const ShipHullType Any = ~ShipHullType.None;
    }
}
