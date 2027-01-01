using System.Collections.Generic;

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
				"Sorry, {title}.",
				"Pardon me, {rank}.",
				"Tight squeeze. My bad, {pronounce}.",
				"Nudged you there, {rank}. Sorry.",
			}),
			(5, new[] {
				"Sorry, {rank}! Won't happen again.",
				"Apologies, {pronounce}. Backing off.",
				"That one's on me, {rank}.",
				"Wasn't watching where I was going, {rank}.",
				"Sorry, {title}. I'll give you more room.",
				"Misjudged that one, {rank}. Sorry.",
				"My hand slipped, {pronounce}.",
				"Sorry, {title}. Checking my mirrors. If I had mirrors.",
			}),
			(10, new[] {
				"{rank}! Sorry, moving out of your way.",
				"I'm so sorry, {pronounce}. I wasn't watching my sensors.",
				"Oh no. {rank}, I can explain.",
				"All my fault, {title}. Backing away now.",
				"I swear I had control of it, {title}.",
				"Please tell me that didn't leave a dent, {rank}.",
				"{pronounce}, I'm backing off. Very slowly. Very carefully.",
				"I looked away for one second, {title}.",
			}),
			(25, new[] {
				"I just rammed a {rank}. Great.",
				"{pronounce}, please don't put this on my record!",
				"Sorry, {rank}. I'll scrub your hull myself.",
				"Please tell me nobody recorded that, {title}.",
				"I'm usually better than this, {pronounce}. Honest.",
				"Is it too late to ask for a transfer, {rank}?",
				"I've hit asteroids with more grace than that. Sorry, {pronounce}.",
				"Can I buy you a drink instead of filling in forms, {title}?",
			}),
			(50, new[] {
				"It's been an honour, {rank}. Goodbye.",
				"{pronounce}! I'll report myself to the brig!",
				"Please, {rank}, I have a family.",
				"That's my career gone, isn't it, {title}?",
				"I didn't mean it, {rank}. I really didn't.",
				"{rank}. I. Um. Sorry. I'll be in my bunk forever.",
				"Tell my crew I tried, {pronounce}.",
				"I didn't even know I was allowed that close to a {rank}.",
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
			"{title}! Your hull! My fault, completely!",
			"I was admiring your ship, {pronounce}. Too closely.",
			"Permission to apologise and then hide, {title}?",
			"I'll buff that scratch out personally, {pronounce}.",
			"Please don't remember my name for this, {title}.",
			"My controls did that. My hands were also there.",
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
			"Bay's stuffed. Any more and rocks ride in my lap.",
			"That's the limit. Rocks are done for now.",
			"Hold's heavy. The ship handles like a brick.",
			"Not another pebble fits.",
			"Full of ore and feeling rich.",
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
			"Full. One man's trash is sitting all over my deck.",
			"I'm out of room and out of restraint.",
			"Every locker's got junk in it now.",
			"That's it. Even the bunk's full of parts.",
			"If I take one more thing the hatch won't shut.",
		};

		// ---- Orders. Said by the leader of a player fleet when the player gives it an order. ----

		public static readonly string[] OrderQueued =
		{
			"Got it, {title}. I'll do that after this.",
			"Added to the list, {title}.",
			"Understood. I'll finish up here first.",
			"On the list, {title}. Right after the current job.",
			"Copy. It's next in line.",
			"Will do, {title}, once I'm done with this.",
			"Noted. One thing at a time.",
		};

		public static readonly string[] OrderStopped =
		{
			"Stopping, {title}.",
			"Orders scrapped. Holding here.",
			"All stop. Waiting on you, {title}.",
			"Holding, {title}.",
			"Copy, killing the engines.",
			"Standing down. Call when you need me.",
			"Parked and waiting, {title}.",
		};

		public static readonly string[] OrderAttack =
		{
			"Going after {target}, {title}.",
			"Copy. Engaging {target}.",
			"{target} it is. Weapons hot.",
			"Copy, {title}. {target}'s my problem now.",
			"Lining up on {target}.",
			"Moving on {target}.",
			"Understood. {target}, coming up.",
		};

		public static readonly string[] OrderDock =
		{
			"Heading in to dock at {target}, {title}.",
			"Copy. Setting course for {target}.",
			"On my way to {target}.",
			"Copy, making for {target}.",
			"{target}, got it. I'll take a bay there.",
			"Docking run to {target}, {title}.",
		};

		public static readonly string[] OrderUndock =
		{
			"Undocking, {title}.",
			"Copy. Releasing clamps.",
			"Pulling out, {title}.",
			"Copy. Backing out of the bay.",
			"Leaving dock now.",
		};

		public static readonly string[] OrderMove =
		{
			"Moving, {title}.",
			"Copy. On my way.",
			"Setting course now.",
			"On the way, {title}.",
			"Copy that. Burning for the mark.",
			"Plotting it now.",
			"Understood, heading there.",
		};

		public static readonly string[] OrderFollow =
		{
			"Falling in behind {target}.",
			"Copy. Following {target}.",
			"On your mark, shadowing {target}.",
			"Sticking with {target}, {title}.",
			"I'll stay on {target}'s tail.",
		};

		public static readonly string[] OrderProtect =
		{
			"I'll watch over {target}, {title}.",
			"Copy. Escorting {target}.",
			"Nobody touches {target}.",
			"I've got {target}'s back.",
			"{target}'s in good hands, {title}.",
			"Copy, staying close to {target}.",
		};

		public static readonly string[] OrderGuard =
		{
			"Copy. I'll guard that spot.",
			"Taking up position, {title}.",
			"Holding that position, {title}.",
			"Copy. I'll keep watch there.",
			"Nothing gets past without me calling it.",
		};

		public static readonly string[] OrderPatrol =
		{
			"Starting the patrol, {title}.",
			"Copy. Running the route.",
			"Copy, making the rounds.",
			"Eyes open. Starting the loop.",
			"On patrol, {title}.",
		};

		public static readonly string[] OrderMine =
		{
			"Going to find some rocks, {title}.",
			"Copy. Starting a mining run.",
			"Copy, warming up the mining laser.",
			"Off to dig, {title}.",
			"Time to go bother some asteroids.",
		};

		public static readonly string[] OrderScavenge =
		{
			"Going scavenging, {title}.",
			"Copy. I'll see what people left lying around.",
			"Copy. Off to pick through the leftovers.",
			"Salvage duty. My favourite, {title}.",
			"I'll bring back anything shiny.",
		};

		public static readonly string[] OrderCollect =
		{
			"Going to pick that up, {title}.",
			"Copy. Tractor beam's coming on once I'm there.",
			"Copy, fetching it.",
			"On the pickup, {title}.",
			"I'll scoop it up.",
		};

		public static readonly string[] OrderTrade =
		{
			"Copy. Starting the trade run, {title}.",
			"I'll go make us some credits.",
			"Copy. Let's find a margin.",
			"Trade run it is, {title}.",
			"Buying low. Hopefully.",
		};

		public static readonly string[] OrderSell =
		{
			"Copy. I'll find a buyer.",
			"Going to sell the cargo, {title}.",
			"I'll get the best price I can, {title}.",
			"Copy, unloading to whoever pays.",
			"Off to market.",
		};

		public static readonly string[] OrderPassengers =
		{
			"Copy. I'll go look for passengers.",
			"Starting passenger runs, {title}.",
			"Copy. I'll be polite to the passengers.",
			"Looking for fares, {title}.",
			"I'll tidy the cabin first.",
		};

		public static readonly string[] OrderRepair =
		{
			"Heading in for repairs, {title}.",
			"Copy. Going to get patched up.",
			"Copy. She needs it.",
			"Off to the repair bay, {title}.",
			"Good. I was running out of tape.",
		};

		public static readonly string[] OrderRearm =
		{
			"Going to restock, {title}.",
			"Copy. Heading off to rearm.",
			"Copy, going for fresh ammunition.",
			"Restocking now, {title}.",
			"I'll fill up the racks.",
		};

		public static readonly string[] OrderReturn =
		{
			"Heading back to base, {title}.",
			"Copy. Returning home.",
			"Homeward, {title}.",
			"Copy, on my way back.",
			"Pointing the nose at home.",
		};

		public static readonly string[] OrderExplore =
		{
			"Copy. I'll have a look around out there.",
			"Going exploring, {title}.",
			"Copy. I'll send back whatever I see.",
			"Off the beaten path it is, {title}.",
			"Let's see what's out there.",
		};

		public static readonly string[] OrderWormhole =
		{
			"Heading for the wormhole, {title}.",
			"Copy. Going through.",
			"Copy. Holding my breath for the jump.",
			"Lining up with the wormhole.",
			"Going through, {title}. See you on the other side.",
		};

		public static readonly string[] OrderJoin =
		{
			"Copy. Moving to join the fleet.",
			"Forming up with them, {title}.",
			"On my way to form up.",
			"Copy, I'll go make friends.",
		};

		public static readonly string[] OrderBuild =
		{
			"Copy. Going to set up the construction.",
			"Heading to the build site, {title}.",
			"Copy. Taking the build job.",
			"I'll get it set up, {title}.",
		};

		public static readonly string[] OrderClaim =
		{
			"Going to claim {target}, {title}.",
			"Copy. {target}'s about to be ours.",
			"Moving to put our name on {target}.",
			"Copy. I'll secure {target}.",
		};

		public static readonly string[] OrderWaitRepair =
		{
			"Copy. Sitting tight until repairs are done.",
			"Holding while we patch up, {title}.",
			"Copy. Nobody touch anything while it mends.",
			"Holding still, {title}.",
		};

		public static readonly string[] OrderOther =
		{
			"Copy that, {title}.",
			"Understood.",
			"Will do, {title}.",
			"On it.",
			"Copy.",
		};

		// ---- Orders that failed, by the reason the game gives. ----

		public static readonly string[] FailedDockDenied =
		{
			"They won't let me dock, {title}.",
			"Docking denied. Scrapping that order.",
			"No entry for me there, {title}.",
			"They turned me away at the door.",
		};

		public static readonly string[] FailedNoPath =
		{
			"I can't find a way there, {title}.",
			"No route to it. I'm giving up on that one.",
			"Navigation says you can't get there from here.",
			"Every route dead ends, {title}.",
		};

		public static readonly string[] FailedNoCredits =
		{
			"Not enough credits for this, {title}.",
			"We're short on credits. Dropping the order.",
			"The account says no, {title}.",
			"Can't pay for it. Standing down from that one.",
		};

		public static readonly string[] FailedTimeout =
		{
			"That one's taking too long, {title}. Dropping it.",
			"Giving up on that order. Got nowhere.",
			"I've waited long enough, {title}. Calling it.",
			"Nothing came of that order. Moving on.",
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
			"Testing, testing. Is this thing on?|Sadly, yes.|You're coming through, {pronounce}.",
			"I've been humming the same tune for an hour.|Please stop.|I hadn't noticed, {title}.",
			"What's for dinner tonight?|Something from a tube.|Ration pack, I expect, {pronounce}.",
			"My chair's broken again.|Sit on it gently.|I'll report it, {rank}.",
			"I named my ship last night.|Don't tell me.|What did you choose, {title}?",
			"Anyone else talk to their console?|Only when it talks back.|Now and then, {pronounce}.",
			"I finally read the ship's manual.|Why?|Anything useful, {title}?",
			"What would you do with a million credits?|Lose it.|Save it, {pronounce}.",
			"I'm growing a plant in the cockpit.|Is it alive?|How's it doing, {rank}?",
			"My socks don't match.|Nobody can see your socks.|Your secret's safe, {title}.",
			"Anyone up for cards after this?|You cheat.|If there's time, {pronounce}.",
			"I keep forgetting what day it is.|All of them are work days.|I've lost count too, {rank}.",
			"I slept in the pilot's seat.|Your back will remember.|You should rest, {title}.",
			"Who keeps leaving the channel open?|Not me.|Checking mine now, {pronounce}.",
			"Is cereal soup?|Not on this channel.|I couldn't say, {title}.",
			"I sneezed inside my helmet.|Condolences.|Bless you, {pronounce}.",
			"Some days the stars look fake.|Go to bed.|Long hours will do that, {rank}.",
			"Anyone miss rain?|I miss not hearing about rain.|I do, {title}.",
			"I've had this headache since breakfast.|Drink some water.|Take it easy, {pronounce}.",
			"My mother still asks when I'll get a real job.|Mine gave up.|You've got one, {title}.",
			"The seats on these things are criminal.",
			"I had a great idea and lost it.",
			"Note to self: buy more socks.",
			"I'd pay good money for fresh fruit.",
			"Quiet channel today. I'll fix that.",
			"I've been meaning to clean this cockpit since last year.",
			"Whoever borrowed my mug, I know.",
			"Just me and the hum of the engines.",
			"Stretching my legs. Well, one of them.",
			"Remind me to call home later.",
			"Somebody tell me a joke.",
			"I counted the rivets. There are a lot.",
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
			"Loyalty's extra.",
			"Half up front. Always.",
			"Heroics are billed separately.",
			"I've got a price list and a short temper.",
			"Read the small print? I write the small print.",
			"Retirement's one good contract away. Has been for years.",
			"Who's buying the drinks?|Not the client.|I've got this round, {pronounce}.",
			"Ever turned down a job?|Once. Felt awful.|A couple, {title}.",
			"I keep receipts for everything.",
			"Friendship's free. Escorts aren't.",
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
			"Faces change. Transponders lie.",
			"I've got a good memory for debts.",
			"Patience pays better than speed.",
			"Some people really should change their ship name.",
			"Paperwork's the worst part of this job.",
			"Ever let one go?|Never admit to that.|Not that I'd report, {pronounce}.",
			"Best bounty you ever had?|The one that paid on time.|Still waiting for it, {title}.",
			"I sleep with one eye on the board.",
			"Everyone's somebody's payday.",
			"Running never helps. It just adds travel costs.",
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
			"I've had six names this year.",
			"Honest work? Tried it. Itchy.",
			"If anyone asks, I'm a florist.",
			"Keep your mouth shut and your lights low.",
			"I don't steal. I relocate.",
			"Got any alibis spare?|Selling or buying?|I can vouch for you, {title}.",
			"Where did you get that?|Found it.|Best not to ask, {pronounce}.",
			"Paid a fine once. Never again.",
			"Trust nobody. Especially me.",
			"My face is better in low light.",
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
			"Ten hours of rock for one decent seam.",
			"My back aches just thinking about ore.",
			"I dream in grey. Grey rocks, mostly.",
			"Anyone else name their asteroids?|Just you.|Only the big ones, {title}.",
			"Hard day?|Rock hard.|Nothing unusual, {pronounce}.",
			"One big strike and I'm out of here.",
			"I know more about gravel than any person should.",
			"Miners don't retire. We just settle.",
		};

		// Only while the mining order is actually cutting a rock.
		public static readonly string[] MiningNow =
		{
			"This rock's stubborn.",
			"Nice vein here.|Save me some.|Good find, {title}.",
			"Laser's running warm.",
			"Loose bits everywhere. Watch yourself.",
			"I can practically smell the credits.",
			"Cutting through nicely.",
			"Steady beam. Steady pay.",
			"This one's fighting back.",
			"Dust all over the viewport.",
			"Almost through the crust.",
			"How's your rock?|Lumpy.|Coming along, {rank}.",
			"Come on, crack.",
			"Good chunks coming off this one.",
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
			"Rust is just flavour.",
			"I've got three left-hand seats and no right.",
			"No such thing as junk, only slow buyers.",
			"Finders keepers is basically law.",
			"My ship's made of other ships.",
			"Strangest thing you ever pulled out of a wreck?|A birthday card.|A working kettle, {title}.",
			"One of these days I'll find something that still has a warranty.",
			"I can smell good salvage. Through vacuum. Don't ask.",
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
			"Margins are thin enough to shave with.",
			"The market giveth and mostly taketh.",
			"Looking for something cheap that somebody else wants dear.",
			"What's selling?|Anything but what I had.|I'm still checking, {pronounce}.",
			"Empty ship, full of ideas.",
			"Accountant says I'm fine. Accountant's me.",
			"Never fall in love with your stock.",
		};

		// A trader with cargo aboard.
		public static readonly string[] TraderLoaded =
		{
			"Hope this cargo's worth the trouble.",
			"Carrying goods. Please nobody be a pirate.",
			"Running on schedule, for once.",
			"Somebody had better want what I'm hauling.",
			"Insurance on this load cost a fortune.",
			"Every bump, I hear profit cracking.",
			"Nobody look at my hold.",
			"This lot had better not drop in price before I get there.",
			"What are you carrying?|Trade secret.|Just the usual, {title}.",
			"Heavy ship, light heart.",
			"I've already spent the money from this run. Mentally.",
		};

		public static readonly string[] Patrol =
		{
			"Patrol going fine so far.|Copy.|Copy, {rank}.",
			"Radio check.|Five by five.|Reading you, {title}.",
			"Keeping an eye on things.",
			"Nothing to report.",
			"Long route today.",
			"Let's all get home in one piece.",
			"Same stars, same route.",
			"Logging another quiet leg.",
			"Eyes up, everyone.",
			"Anything on your side?|Nothing.|All quiet, {pronounce}.",
			"I know every rock on this beat.",
			"Someone's got to do the rounds.",
			"Coffee count is low. Morale follows.",
		};

		// Only for a patrol of two or more ships.
		public static readonly string[] PatrolGroup =
		{
			"Stay with the formation.",
			"Keep it tight, people.",
			"Formation check.|In position.|In position, {pronounce}.",
			"Watch your spacing.",
			"Stay on my wing.",
			"No wandering off.",
			"You're drifting.|Am not.|Correcting, {rank}.",
			"Everyone accounted for?|Think so.|All here, {title}.",
			"Neat and tidy, people. Someone might be watching.",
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
			"{faction}, fine day for it.|If you say so.",
			"Hello there, {pronounce}. Long way from home?|Aren't we all.",
			"{rank}, good hunting out here.|Just working, same as you.",
			"{faction} ship, your paint looks fresh.|Took all week. Thanks for noticing.",
			"Any tips on the local prices, {pronounce}?|Buy early, complain often.",
			"{faction}, I'm not looking to bother you.|Good. Same here.",
			"Quiet neighbourhood, isn't it, {rank}?|It was until the small talk.",
		};

		/// <summary>"taunt|comeback" between enemies. Placeholders describe the enemy being spoken to.</summary>
		public static readonly string[] Taunts =
		{
			"{faction}. Of course it is.|Nice to see you too.",
			"I can smell {faction} from here.|Then stop sniffing.",
			"Didn't know they let {faction} out in public.|Says the one talking to strangers.",
			"I've seen cargo pods fly better than that.|And yet you keep watching.",
			"Did anyone actually train you?|More than whoever taught you manners.",
			"Nobody here likes your lot, {faction}.|I'll try to sleep at night.",
			"Keep your channel to yourself.|You called me.",
			"Still flying that thing? Brave.|Still talking? Braver.",
			"{faction} manners. Charming as ever.|Learned them from yours.",
			"Don't expect a wave.|I'd only have to return it.",
			"You lot still owe people money?|Send the bill to your imagination.",
			"I'm logging this sighting. Under pests.|Spell my name right.",
			"Every time I see {faction}, my day gets longer.|Then look the other way.",
			"Your side's got some nerve.|And yours has none.",
			"I'd say it's good to see you, but I don't lie.|First time for everything.",
		};

		// Miners, traders and scavengers facing an enemy: they warn off rather than pick a fight.
		public static readonly string[] WaryWarnings =
		{
			"{faction} ship, keep your distance.|Wasn't coming closer.",
			"I don't want anything to do with you.|Feeling's mutual.",
			"Not today, {faction}.|Not any day, I hope.",
			"I see you, {faction}. Just so you know.|Congratulations on your eyes.",
			"Stay on your side.|Show me the line and I will.",
			"I've heard about your lot.|All good things, I'm sure.",
		};

		public static readonly string[] OutlawTaunts =
		{
			"Look what drifted into my patch.|Didn't see your name on it.",
			"Lovely ship. Shame about the owner.|Shame about your whole operation.",
			"Watch yourself, {faction} lapdog.|Watch your own wanted poster.",
			"Law-abiding folk. I can hear the boredom.|I can hear the unpaid fines.",
			"You look like someone who pays taxes.|You look like someone who doesn't bathe.",
			"Passing through my sky for free, are you?|Send me an invoice.",
		};

		// Only against a target that has cargo aboard.
		public static readonly string[] OutlawDemands =
		{
			"That's a nice full hold you've got.|Eyes off it.",
			"Heavy ship. What's in the back?|Nothing for you.",
			"I'd love a look at your cargo manifest.|I'd love a quiet channel.",
			"Careful with all that cargo. Things go missing.|Not near me they don't.",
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
			"{station}, {ship}. Nice lights you've got.|Thank you, {ship}. We dust them.",
			"{station} control, {ship}. Do you read?|Every word, {ship}.",
			"{station}, {ship}. How's life in there?|Cramped, {ship}. How's yours?",
			"{station}, {ship}. Not stopping today.|Suit yourself, {ship}. Fly safe.",
			"{station} control, {ship}. Wave if you can see me.|{ship}, we're not doing that.",
			"{station}, {ship}. Any messages for me?|Nothing on file, {ship}.",
			"{station}, {ship} going by.|Copy, {ship}. Noted.",
		};

		// Only a ship that is on its way to dock here, and is allowed to.
		public static readonly string[] DockRequests =
		{
			"{station} control, {ship}. Requesting docking clearance.|{ship}, you're cleared. Come on in.",
			"{station}, {ship} inbound to dock.|Copy, {ship}. Bay's open.",
			"{station} control, {ship}. Got room for one more?|We do, {ship}. Bring her in.",
			"{station}, {ship}. Coming home for a bit.|Copy, {ship}. Lights are on.",
			"{station} control, {ship} on final.|{ship}, looking good. Continue.",
			"{station}, {ship}. Permission to park?|Granted, {ship}. Mind the paint.",
			"{station} control, {ship}. Need a berth.|You've got one, {ship}.",
			"{station}, {ship}. Lining up now.|Copy, {ship}. Nice and slow.",
			"{station} control, {ship}. Requesting entry.|{ship}, doors are yours.",
		};

		public static readonly string[] DockRequestsCargo =
		{
			"{station}, {ship}. Inbound with cargo.|Copy, {ship}. Cleared to dock.",
			"{station} control, {ship}. Bringing in a load.|{ship}, come on in. Go easy on the clamps.",
			"{station}, {ship}. Got goods aboard, requesting a bay.|Copy, {ship}. Bring them in.",
			"{station} control, {ship}, heavy and inbound.|{ship}, take the turn wide. Cleared.",
			"{station}, {ship}. Delivery for you, maybe.|We'll take a look, {ship}. Cleared to dock.",
		};

		// Inbound, damaged, and the station has repair facilities.
		public static readonly string[] DockRequestsDamaged =
		{
			"{station}, {ship}. I'm damaged, requesting docking.|{ship}, cleared. Repair crews are standing by.",
			"{station} control, {ship}. Coming in banged up.|Copy, {ship}. Take it slow. We'll patch you up.",
			"{station}, {ship}. Hull's a mess. Need to come in.|Come straight in, {ship}.",
			"{station} control, {ship}. Limping in.|We see you, {ship}. Crews are waiting.",
		};

		public static readonly string[] DockRefused =
		{
			"{station} control, {ship}. Requesting docking.|Negative, {ship}. You're not cleared.",
			"{station}, {ship}. Any room for us?|Not for you, {ship}.",
			"{station} control, {ship}. Asking to dock.|Denied, {ship}. Move along.",
		};

		public static readonly string[] DockBaysFull =
		{
			"{station}, {ship}. Requesting docking.|Sorry, {ship}. Every bay's taken.",
			"{station} control, {ship}. One bay, please.|All full, {ship}. Sorry.",
			"{station}, {ship} looking to dock.|No space, {ship}. Try again later.",
		};

		// ---- Said the moment a ship actually docks or undocks. ----

		public static readonly string[] Docked =
		{
			"{station}, {ship}. We're in.|Copy, {ship}. Clamps locked.",
			"{station} control, {ship} docked.|Welcome aboard, {ship}.",
			"{station}, {ship}. Engines off.|Copy, {ship}. Stretch your legs.",
			"{station} control, {ship}. Safely in.|Good to have you, {ship}.",
			"{station}, {ship}. Parked.|Nice landing, {ship}. Mostly.",
		};

		public static readonly string[] Undocked =
		{
			"{station}, {ship}. Clear of the bay.|Copy, {ship}. Safe flying.",
			"{station} control, {ship} heading out.|See you, {ship}.",
			"{station}, {ship}. Out of your hair.|Copy, {ship}. Come back soon.",
			"{station} control, {ship}. We're away.|Safe trip, {ship}.",
			"{station}, {ship}. Thanks for having us.|Any time, {ship}.",
		};

		// The station's answer when it is the player's ship.
		public static readonly string[] PlayerDocked =
		{
			"Clamps locked. Welcome aboard, {pronounce}.",
			"You're docked, {pronounce}.",
			"Bay doors shut. Make yourself at home, {pronounce}.",
			"Good docking, {pronounce}.",
			"Welcome in, {pronounce}.",
		};

		public static readonly string[] PlayerUndocked =
		{
			"You're clear of the bay, {pronounce}. Safe flying.",
			"Undock complete. See you, {pronounce}.",
			"You're free to manoeuvre, {pronounce}.",
			"Bay's clear. Good flying, {pronounce}.",
			"Come back in one piece, {pronounce}.",
		};

		// ---- Station announcements with nobody calling in. ----

		public static readonly string[] StationAnnouncements =
		{
			"All traffic, {station} control. Keep the docking lanes clear.",
			"{station} control to all ships, go slow on approach.",
			"This is {station}. Monitoring all channels.",
			"Welcome to {station}.",
			"All crew, follow safety procedures. Yes, all of you.",
			"All crew, whoever took the last of the coffee, confess.",
			"{station} control. Lost property has one left boot.",
			"This is {station}. Please stop leaving crates in the corridors.",
			"{station} to all traffic. Signal your intentions. Clearly.",
			"{station} control. We're open. Be nice to the staff.",
			"Morning, everyone. Or evening. Who knows. {station} out.",
			"All hands, {station}. Wash your own mugs.",
		};

		public static readonly string[] AnnounceRepairs =
		{
			"{station} here. Our repair bays are taking ships.",
			"{station}. Dents, scorches, bad decisions: we fix two of those.",
			"Repair crews at {station} are free to take your ship.",
		};

		public static readonly string[] AnnounceBaysFull =
		{
			"All traffic, {station}. Our bays are full.",
			"{station} control. No free bays. Please don't ask nicely either.",
			"Full house at {station}. Hold off docking.",
		};

		public static readonly string[] AnnounceHostiles =
		{
			"All ships, {station} control. Unfriendly ships nearby.",
			"{station} to all traffic: we have unwelcome visitors.",
			"{station} control. Unfriendly ships close by. Watch yourselves.",
			"All traffic, we have unwelcome company near {station}.",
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
			"There's a draught in here. There shouldn't be.",
			"Half my panel's red.",
			"She's holding together out of spite.",
			"I've got more patches than hull.",
			"Something smells burnt.",
			"If you hear screaming, that's the metal.",
			"Not my best day.",
			"I'd like a repair dock and a lie down.",
			"Note to self: duck next time.",
			"The hull's thinner than my patience.",
		};

		// ---- Easter eggs. A rare replacement for a normal line. ----
		//
		// "J:" requires the first speaker to be lower-ranked; "S:" requires the first speaker to be higher-ranked.
		// Paired eggs require one faction and different ranks. Single-speaker eggs are unprefixed one-liners.
		// The local player is always senior to members of the player faction, regardless of displayed rank.
		// {title}, {pronounce} and {rank} are the senior's. {senior_pet} is Mommy or Daddy, {junior_pet} girl or boy.
		// {ship}, {station} and {target} work where the normal set has them.

		private static readonly string[] EggBump =
		{
            "J:Sorry, {senior_pet}-... err, I mean {rank}! Sorry, {rank}!|Careful there, {junior_pet}.|Y-yes, {rank}. Careful. Very. I'm going now.",
			"Bonk. Sorry.",
		};

		private static readonly string[] EggBumpedCommander =
		{
			"J:I'm so sorry, {senior_pet}-... {title}! I said {title}!|You can buy me dinner first next time.|D-dinner? I mean, repairs! I'll pay for repairs!",
			"J:I bonked the boss. I'm cooked, aren't I?|Medium rare. Relax.|Th-thank you, {title}. I'll be over here. Marinating.",
		};

		private static readonly string[] EggMiningHoldFull =
		{
			"J:Hold's full, {senior_pet}-... err, {title}! Full, {title}.|Good {junior_pet}. Go sell it.|I-I'm going! Selling! Right now!",
			"I mined so much rock I'm basically geology now.",
		};

		private static readonly string[] EggScavengingHoldFull =
		{
			"J:Look how much I found, {senior_pet}-... I mean {title}!|Very proud of you, {junior_pet}.|Please don't. My face is doing a thing.",
			"It's not hoarding if it's in a ship.",
		};

		private static readonly string[] EggOrderQueued =
		{
			"J:Got it, {senior_pet}-... err, sorry! I mean {title}. I'll do that after this.|Good {junior_pet}.|Wh-wha... Yes! After this! Bye!",
			"J:Added to my side quests, {title}.|It's a main quest, {junior_pet}.|O-oh. Main quest. Understood. Locking in.",
		};

		private static readonly string[] EggOrderStopped =
		{
			"J:Stopping, {senior_pet}-... {title}. Stopping. Both my engines and my mouth.|Just the engines, {junior_pet}.|Y-yes. Mouth stays on. No! I mean... stopping.",
			"Buffering. Please hold.",
		};

		private static readonly string[] EggOrderAttack =
		{
			"J:{target}? Say less, {senior_pet}-... {title}! {title}.|Eager. I like it. Off you go, {junior_pet}.|I'm not eager! I'm normal! Going!",
			"Lock in mode. {target}, it's nothing personal. It's a bit personal.",
		};

		private static readonly string[] EggOrderDock =
		{
			"J:Docking at {target}. Will you be proud of me, {senior_pet}-... err, {title}?|If you don't scrape the paint, {junior_pet}.|N-no scraping. I promise. Please forget the other part.",
			"POV: me pretending I can park at {target}.",
		};

		private static readonly string[] EggOrderUndock =
		{
			"J:Leaving now. Miss you already, {senior_pet}-... {title}! That's not standard phrasing.|Miss you too, {junior_pet}.|I'm switching off my radio and also my whole life.",
			"And she's out. No thoughts, just thrusters.",
		};

		private static readonly string[] EggOrderMove =
		{
			"J:On my way, {senior_pet}-... err, {title}.|Take your time, {junior_pet}.|Nope! Going fast! Very fast! Away from this!",
			"Zooming. Respectfully.",
		};

		private static readonly string[] EggOrderFollow =
		{
			"J:Following {target}. I'd follow you anywhere, {senior_pet}-... I mean it's my job!|Is it, {junior_pet}?|It's in the contract! Section... some section!",
			"I'm {target}'s biggest fan now. Normal distance. Mostly.",
		};

		private static readonly string[] EggOrderProtect =
		{
			"J:{target} is my emotional support assignment now, {title}.|And what am I, {junior_pet}?|Y-you're... my emotional support {title}. Please end the call.",
			"Anyone touches {target}, I'm crashing out.",
		};

		private static readonly string[] EggOrderGuard =
		{
			"J:I'll guard it with my life, {senior_pet}-... {title}.|Guard it with your eyes first, {junior_pet}.|Eyes. Yes. Open. Both of them. Sorry.",
			"I am the security camera now.",
		};

		private static readonly string[] EggOrderPatrol =
		{
			"J:Patrol started, {senior_pet}-... err, {title}. Want updates every minute?|Every five, clingy {junior_pet}.|I'm not clingy! ...Four minutes?",
			"Walking my little loop like a Roomba.",
		};

		private static readonly string[] EggOrderMine =
		{
			"J:Yes, {senior_pet}-... {title}! I'll bring you the shiniest rock.|I'll hold you to that, {junior_pet}.|The shiniest. The very. Oh no, I have to deliver.",
			"Rock and stone. Mostly rock.",
		};

		private static readonly string[] EggOrderScavenge =
		{
			"J:I'll bring you something nice, {senior_pet}-... {title}.|You're like a little cat, {junior_pet}.|M-meow? No. Ignore that. That was worse.",
			"Off to raid space's clearance bin.",
		};

		private static readonly string[] EggOrderCollect =
		{
			"J:Fetching it, {senior_pet}-... err, {title}!|Fetch, {junior_pet}.|I'm not a... Going. Tail's not wagging. I don't have one.",
			"Yoink incoming.",
		};

		private static readonly string[] EggOrderTrade =
		{
			"J:I'll make you so much money, {senior_pet}-... {title}.|That's my {junior_pet}.|Y-your... yes. Your trader. Who trades. Bye!",
			"Time to farm credits and aura.",
		};

		private static readonly string[] EggOrderSell =
		{
			"J:Selling it all, {title}. Will I get headpats?|A payslip, {junior_pet}.|A payslip is also fine. Great, even. Wow.",
			"Going full infomercial on this cargo.",
		};

		private static readonly string[] EggOrderPassengers =
		{
			"J:Yes, {senior_pet}-... {title}. I'll be on my best behaviour.|First time for everything, {junior_pet}.|Rude. Fair. But rude.",
			"Customer service voice: activated. Help me.",
		};

		private static readonly string[] EggOrderRepair =
		{
			"J:Going for repairs. Don't worry about me, {senior_pet}-... {title}!|I do worry, {junior_pet}.|You can't just say that on an open channel!",
			"Spa day for the ship.",
		};

		private static readonly string[] EggOrderRearm =
		{
			"J:Restocking, {senior_pet}-... err, {title}. Want anything from the shop?|Just you back in one piece, {junior_pet}.|I... ammunition. I'm buying ammunition. Only.",
			"Going shopping. It's self care if it goes bang.",
		};

		private static readonly string[] EggOrderReturn =
		{
			"J:Coming home, {senior_pet}-... {title}.|Dinner's getting cold, {junior_pet}.|There's dinner? Wait. That was a joke. Right. I knew that.",
			"Going home. Socially exhausted anyway.",
		};

		private static readonly string[] EggOrderExplore =
		{
			"J:I'll send you postcards, {senior_pet}-... {title}.|Write neatly, {junior_pet}.|With hearts on the... no hearts! Zero hearts!",
			"Main character goes to see the unknown.",
		};

		private static readonly string[] EggOrderWormhole =
		{
			"J:If I don't come back, {senior_pet}-... {title}, you were great.|You're coming back, {junior_pet}. That's an order.|...Yes, {title}. Okay. Wow. Going.",
			"Into the space toilet we go.",
		};

		private static readonly string[] EggOrderJoin =
		{
			"J:Joining them. But you're still my favourite, {senior_pet}-... {title}.|I know, {junior_pet}.|You KNOW? How long have you known?",
			"New group chat, who dis.",
		};

		private static readonly string[] EggOrderBuild =
		{
			"J:I'll build it for you, {senior_pet}-... {title}.|Show me when it's done, {junior_pet}.|I'll draw it too. No, I won't. Why did I say that?",
			"Some assembly required. Instructions missing.",
		};

		private static readonly string[] EggOrderClaim =
		{
			"J:I'll claim {target} for you, {senior_pet}-... {title}.|Bring it home, {junior_pet}.|Yes! Bringing! Home! Which is a normal word!",
			"{target}, I licked it. It's ours.",
		};

		private static readonly string[] EggOrderWaitRepair =
		{
			"J:Waiting here like a good... like a pilot, {title}.|Like a good what, {junior_pet}?|PILOT. Like a good pilot. Repairs going great.",
			"Sitting here doing nothing. Finally, my skill set.",
		};

		private static readonly string[] EggOrderOther =
		{
			"J:Yes, {senior_pet}-... err, {title}.|Mm-hm, {junior_pet}?|Nothing! I said {title}! Check the logs! Don't check the logs!",
			"Say less. No, actually, say more. I didn't get it.",
		};

		private static readonly string[] EggFailedDockDenied =
		{
			"J:They won't let me in, {senior_pet}-... {title}.|Want me to have words with them, {junior_pet}?|N-no! Please! That's so much worse!",
			"Rejected at the door. My aura is in the negatives.",
		};

		private static readonly string[] EggFailedNoPath =
		{
			"J:I'm lost, {senior_pet}-... {title}.|Stay put, {junior_pet}. We'll find you a way.|I'm not lost-lost. Just... emotionally.",
			"The map said no and honestly so would I.",
		};

		private static readonly string[] EggFailedNoCredits =
		{
			"J:We're broke, {senior_pet}-... {title}. Can I have my allowance?|Do your chores first, {junior_pet}.|I meant budget! Operating budget!",
			"Card declined. In front of everyone.",
		};

		private static readonly string[] EggFailedTimeout =
		{
			"J:I waited so long for you, {title}. For the order! For the order.|Patient {junior_pet}.|Please stop. I'm returning to radio silence.",
			"Left on read by reality.",
		};

		private static readonly string[] EggAnyone =
		{
			"S:Comms check.|Loud and clear, {senior_pet}-... err, sorry! I mean {pronounce}.|Clearer than I expected, {junior_pet}.|I-it's the antenna! The antenna made me say it!",
			"J:Comms check, {senior_pet}-... {title}!|Reading you, {junior_pet}.|Pretend the first one was static. Please.",
			"S:Did you eat today?|Yes, {senior_pet}-... {pronounce}. Yes, {pronounce}.|Vegetables too, {junior_pet}?|...Define vegetables. Please stop smiling, I can hear it.",
			"S:Get some rest.|Okay, {senior_pet}. Wait. NO.|Goodnight, {junior_pet}.|I'm never sleeping again.",
			"S:Nice work today.|Thank you, {senior_pet}-... {pronounce}!|You're welcome, {junior_pet}.|Can you not? I'm trying to be professional over here.",
			"J:Six seven.|No.|Six seven, {pronounce}.",
			"I'm delulu but my fuel gauge agrees with me.",
			"J:Someone rate my aura. Be gentle.|Negative one thousand.|I couldn't possibly, {title}.",
			"J:Chat, is this real?|There is no chat.|I'm listening, {pronounce}.",
			"J:I'm in my nebula era.|Get out of it.|It suits you, {rank}.",
			"J:I've been staring at a dot for ten minutes like that penguin.|Do not walk off.|Stay with us, {title}.",
		};

		private static readonly string[] EggMercenary =
		{
			"S:What's the contract say?|Whatever you want it to, {senior_pet}-... {pronounce}.|Bold terms, {junior_pet}.|I'll redraft it. I'll redraft my whole personality.",
			"No cap, I'd betray anyone for dental.",
		};

		private static readonly string[] EggBountyHunter =
		{
			"S:Got a lead?|Yes, {senior_pet}-... {pronounce}. A lead. Only a lead.|Find anything else, {junior_pet}?|My dignity is still missing.",
			"There's a tiger loose on the bounty board and nobody will take the job.",
		};

		private static readonly string[] EggOutlaw =
		{
			"S:Where's my cut?|Right here, {senior_pet}-... {pronounce}!|Cute. Still short, {junior_pet}.|I'm not cute! I'm a feared criminal!",
			"I'm not a criminal, I'm a side quest.",
		};

		private static readonly string[] EggMiner =
		{
			"S:How's the quota?|Nearly there, {senior_pet}-... {pronounce}.|Nearly, {junior_pet}?|Don't say it like that. I'll dig faster. I'll dig so fast.",
			"The rocks don't know I'm having a bad day. Selfish.",
		};

		private static readonly string[] EggMiningNow =
		{
			"J:Look how clean this cut is, {senior_pet}-... {title}.|Good {junior_pet}.|The laser is shaking. I'm not shaking. The laser.",
			"Let him cook. It's me. I'm him. It's the rock that's cooking.",
		};

		private static readonly string[] EggScavenger =
		{
			"S:Don't touch anything weird.|Yes, {senior_pet}-... {pronounce}.|Hands where I can see them, {junior_pet}.|You can't see my hands! ...Can you?",
			"One wreck a day keeps the rent away.",
		};

		private static readonly string[] EggTrader =
		{
			"S:Did you check the prices?|Twice, {senior_pet}-... {pronounce}.|Look at you, {junior_pet}.|Please don't look at me. Look at the prices.",
			"Girl math says an empty hold is basically profit.",
		};

		private static readonly string[] EggTraderLoaded =
		{
			"J:Cargo's strapped down like you taught me, {senior_pet}-... {title}.|Such a good listener, {junior_pet}.|I'm hanging up. Can you hang up on a radio?",
			"Precious cargo. By which I mean me. Also the boxes.",
		};

		private static readonly string[] EggPatrol =
		{
			"S:Report.|All clear, {senior_pet}-... {pronounce}!|All clear what, {junior_pet}?|{pronounce}! All clear, {pronounce}! Only {pronounce}!",
			"Nothing happening. Ten out of ten. No notes.",
		};

		private static readonly string[] EggPatrolGroup =
		{
			"S:Tighten up.|Yes, {senior_pet}... yes, {pronounce}.|Closer. Good {junior_pet}.|If I get any closer to the floor I'll fall through it.",
			"This formation ate and left no crumbs.",
		};

		private static readonly string[] EggPassingCalls =
		{
			"J:{station}, {ship}. Passing by. Just wanted to hear your voice, {senior_pet}-... {station}!|You've heard it now, {junior_pet}.|That was a radio check! A very normal radio check!",
			"{station}, {ship}. Am I your favourite ship?|{ship}, you're in the top forty.",
		};

		private static readonly string[] EggDockRequests =
		{
			"J:{station}, {ship}. Can I come in, {senior_pet}-... control! Control.|Come in, {junior_pet}. Wipe your feet.|Y-yes. Wiping. I have no feet on this ship. Docking.",
			"J:{station}, {ship}. Requesting a bay and a little validation.|You're doing great, {junior_pet}.|...I wasn't ready for you to actually say it.",
		};

		private static readonly string[] EggDockRequestsCargo =
		{
			"J:{station}, {ship}. Brought you presents, {senior_pet}-... control.|For me? Good {junior_pet}.|It's a sales delivery! You're paying for them!",
			"{station}, {ship}. Inbound with snacks. Well, cargo.|{ship}, if it's snacks, you skip the queue.",
		};

		private static readonly string[] EggDockRequestsDamaged =
		{
			"J:{station}, {ship}. I got hurt, {senior_pet}-... control.|Come here, {junior_pet}. We'll patch you up.|Don't use that voice, I'll cry on the channel.",
			"{station}, {ship}. This is fine. Everything is fine. Let me in.|Copy, {ship}. Bringing the extinguisher.",
		};

		private static readonly string[] EggDockRefused =
		{
			"J:{station}, {ship}. Please? Pretty please, {senior_pet}-... control?|Absolutely not, {junior_pet}.|Okay, that hurt and confused me equally.",
			"{station}, {ship}. Do you know who I am?|Yes, {ship}. That's the problem.",
		};

		private static readonly string[] EggDockBaysFull =
		{
			"J:{station}, {ship}. Can you squeeze me in, {senior_pet}-... control?|Wait your turn, {junior_pet}.|Waiting. Quietly. Forever. Thank you.",
			"{station}, {ship}. I can double park.|{ship}, you cannot.",
		};

		private static readonly string[] EggDocked =
		{
			"J:{station}, {ship}. I'm home, {senior_pet}-... control!|Welcome home, {junior_pet}.|I meant docked! The word is docked!",
			"{station}, {ship}. Parked first try. Nobody saw it?|We saw, {ship}. We clapped.",
		};

		private static readonly string[] EggUndocked =
		{
			"J:{station}, {ship}. Leaving now. Love you, bye.|Love you too, {junior_pet}.|THAT WAS AUTOPILOT. My mouth's autopilot!",
			"{station}, {ship}. Off to touch some vacuum.|{ship}, keep your helmet on while you do.",
		};

		private static readonly string[] EggPlayerDocked =
		{
			"J:Welcome back, {senior_pet}-... err, {pronounce}!|Happy to be back, {junior_pet}.|N-noted! Clamps locked! Goodbye!",
		};

		private static readonly string[] EggPlayerUndocked =
		{
			"J:Come back soon, {senior_pet}-... {pronounce}.|Will you wait up, {junior_pet}?|It's my shift! I'm required to be here! Fly safe!",
		};

		private static readonly string[] EggStationAnnouncements =
		{
			"{station} control. To whoever keeps saying six seven on this channel: we know your ship.",
			"This is {station}. Please stop aura farming in the docking lanes.",
		};

		private static readonly string[] EggAnnounceRepairs =
		{
			"{station} repairs. We can fix your hull. We cannot fix your situationship.",
		};

		private static readonly string[] EggAnnounceBaysFull =
		{
			"{station}. We're full. It's not you. Actually, some of it's you.",
		};

		private static readonly string[] EggAnnounceHostiles =
		{
			"{station} control. Unfriendly ships nearby. Vibes are rancid.",
		};

		private static readonly string[] EggDamaged =
		{
			"S:I've taken a hit. Talk to me.|Right here, {senior_pet}-... {pronounce}!|Keep talking, {junior_pet}. It helps.|It does not help if I keep saying things like that!",
			"J:I'm hit pretty bad, {senior_pet}-... {title}.|Stay with me, {junior_pet}.|Staying. Blushing and leaking, but staying.",
			"This is fine.",
			"Hull's cooked. I'm cooked. We're all cooked.",
		};

		public static string[] BumpEggs => EggBump;

		// Declared last: it refers to the arrays above, which must exist first.
		private static readonly Dictionary<string[], string[]> Eggs = new Dictionary<string[], string[]>
		{
			{ BumpedCommander, EggBumpedCommander },
			{ MiningHoldFull, EggMiningHoldFull },
			{ ScavengingHoldFull, EggScavengingHoldFull },
			{ OrderQueued, EggOrderQueued },
			{ OrderStopped, EggOrderStopped },
			{ OrderAttack, EggOrderAttack },
			{ OrderDock, EggOrderDock },
			{ OrderUndock, EggOrderUndock },
			{ OrderMove, EggOrderMove },
			{ OrderFollow, EggOrderFollow },
			{ OrderProtect, EggOrderProtect },
			{ OrderGuard, EggOrderGuard },
			{ OrderPatrol, EggOrderPatrol },
			{ OrderMine, EggOrderMine },
			{ OrderScavenge, EggOrderScavenge },
			{ OrderCollect, EggOrderCollect },
			{ OrderTrade, EggOrderTrade },
			{ OrderSell, EggOrderSell },
			{ OrderPassengers, EggOrderPassengers },
			{ OrderRepair, EggOrderRepair },
			{ OrderRearm, EggOrderRearm },
			{ OrderReturn, EggOrderReturn },
			{ OrderExplore, EggOrderExplore },
			{ OrderWormhole, EggOrderWormhole },
			{ OrderJoin, EggOrderJoin },
			{ OrderBuild, EggOrderBuild },
			{ OrderClaim, EggOrderClaim },
			{ OrderWaitRepair, EggOrderWaitRepair },
			{ OrderOther, EggOrderOther },
			{ FailedDockDenied, EggFailedDockDenied },
			{ FailedNoPath, EggFailedNoPath },
			{ FailedNoCredits, EggFailedNoCredits },
			{ FailedTimeout, EggFailedTimeout },
			{ Anyone, EggAnyone },
			{ Mercenary, EggMercenary },
			{ BountyHunter, EggBountyHunter },
			{ Outlaw, EggOutlaw },
			{ Miner, EggMiner },
			{ MiningNow, EggMiningNow },
			{ Scavenger, EggScavenger },
			{ Trader, EggTrader },
			{ TraderLoaded, EggTraderLoaded },
			{ Patrol, EggPatrol },
			{ PatrolGroup, EggPatrolGroup },
			{ PassingCalls, EggPassingCalls },
			{ DockRequests, EggDockRequests },
			{ DockRequestsCargo, EggDockRequestsCargo },
			{ DockRequestsDamaged, EggDockRequestsDamaged },
			{ DockRefused, EggDockRefused },
			{ DockBaysFull, EggDockBaysFull },
			{ Docked, EggDocked },
			{ Undocked, EggUndocked },
			{ PlayerDocked, EggPlayerDocked },
			{ PlayerUndocked, EggPlayerUndocked },
			{ StationAnnouncements, EggStationAnnouncements },
			{ AnnounceRepairs, EggAnnounceRepairs },
			{ AnnounceBaysFull, EggAnnounceBaysFull },
			{ AnnounceHostiles, EggAnnounceHostiles },
			{ Damaged, EggDamaged },
		};

		/// <summary>The easter eggs that can replace a line from this set, or null.</summary>
		public static string[] GetEggs(string[] lines)
		{
			return Eggs.TryGetValue(lines, out string[] eggs) ? eggs : null;
		}
	}
}
