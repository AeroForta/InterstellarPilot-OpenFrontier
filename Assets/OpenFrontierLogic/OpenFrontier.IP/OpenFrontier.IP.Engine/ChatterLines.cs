namespace OpenFrontier.IP.Engine
{
	/// <summary>
	/// The lines used by Chatter. Add as many as you like, but put a line only in a set whose trigger
	/// makes it true: a pilot must never talk about something the game is not doing.
	/// In idle lines "question|answer|respectful answer" makes a second pilot of the same faction reply. The third part
	/// is used when the one replying ranks below the one who spoke ({title} and {rank} are the speaker's).
	/// In bump and order lines {title} is the custom title (Sir or Ma'am if there is none), {pronounce} is always
	/// Sir or Ma'am by gender, and {rank} is the superior's rank name.
	/// </summary>
	public static class ChatterLines
	{
		/// <summary>
		/// The smallest rank gap each set applies to, lowest first. A gap below the first one
		/// uses the game's own "my apologies" lines. Add a row for another tier.
		/// </summary>
		private static readonly (int Gap, string[] Lines)[] BumpTiers =
		{
			(2, new[] {
				"Sorry about that, {rank}.",
				"My fault, {pronounce}. Adjusting.",
				"Didn't see you there, {rank}.",
				"Bit close. Sorry, {rank}.",
				"Oops. Correcting.",
				"Sorry, {title}."
			}),
			(5, new[] {
				"Sorry, {rank}! Won't happen again.",
				"Apologies, {pronounce}. Backing off.",
				"That one's on me, {rank}.",
				"Wasn't watching where I was going, {rank}.",
				"Sorry, {title}. I'll give you more room."
			}),
			(10, new[] {
				"{rank}! Sorry, moving out of your way.",
				"I'm so sorry, {pronounce}. I wasn't watching my sensors.",
				"Oh no. {rank}, I can explain.",
				"All my fault, {title}. Backing away now.",
				"I swear I had control of it, {title}."
			}),
			(25, new[] {
				"I just rammed a {rank}. Great.",
				"{pronounce}, please don't put this on my record!",
				"Sorry, {rank}. I'll scrub your hull myself.",
				"Please tell me nobody recorded that, {title}.",
				"I'm usually better than this, {pronounce}. Honest."
			}),
			(50, new[] {
				"It's been an honour, {rank}. Goodbye.",
				"{pronounce}! I'll report myself to the brig!",
				"Please, {rank}, I have a family.",
				"That's my career gone, isn't it, {title}?",
				"I didn't mean it, {rank}. I really didn't."
			}),
		};

		public static readonly string[] BumpedCommander =
		{
			"{pronounce}! I'm so sorry!",
			"Did I just hit the {title}'s ship? Tell me I didn't.",
			"Forgive me, {title}. Whatever the punishment is, I've earned it.",
			"All my fault, {pronounce}. Are you alright?",
			"Please tell me your ship's okay, {title}!",
			"Accident, {pronounce}, I swear!",
			"Didn't expect you there, {pronounce}!",
			"Please don't make me write the incident report.",
			"I owe you a coat of paint, {title}.",
			"I can explain! Actually, no. I can't.",
			"Not my finest moment, {title}.",
			"I'll report the collision myself, {pronounce}.",
			"Can we pretend that never happened, {title}?",
			"I'm blaming the nav computer. Sorry, {title}.",
			"That wasn't an attempt on your life, {pronounce}!",
			"Take the repairs out of my pay, {pronounce}.",
			"I'll keep my distance from now on, {title}.",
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

		// Said when a mining order ends on a full hold.
		public static readonly string[] MiningHoldFull =
		{
			"Hold's full. Done mining.",
			"Full load. Time to get paid.",
			"Can't fit another rock.",
			"That's all I can carry.",
			"No room left. Off to unload.",
			"Full up. Hope ore prices are good.",
			"Holds are packed. Let's sell this lot.",
			"That'll do. Taking this to a buyer.",
		};

		// Said when a scavenging order ends on a full hold.
		public static readonly string[] ScavengingHoldFull =
		{
			"Hold's full. Somebody start counting the money.",
			"No more room for junk.",
			"Good haul. That's me full.",
			"Can't fit another part in here.",
			"Full up. Let's see what this stuff's worth.",
			"Got more than I expected. No space left.",
			"That's a full load of questionable merchandise.",
			"I really should stop grabbing things. Hold's full.",
		};

		// ---- Orders. Said by the leader of a player fleet when the player gives it an order. ----

		public static readonly string[] OrderQueued =
		{
			"Got it, {title}. I'll do that after this.",
			"Added to the list, {title}.",
			"Understood. I'll finish up here first.",
		};

		public static readonly string[] OrderStopped =
		{
			"Stopping, {title}.",
			"Orders scrapped. Holding here.",
			"All stop. Waiting on you, {title}.",
		};

		public static readonly string[] OrderAttack =
		{
			"Going after {target}, {title}.",
			"Copy. Engaging {target}.",
			"{target} it is. Weapons hot.",
		};

		public static readonly string[] OrderDock =
		{
			"Heading in to dock at {target}, {title}.",
			"Copy. Setting course for {target}.",
			"On my way to {target}.",
		};

		public static readonly string[] OrderUndock =
		{
			"Undocking, {title}.",
			"Copy. Releasing clamps.",
		};

		public static readonly string[] OrderMove =
		{
			"Moving, {title}.",
			"Copy. On my way.",
			"Setting course now.",
		};

		public static readonly string[] OrderFollow =
		{
			"Falling in behind {target}.",
			"Copy. Following {target}.",
		};

		public static readonly string[] OrderProtect =
		{
			"I'll watch over {target}, {title}.",
			"Copy. Escorting {target}.",
			"Nobody touches {target}.",
		};

		public static readonly string[] OrderGuard =
		{
			"Copy. I'll guard that spot.",
			"Taking up position, {title}.",
		};

		public static readonly string[] OrderPatrol =
		{
			"Starting the patrol, {title}.",
			"Copy. Running the route.",
		};

		public static readonly string[] OrderMine =
		{
			"Going to find some rocks, {title}.",
			"Copy. Starting a mining run.",
		};

		public static readonly string[] OrderScavenge =
		{
			"Going scavenging, {title}.",
			"Copy. I'll see what people left lying around.",
		};

		public static readonly string[] OrderCollect =
		{
			"Going to pick that up, {title}.",
			"Copy. Tractor beam's coming on once I'm there.",
		};

		public static readonly string[] OrderTrade =
		{
			"Copy. Starting the trade run, {title}.",
			"I'll go make us some credits.",
		};

		public static readonly string[] OrderSell =
		{
			"Copy. I'll find a buyer.",
			"Going to sell the cargo, {title}.",
		};

		public static readonly string[] OrderPassengers =
		{
			"Copy. I'll go look for passengers.",
			"Starting passenger runs, {title}.",
		};

		public static readonly string[] OrderRepair =
		{
			"Heading in for repairs, {title}.",
			"Copy. Going to get patched up.",
		};

		public static readonly string[] OrderRearm =
		{
			"Going to restock, {title}.",
			"Copy. Heading off to rearm.",
		};

		public static readonly string[] OrderReturn =
		{
			"Heading back to base, {title}.",
			"Copy. Returning home.",
		};

		public static readonly string[] OrderExplore =
		{
			"Copy. I'll have a look around out there.",
			"Going exploring, {title}.",
		};

		public static readonly string[] OrderWormhole =
		{
			"Heading for the wormhole, {title}.",
			"Copy. Going through.",
		};

		public static readonly string[] OrderJoin =
		{
			"Copy. Moving to join the fleet.",
			"Forming up with them, {title}.",
		};

		public static readonly string[] OrderBuild =
		{
			"Copy. Going to set up the construction.",
			"Heading to the build site, {title}.",
		};

		public static readonly string[] OrderClaim =
		{
			"Going to claim {target}, {title}.",
			"Copy. {target}'s about to be ours.",
		};

		public static readonly string[] OrderWaitRepair =
		{
			"Copy. Sitting tight until repairs are done.",
			"Holding while we patch up, {title}.",
		};

		public static readonly string[] OrderOther =
		{
			"Copy that, {title}.",
			"Understood.",
		};

		// ---- Orders that failed, by the reason the game gives. ----

		public static readonly string[] FailedDockDenied =
		{
			"They won't let me dock, {title}.",
			"Docking denied. Scrapping that order.",
		};

		public static readonly string[] FailedNoPath =
		{
			"I can't find a way there, {title}.",
			"No route to it. I'm giving up on that one.",
		};

		public static readonly string[] FailedNoCredits =
		{
			"Not enough credits for this, {title}.",
			"We're short on credits. Dropping the order.",
		};

		public static readonly string[] FailedTimeout =
		{
			"That one's taking too long, {title}. Dropping it.",
			"Giving up on that order. Got nowhere.",
		};

		// ---- Idle talk. ----

		// Used by any pilot at any time, so nothing here may claim something is happening.
		public static readonly string[] Anyone =
		{
			"Comms check.|Loud and clear.|Loud and clear, {pronounce}.",
			"Long shift today.|They're all long shifts.|Yes, {pronounce}.",
			"I could really use a coffee.",
			"All green over here.",
			"Anyone know what time it is?|Time you got a watch.|I'll check, {title}.",
			"I swear this ship makes a new noise every day.",
			"I miss having a proper sky.",
			"Somebody remind me why we do this job.",
			"I think I left my lunch back at the bunks.",
			"My nav computer's arguing with me again.",
			"I wonder what's happening back home.",
			"How's everyone holding up?|Still here.|Fine, thank you, {rank}.",
			"Whoever designed this cockpit hated pilots.",
			"I haven't had a day off in weeks.",
			"Did you get any sleep?|Define sleep.|A few hours, {pronounce}.",
			"Ever wonder what's past the edge of the charts?|Now and then.|All the time, {title}.",
			"Favourite station?|Whichever has cheap drinks.|One with decent bunks, {pronounce}.",
			"Think we'll ever retire?|Not the way we spend.|I'd like to, {rank}.",
			"How long have you been flying?|Long enough to regret it.|Long enough to manage, {pronounce}.",
			"Anyone bring snacks?|Thought you did.|Only enough for me, {title}. Sorry.",
			"Ever crashed a ship?|No comment.|Once. Long time ago, {title}.",
			"Do you believe in luck?|I believe in good maintenance.|I'd rather be prepared, {pronounce}.",
			"Anyone got a good story?|What's it worth?|I've got a few, {pronounce}.",
			"You owe me a drink.|Since when?|If you say so, {pronounce}.",
			"You're quiet today.|I was enjoying it.|Just listening, {rank}.",
			"I used to hate flying.|What changed?|Turns out I hated the ground more, {title}.",
			"My first ship was a wreck.|Mine too.|I remember mine, {title}.",
			"I once got stranded for three days.|What happened?|Nav failure. Good thing I packed food, {pronounce}.",
			"My family thinks I'm mad for doing this.|They're probably right.|Mine worry too, {title}.",
			"I've been saving for a new ship.|What kind?|A fast one that doesn't rattle, {title}.",
			"I almost became a station mechanic.|What stopped you?|Wanted to see the stars, {pronounce}.",
		};

		public static readonly string[] Mercenary =
		{
			"No contract, no heroics.",
			"Rent's due. Somebody hire me.",
			"What's our rate these days?|Not enough.|Standard rate, {pronounce}.",
			"I took payment in ore once. Never again.",
			"I don't ask questions. I invoice.",
			"Ammunition isn't free, people.",
			"Whoever pays better, I'm listening.",
			"My insurer hates this job.",
			"Never trust anyone who says it's an easy contract.",
			"We're professionals. Expensive ones.",
			"I'm starting to think we're underpaid.",
		};

		public static readonly string[] BountyHunter =
		{
			"Checking faces against the board.",
			"Any fresh bounties?|Nothing worth the trip.|Nothing worth your time, {title}.",
			"Another wanted poster, another ugly face.",
			"Wonder what that one's worth alive.",
			"Board's been quiet lately.",
			"Somebody out here owes somebody a lot of money.",
			"Always check the reward before you pull the trigger.",
			"Some targets cost more than they pay.",
			"Funny how they're all innocent.",
			"The bigger the bounty, the worse the company.",
			"Wonder who's hunting me.",
		};

		public static readonly string[] Outlaw =
		{
			"Keep your transponder dark.",
			"Nobody here but honest folk.",
			"Who took my share?|What share?|Not me, {pronounce}. Swear.",
			"I know a man who can make cargo disappear.",
			"Never trust a clean transponder.",
			"If it isn't bolted down, it's mine.",
			"I didn't see anything. Didn't hear anything either.",
			"Best place to hide is somewhere nobody wants to go.",
			"Funny how the law only works for the rich.",
			"I've got out of worse than this.",
		};

		// A mining pilot who is not cutting right now.
		public static readonly string[] Miner =
		{
			"Ore prices had better hold.",
			"Another shift, another pile of rock.",
			"I swear the deposits keep getting smaller.",
			"Getting the ore home is the hard part.",
			"I could use a better mining laser.",
			"If prices drop again, I'm changing jobs.",
			"What do people even do with all this ore?",
		};

		// Only while the mining order is actually cutting a rock.
		public static readonly string[] MiningNow =
		{
			"This rock's stubborn.",
			"Nice vein here.|Save me some.|Good find, {title}.",
			"Laser's running warm.",
			"Loose bits everywhere. Watch yourself.",
			"I can practically smell the credits.",
		};

		public static readonly string[] Scavenger =
		{
			"One pilot's wreck is my payday.",
			"Everything's worth something to someone.",
			"You'd be amazed what people throw away.",
			"I found a boot once. Just the one.",
			"Found anything good lately?|A few bits.|Not yet, {pronounce}. Still looking.",
			"What's scrap going for?|Depends who's buying.|I'll find a buyer, {rank}.",
			"I've seen scrapyards cleaner than this cockpit.",
		};

		// A trader with an empty hold.
		public static readonly string[] Trader =
		{
			"Prices were better last week.",
			"Buy low, sell high, don't get shot.",
			"Empty holds don't pay the bills.",
			"I should've gone into mining.",
			"Competition I can live with. Pirates, no.",
			"A good deal's worth the trip.",
		};

		// A trader with cargo aboard.
		public static readonly string[] TraderLoaded =
		{
			"Hope this cargo's worth the trouble.",
			"Carrying goods. Please nobody be a pirate.",
			"Running on schedule, for once.",
			"Somebody had better want what I'm hauling.",
			"Insurance on this load cost a fortune.",
		};

		public static readonly string[] Patrol =
		{
			"Patrol going fine so far.|Copy.|Copy, {rank}.",
			"Radio check.|Five by five.|Reading you, {title}.",
			"Keeping an eye on things.",
			"Nothing to report.",
			"Long route today.",
			"Let's all get home in one piece.",
		};

		// Only for a patrol of two or more ships.
		public static readonly string[] PatrolGroup =
		{
			"Stay with the formation.",
			"Keep it tight, people.",
			"Formation check.|In position.|In position, {pronounce}.",
		};

		/// <summary>
		/// "hail|answer" between two factions that are not at war and are near each other. {rank}, {pronounce},
		/// {title} and {faction} describe whoever is being spoken to.
		/// </summary>
		public static readonly string[] Strangers =
		{
			"{faction} pilot, safe flying.|You too, {pronounce}.",
			"Good day, {rank}. Just passing.|Copy. Mind the traffic.",
			"{faction}, had any trouble out there?|All quiet. Thanks for asking, {pronounce}.",
			"Hailing the {faction} ship. No trouble from me.|Copy. None from us either.",
			"{rank}, how's life with the {faction} crews?|Busy. You know how it is.",
			"Heard any news, {rank}?|Nothing I can share with another outfit.",
			"Nice ship, {pronounce}.|Thanks. She's not for sale.",
		};

		/// <summary>"taunt|comeback" between enemies. Placeholders describe the enemy being spoken to.</summary>
		public static readonly string[] Taunts =
		{
			"{faction} scum! Wrong place to be.|Big words. Let's see your aim.",
			"Run while you can, {faction} dog!|Not from the likes of you.",
			"I've seen cargo pods fly better than that.|This cargo pod's about to ruin your day.",
			"Cut your engines and I might let you live.|Go to hell.",
			"Your hull's going to make fine scrap.|Come and collect it.",
			"Did anyone actually train you?|Shut up and fight.",
			"Say goodbye to your ship.|You first.",
		};

		// Miners, traders and scavengers facing an enemy: they warn off rather than pick a fight.
		public static readonly string[] WaryWarnings =
		{
			"{faction} ship, keep your distance!|Or what?",
			"I don't want any trouble.|Bit late for that.",
			"Back off, {faction}!|Make me.",
		};

		public static readonly string[] OutlawTaunts =
		{
			"Look what drifted into my patch.|You'll regret this, scum.",
			"Lovely ship. I'll take it.|Over my dead body.",
			"Start praying, {faction} lapdog!|Save your prayers for yourself.",
		};

		// Only against a target that has cargo aboard.
		public static readonly string[] OutlawDemands =
		{
			"Drop your cargo and nobody gets hurt. Much.|Come and take it, pirate.",
			"Hand it over, or I take it in pieces.|You couldn't take a nap.",
		};

		// ---- Station traffic. "ship's call|station's answer". {ship} and {station} are their names. ----

		// A ship nearby that is NOT heading in to dock.
		public static readonly string[] PassingCalls =
		{
			"{station}, {ship}. Just passing by.|Copy, {ship}. Mind the docking lanes.",
			"{station} control, {ship}. Radio check.|{ship}, loud and clear.",
			"{station}, {ship}. Anything going on?|Quiet shift so far, {ship}.",
			"{station} control, {ship} passing close.|{ship}, we see you. Watch your speed.",
			"{station}, {ship}. Just saying hello.|Hello yourself, {ship}. Safe flying.",
		};

		// Only a ship that is on its way to dock here, and is allowed to.
		public static readonly string[] DockRequests =
		{
			"{station} control, {ship}. Requesting docking clearance.|{ship}, you're cleared. Come on in.",
			"{station}, {ship} inbound to dock.|Copy, {ship}. Bay's open.",
			"{station} control, {ship}. Got room for one more?|We do, {ship}. Bring her in.",
		};

		public static readonly string[] DockRequestsCargo =
		{
			"{station}, {ship}. Inbound with cargo.|Copy, {ship}. Cleared to dock.",
			"{station} control, {ship}. Bringing in a load.|{ship}, come on in. Go easy on the clamps.",
		};

		// Inbound, damaged, and the station has repair facilities.
		public static readonly string[] DockRequestsDamaged =
		{
			"{station}, {ship}. I'm damaged, requesting docking.|{ship}, cleared. Repair crews are standing by.",
			"{station} control, {ship}. Coming in banged up.|Copy, {ship}. Take it slow. We'll patch you up.",
		};

		public static readonly string[] DockRefused =
		{
			"{station} control, {ship}. Requesting docking.|Negative, {ship}. You're not cleared.",
		};

		public static readonly string[] DockBaysFull =
		{
			"{station}, {ship}. Requesting docking.|Sorry, {ship}. Every bay's taken.",
		};

		// ---- Said the moment a ship actually docks or undocks. ----

		public static readonly string[] Docked =
		{
			"{station}, {ship}. We're in.|Copy, {ship}. Clamps locked.",
			"{station} control, {ship} docked.|Welcome aboard, {ship}.",
		};

		public static readonly string[] Undocked =
		{
			"{station}, {ship}. Clear of the bay.|Copy, {ship}. Safe flying.",
			"{station} control, {ship} heading out.|See you, {ship}.",
		};

		// The station's answer when it is the player's ship.
		public static readonly string[] PlayerDocked =
		{
			"Clamps locked. Welcome aboard, {pronounce}.",
			"You're docked, {pronounce}.",
		};

		public static readonly string[] PlayerUndocked =
		{
			"You're clear of the bay, {pronounce}. Safe flying.",
			"Undock complete. See you, {pronounce}.",
		};

		// ---- Station announcements with nobody calling in. ----

		public static readonly string[] StationAnnouncements =
		{
			"All traffic, {station} control. Keep the docking lanes clear.",
			"{station} control to all ships, go slow on approach.",
			"This is {station}. Monitoring all channels.",
			"Welcome to {station}.",
			"All crew, follow safety procedures. Yes, all of you.",
		};

		public static readonly string[] AnnounceRepairs =
		{
			"{station} here. Our repair bays are taking ships.",
		};

		public static readonly string[] AnnounceBaysFull =
		{
			"All traffic, {station}. Our bays are full.",
		};

		public static readonly string[] AnnounceHostiles =
		{
			"All ships, {station} control. Hostiles nearby, stay alert!",
			"{station} to all traffic: enemy ships in our space.",
		};

		// Any pilot whose hull is below half.
		public static readonly string[] Damaged =
		{
			"Hull's in bad shape.",
			"Something's leaking. Hope it isn't air.",
			"Still flying. Barely.",
			"My hull's taken a beating.",
			"Something's rattling back there.",
			"Warnings all over my console.",
			"I'm going to need a mechanic.",
			"This ship wasn't built for this.",
			"That wasn't supposed to happen.",
			"Trying to hold it together here.",
			"The repair bill's going to hurt.",
			"My ship's making a noise ships shouldn't make.",
			"I've seen better days. So has my ship.",
			"Still in one piece. Don't ask how.",
		};
	}
}
