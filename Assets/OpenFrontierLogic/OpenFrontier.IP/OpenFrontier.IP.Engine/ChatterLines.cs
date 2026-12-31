namespace OpenFrontier.IP.Engine
{
	/// <summary>
	/// The lines used by Chatter. Add as many as you like.
	/// In idle lines "question|answer|respectful answer" makes a second pilot of the same faction reply. The third part
	/// is used when the one replying ranks below the one who spoke ({title} and {rank} are the speaker's).
	/// In bump lines {title} is Sir, Ma'am or the custom title, and {rank} is the superior's rank name.
	/// </summary>
	public static class ChatterLines
	{
		/// <summary>
		/// The smallest rank gap each set applies to, lowest first. A gap below the first one
		/// uses the game's own "my apologies" lines. Add a row for another tier.
		/// </summary>
		private static readonly (int Gap, string[] Lines)[] BumpTiers =
		{
			(2, new[] { "Sorry about that, {rank}.", "My fault, {title}. Adjusting course.", "Didn't see you there, {rank}." }),
			(5, new[] { "My apologies, {rank}! It won't happen again.", "Deepest apologies, {title}. Backing off.", "That one is on me, {rank}. Sorry!" }),
			(10, new[] { "{rank}! Please forgive me, I'm moving out of your way.", "I am so sorry, {title}. I wasn't watching my sensors.", "Oh no. {rank}, I can explain." }),
			(25, new[] { "I just rammed a {rank}. My career is over.", "{title}, please don't put this in my record!", "Mortified, {rank}. I'll scrub your hull personally." }),
			(50, new[] { "It was an honour to serve, {rank}. Goodbye.", "{title}! I will report myself to the brig at once!", "Please, {rank}, I have a family and a very small ship." }),
		};

		public static readonly string[] BumpedCommander =
		{
			"{title}! My sincerest apologies!",
			"I did not just hit the {title}'s ship. Please tell me I didn't.",
			"Forgive me, {title}. Standing by for whatever punishment you see fit.",
			"All my fault, {title}. Are you hurt?",
		};

		/// <summary>Lines for this rank gap, or null to keep the game's own.</summary>
		public static string[] GetBumpLines(int gap)
		{
			string[] lines = null;
			foreach ((int Gap, string[] Lines) tier in BumpTiers)
			{
				if (gap >= tier.Gap)
				{
					lines = tier.Lines;
				}
			}
			return lines;
		}

		public static readonly string[] MiningHoldFull =
		{
			"Cargo full. Let's get back to base.",
			"Holds are packed. Heading home.",
			"Can't fit another rock. Returning.",
		};

		public static readonly string[] ScavengingHoldFull =
		{
			"No more room for junk. Heading back.",
			"Good haul. Taking it home.",
			"Hold's full. Somebody start counting the money.",
		};

		public static readonly string[] Anyone =
		{
			"Comms check.|Loud and clear.|Loud and clear, {title}.",
			"Anyone else hear that rattle?|That's your ship. It's always your ship.|Negative, {title}. Want me to take a look?",
			"Long shift today.|They're all long shifts.|Yes, {title}. Holding steady.",
			"Scanners are quiet.|Don't jinx it.|Confirmed, {rank}. Nothing on mine.",
			"I could really use a coffee.",
			"All systems green.",
		};

		public static readonly string[] Mercenary =
		{
			"No contract, no heroics.",
			"Guns are warm and the rent is due.",
			"Anyone hiring out here?",
			"What's our rate for this sector?|Not enough.|Standard rate, {title}.",
			"I once took payment in ore. Never again.",
			"Stay sharp. Somebody always pays for trouble.",
		};

		public static readonly string[] BountyHunter =
		{
			"Checking faces against the board.",
			"That one looks familiar. Never mind.",
			"Any fresh bounties?|Nothing worth the fuel.|Nothing worth your time, {title}.",
		};

		public static readonly string[] Outlaw =
		{
			"Fat haulers out today.|Patience.|Just say when, {title}.",
			"Keep your transponder dark.",
			"Nobody here but honest folk.",
			"Who took my share?|What share?|Not me, {title}. I swear.",
		};

		public static readonly string[] Miner =
		{
			"This rock is stubborn.",
			"Good vein over here.|Save some for me.|Nice find, {title}.",
			"Mining laser's running hot again.",
			"Ore prices had better hold.",
		};

		public static readonly string[] Scavenger =
		{
			"One pilot's wreck is my payday.",
			"Picking up something on the scope. Probably scrap.",
			"Found a boot. Just the one.",
		};

		public static readonly string[] Trader =
		{
			"Prices were better last week.",
			"Running on schedule, for once.",
			"Buy low, sell high, don't get shot.",
			"Heard anything about the next station?|Only the docking fees.|Only the docking fees, {title}.",
		};

		public static readonly string[] Patrol =
		{
			"Patrol route clear.|Copy that.|Copy that, {rank}.",
			"Holding formation.",
			"Radio check.|Five by five.|Reading you clearly, {title}.",
			"Keeping an eye on things.",
		};

		/// <summary>"ship's call|station's answer". {ship} and {station} are their names.</summary>
		public static readonly string[] StationCalls =
		{
			"{station} control, this is {ship}. Requesting traffic advisory.|{ship}, {station} control. Lanes are clear, proceed at will.",
			"{station}, {ship} passing through your space.|Copy, {ship}. Maintain safe distance from the docking arms.",
			"{station} control, {ship}. Radio check.|{ship}, reading you loud and clear.",
			"{station}, {ship}. Any hazards to report?|Negative, {ship}. Just the usual traffic.",
			"{station} control, {ship} in your approach zone.|{ship}, we have you on scope. Watch your speed.",
		};

		public static readonly string[] StationAnnouncements =
		{
			"All traffic, this is {station} control. Keep the docking lanes clear.",
			"{station} control to all ships, reduce speed on approach.",
			"This is {station}. Docking services are open.",
			"{station} control, monitoring all channels.",
		};

		public static readonly string[] Damaged =
		{
			"Hull's in bad shape. I need a repair dock.",
			"Something's leaking and I hope it isn't air.",
			"Still flying. Barely.",
		};
	}
}
