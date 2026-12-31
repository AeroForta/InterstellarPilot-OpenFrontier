namespace OpenFrontier.IP.Engine
{
	/// <summary>
	/// The lines used by Chatter. Add as many as you like.
	/// In idle lines "question|answer|respectful answer" makes a second pilot of the same faction reply. The third part
	/// is used when the one replying ranks below the one who spoke ({title} and {rank} are the speaker's).
	/// In bump lines {title} is the custom title (Sir or Ma'am if there is none), {pronounce} is always Sir or Ma'am by
	/// gender, and {rank} is the superior's rank name. {pronounce} works in respectful answers too.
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
				"My fault, {pronounce}. Adjusting course.",
				"Didn't see you there, {rank}.",
				"Apologies, {rank}. A little close there.",
				"Whoops. Correcting my trajectory.",
				"Sorry, {title}. Won't happen again."
			}),
            (5, new[] {
				"My apologies, {rank}! It won't happen again.",
				"Deepest apologies, {pronounce}. Backing off.",
				"That one is on me, {rank}. Sorry!",
				"I wasn't watching my approach, {rank}.",
				"Sorry, {title}. I'll give you more room.",
				"That was embarrassing. My apologies."
			}),
            (10, new[] {
				"{rank}! Please forgive me, I'm moving out of your way.",
				"I am so sorry, {pronounce}. I wasn't watching my sensors.",
				"Oh no. {rank}, I can explain.",
				"Please accept my apologies, {rank}.",
				"I swear I had control of the ship, {title}.",
				"That was entirely my fault. Backing away immediately."
			}),
            (25, new[] {
				"I just rammed a {rank}. My career is over.",
				"{pronounce}, please don't put this in my record!",
				"Mortified, {rank}. I'll scrub your hull personally.",
				"I would like to formally apologise before the report is filed.",
				"Please tell me nobody recorded that, {title}.",
				"I promise I am a better pilot than that."
			}),
            (50, new[] {
				"It was an honour to serve, {rank}. Goodbye.",
				"{pronounce}! I will report myself to the brig at once!",
				"Please, {rank}, I have a family and a very small ship.",
				"I accept full responsibility, {title}.",
				"I suppose this is where my career ends.",
				"I hope you know I meant no disrespect, {rank}."
			}),
        };

		public static readonly string[] BumpedCommander =
		{
			"{pronounce}! My sincerest apologies!",
			"I did not just hit the {title}'s ship. Please tell me I didn't.",
			"Forgive me, {title}. Standing by for whatever punishment you see fit.",
			"All my fault, {pronounce}. Are you hurt?",
            "Please tell me your ship is alright, {title}!",
			"That was entirely accidental, I swear!",
			"I sincerely hope the damage wasn't too serious, {pronounce}.",
			"I apologise, {title}. My navigation systems failed me.",
			"I wasn't expecting you to be there, {pronounce}!",
			"That was embarrassing. My apologies, {title}.",
			"I promise I usually fly better than that!",
			"I'll take full responsibility, {pronounce}.",
			"Please don't make me write the incident report.",
			"{title}, are you alright? I didn't mean to hit you!",
			"I should probably have checked my surroundings first.",
			"That was a terrible mistake on my part, {pronounce}.",
			"I'm moving away immediately. Sorry!",
			"I hope nobody saw that. Especially command.",
			"I owe you a new coat of paint, {title}.",
			"I really need to pay more attention to my sensors.",
			"My apologies, {pronounce}. I'll give you plenty of room.",
			"I think I'll just quietly disappear now.",
			"Please accept my apologies. I'll be more careful.",
			"I can explain! Actually, no, I really can't.",
			"That was not my finest moment, {title}.",
			"I'll report the collision myself, {pronounce}.",
			"I hope this doesn't affect my next assignment.",
			"I think we should pretend that never happened.",
			"I'm going to blame the navigation computer. Sorry, {title}.",
			"I assure you, that was not an attempt on your life!",
			"I'll have the repair costs deducted from my pay, {pronounce}.",
			"I wasn't trying to challenge your authority, {title}!",
			"I'll be keeping a very respectful distance from now on.",
			"I think I just ruined everyone's day.",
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
            "Mining operation complete. Returning to station.",

			"We've got a full load. Time to cash in.",
			"That's all I can carry. Heading back.",
			"Cargo capacity reached. Beginning return journey.",
			"No more room for minerals. I'm heading home.",
			"This should fetch a decent price.",
			"Another successful mining run. Returning to base.",
			"I'm carrying enough ore to make this trip worthwhile.",
			"Hold's completely full. Time to unload.",
			"I think we've done enough mining for today.",
			"The cargo bay is packed. Let's call it a day.",
			"I've got everything I came for. Returning now.",
			"Mining complete. Hopefully the market prices are good.",
			"Can't squeeze another piece in here. Heading back.",
			"I've filled every available compartment.",
			"Time to turn these rocks into credits.",
			"I've got a good haul. Let's not lose it on the way back.",
			"The station is going to love this delivery.",
			"I need somewhere to unload all this ore.",
			"Cargo secured. Returning to the nearest station.",
			"That's a productive day. Heading home.",
			"One more trip successfully completed.",
			"I've reached my cargo limit. No point staying here.",
			"Let's get this shipment delivered.",
			"My hold is full and my patience is running low.",
			"I'd rather sell this before somebody else finds the deposit.",
			"All mining equipment secured. Returning to base.",
        };

		public static readonly string[] ScavengingHoldFull =
		{
			"No more room for junk. Heading back.",
			"Good haul. Taking it home.",
			"Hold's full. Somebody start counting the money.",

            "I've collected everything worth taking. Returning.",
			"That's enough scrap for one trip.",
			"Found plenty of useful parts. Time to unload.",
			"Cargo's packed with salvage. Heading to the station.",
			"I've got a full load of questionable merchandise.",
			"Not bad for a day's work. Returning now.",
			"I can't fit another component in here.",
			"This haul should cover the fuel costs.",
			"I've found enough scrap to keep the workshop busy.",
			"Time to find someone willing to buy all this.",
			"The cargo bay is full of treasures. Mostly.",
			"I'm heading back before this pile falls apart.",
			"Found some interesting components today. Can't wait to inspect them.",
			"That's the last of the useful salvage. Heading home.",
			"I think I've earned a decent payday.",
			"Another successful day of picking through other people's problems.",
			"There's no room left. Returning to unload.",
			"I hope the station's scrapyard is accepting deliveries.",
			"I've got enough spare parts to build something interesting.",
			"Cargo full. Let's see what this stuff is worth.",
			"I've collected more than I expected. Time to head back.",
			"I should probably stop collecting things I don't need.",
			"This wreck field was a goldmine. Returning with the haul.",
			"I've found enough parts to keep me busy for weeks.",
			"No more space. Someone needs to buy this stuff.",
			"I think I've salvaged every useful piece around here.",
			"Let's get this haul somewhere safe before it becomes someone else's.",
        };

		public static readonly string[] Anyone =
		{
			"Comms check.|Loud and clear.|Loud and clear, {pronounce}.",
			"Anyone else hear that rattle?|That's your ship. It's always your ship.|Negative, {title}. Want me to take a look?",
			"Long shift today.|They're all long shifts.|Yes, {pronounce}. Holding steady.",
			"Scanners are quiet.|Don't jinx it.|Confirmed, {rank}. Nothing on mine.",
			"I could really use a coffee.",
			"All systems green.",

            "Anyone know what time it is?|Time to stop asking and get back to work.|Your shift ends in an hour, {title}.",
			"I swear this ship makes a new noise every day.",
			"Is it just me, or is space getting quieter?",
			"I miss having a proper atmosphere.",
			"Somebody remind me why we chose this profession.",
			"Nothing quite like a quiet patrol.",
			"I think I left my lunch in the cockpit.",
			"Anybody got a spare diagnostic scanner?",
			"My navigation computer is arguing with me again.",
			"I wonder what's happening back home.",
			"Another day, another flight.",
			"How's everyone holding up?",
			"I just saw something move on the edge of my scanner. Probably nothing.",
			"Does anyone else get nervous when everything is working perfectly?",
			"I'm starting to recognise the stars around here.",
			"Whoever designed this cockpit clearly hated pilots.",
			"I could get used to this sector.",
			"Remember to check your fuel before complaining about the distance.",
			"I haven't had a proper day off in weeks.",
			"At least nobody's shooting at us today.",
            "Did you get any sleep last night?|Define sleep.|I managed a few hours, {pronounce}.",
			"How's your ship holding up?|Better than yours, apparently.|Everything's operational, {rank}.",
			"Ever wonder what's beyond the edge of the chart?|Every now and then.|Quite often, actually, {title}.",
			"What's your favourite station?|The one with the cheapest drinks.|Whichever one has the best docking facilities, {pronounce}.",
			"Do you think we'll ever retire?|Not if we keep spending our pay.|I'd certainly like to, {rank}.",
			"Did you hear about the incident last week?|Which one?|The one involving three ships and a cargo container, {title}.",
			"How long have you been flying?|Long enough to regret it.|Long enough to know what I'm doing, {pronounce}.",
			"What's that smell?|Probably the ventilation system.|I'll have maintenance inspect it, {rank}.",
			"Anyone bringing snacks?|I thought you were.|I brought enough for myself, {title}.",
			"Do you ever get bored out here?|Only when someone starts talking.|Not particularly, {rank}.",
			"Have you ever seen a nebula up close?|No, but I've seen plenty of radiation warnings.|They're quite beautiful from a distance, {pronounce}.",
			"How's the coffee today?|Terrible. Just how I like it.|I haven't had any yet, {title}.",
			"What's the plan after this shift?|Find somewhere to sleep.|Return to duty when required, {pronounce}.",
			"Did you remember to refuel?|...I knew I forgot something.|Fuel reserves are sufficient, {title}.",
			"Are we there yet?|You ask that every five minutes.|Almost, {pronounce}.",
			"What's your biggest fear?|Running out of fuel.|Losing control of my ship, {rank}.",
			"Have you ever crashed a ship?|No comment.|Once. A long time ago, {title}.",
			"Do you believe in luck?|I believe in good maintenance.|Preparation is preferable to luck, {pronounce}.",
			"Why is everyone so quiet today?|Because you're talking enough for everyone.|Just monitoring the channels, {title}.",
			"Anyone got a good story?|Depends how much you're paying.|I have a few, {pronounce}.",
			"How's the weather back home?|Still better than out here.|I haven't checked in a while, {title}.",
			"Do you think we're being watched?|I hope so. Maybe someone will rescue us.|No suspicious contacts detected, {pronounce}.",
            "Nice flying back there.|I know. Try to keep up.|Thank you, {title}.",
			"You're flying a little too close.|Maybe you're flying too slowly.|I'll adjust my distance, {rank}.",
			"That landing was terrible.|You should've seen the last one.|I'll pretend I didn't see it, {pronounce}.",
			"Are you always this grumpy?|Only when I'm awake.|I'll keep that in mind, {title}.",
			"You owe me a drink.|For what?|For putting up with you all day, {pronounce}.",
			"I think your engine is making a strange noise.|That's just the engine.|I'd recommend having it checked, {title}.",
			"You're getting slow.|I'm getting experienced.|Of course, {rank}.",
			"Bet I can reach the station before you.|You're on.|I would advise against racing, {pronounce}.",
			"Your paint job is peeling.|It's called character.|It certainly has plenty of it, {rank}.",
			"Did you change your hairstyle?|No. Why?|It looks different under the cockpit lighting, {title}.",
			"You're unusually quiet today.|I'm enjoying the silence.|A wise decision, {rank}.",
			"How do you always get the best assignments?|I know people.|I'll remember that, {pronounce}.",
			"Your ship looks expensive.|It was. Don't ask.|It certainly looks well maintained, {rank}.",
			"You're late again.|I'm fashionably late.|I'll make a note of it, {title}.",
			"That was a terrible joke.|And yet you laughed.|I was being polite, {rank}.",
			"Do you ever stop talking?|Do you ever stop listening?|Only when necessary, {pronounce}.",
            "Ever been to the outer colonies?|Once. Never again.|I visited a few years ago, {title}.",
			"I used to fly cargo ships.|Really? What happened?|I eventually found something more interesting, {pronounce}.",
			"My first ship was a complete wreck.|Mine wasn't much better.|I remember my first assignment, {title}.",
			"I once got stranded for three days.|What happened?|A navigation failure. Thankfully, I had emergency supplies, {pronounce}.",
			"My family thinks I'm crazy for doing this.|They're probably right.|Mine worries too, {title}.",
			"I haven't visited home in years.|You should make time.|Perhaps after this assignment, {pronounce}.",
			"I met an old friend at the last station.|Still flying?|No, they've settled down, {title}.",
			"I almost became a station mechanic.|What stopped you?|I wanted to see the stars, {pronounce}.",
			"I remember my first combat mission.|I barely remember mine.|Some experiences stay with you, {title}.",
			"My grandfather used to tell me stories about Earth.|Did you ever visit?|Not yet, {pronounce}.",
			"I used to hate flying.|What changed?|I realised I hated being stuck on the ground, {title}.",
			"Ever regret joining the fleet?|Sometimes.|There are days I wonder, {pronounce}.",
			"I've been saving for a new ship.|What model?|Something fast, reliable, and affordable, {title}.",
			"My old squadron had a terrible commander.|Worse than ours?|Let's just say I've seen worse, {pronounce}.",
			"I once spent an entire week on a mining station.|Sounds exciting.|It wasn't, {title}.",
        };

		public static readonly string[] Mercenary =
		{
			"No contract, no heroics.",
			"Guns are warm and the rent is due.",
			"Anyone hiring out here?",
			"What's our rate for this sector?|Not enough.|Standard rate, {pronounce}.",
			"I once took payment in ore. Never again.",
			"Stay sharp. Somebody always pays for trouble.",

            "I don't ask questions. I invoice.",
			"Another day, another questionable employer.",
			"Remember, ammunition isn't free.",
			"I've seen worse odds. Usually right before things went wrong.",
			"Whoever's paying better, I'm listening.",
			"If we survive this, drinks are on the client.",
			"I hope the contract includes hazard pay.",
			"My insurance company hates this job.",
			"I've learned not to trust anyone who says it's an easy assignment.",
			"We're professionals. Expensive professionals.",
			"Keep the engines running. I don't like sitting still.",
			"I didn't sign up to babysit cargo ships.",
			"You can call it reckless. I call it billable.",
			"Another satisfied customer. Probably.",
			"I'm starting to think we're underpaid.",
			"No payment, no protection. Simple as that.",
			"I've got a bad feeling about this contract.",
			"If anyone asks, we were never here.",
            "Cargo's worth protecting.|Depends on the cargo.|The client paid for protection, {title}.",
            "Any trouble on the route?|Nothing we couldn't handle.|Route appears clear, {pronounce}.",
			"How much are they paying us?|Enough to make the trip worthwhile.|The contract terms are satisfactory, {rank}.",
        };

		public static readonly string[] BountyHunter =
		{
			"Checking faces against the board.",
			"That one looks familiar. Never mind.",
			"Any fresh bounties?|Nothing worth the fuel.|Nothing worth your time, {title}.",
            "Another wanted poster. Another ugly face.",
			"I wonder how much they're worth alive.",
			"The board's been quiet lately.",
			"Someone out here owes somebody a lot of money.",
			"I recognise that ship. Can't remember from where.",
			"Always check the reward before pulling the trigger.",
			"Some targets are more trouble than they're worth.",
			"I found a lead. Could be nothing.",
			"Funny how everyone claims they're innocent.",
			"I prefer my targets with a clearly defined location.",
			"The bigger the bounty, the worse the company.",
			"I once chased a target across three systems. Never again.",
			"Keep an eye out for unusual transponder signals.",
			"Someone's been falsifying identification records again.",
			"I wonder who's hunting me.",
			"The best targets are the ones who don't know they're being followed.",
			"Another name crossed off the list.",
			"I should probably update my wanted database.",
            "Have you identified that vessel?|Not yet.|I'll keep tracking it, {rank}.",
            "Another wanted ship in this sector.|Seems like they never run out.|We'll keep looking, {pronounce}.",
        };

		public static readonly string[] Outlaw =
		{
			"Fat haulers out today.|Patience.|Just say when, {title}.",
			"Keep your transponder dark.",
			"Nobody here but honest folk.",
			"Who took my share?|What share?|Not me, {pronounce}. I swear.",

            "Law enforcement's getting nosy around here.",
			"I don't like those patrol ships.",
			"Keep your distance. I don't trust that vessel.",
			"The authorities can keep their rules.",
			"There's always another way around the checkpoints.",
			"I know a guy who can make that cargo disappear.",
			"Never trust a clean transponder.",
			"Someone's been asking questions about us.",
			"If it isn't nailed down, someone will probably steal it.",
			"I didn't see anything. Didn't hear anything either.",
			"The best hiding place is somewhere nobody wants to visit.",
			"That station has too many security cameras.",
			"Keep your weapons close and your intentions unclear.",
			"I've got a contact in this system.",
			"We should move before somebody recognises us.",
			"Funny how the law only works for the rich.",
			"Don't worry. I've escaped worse situations.",
			"I think we've overstayed our welcome.",
			"No witnesses, no paperwork.",
        };

		public static readonly string[] Miner =
		{
			"This rock is stubborn.",
			"Good vein over here.|Save some for me.|Nice find, {title}.",
			"Mining laser's running hot again.",
			"Ore prices had better hold.",

            "Another shift underground. Wonderful.",
			"I can practically smell the credits.",
			"This asteroid's got more surprises than expected.",
			"Watch your distance. Loose fragments everywhere.",
			"I swear these deposits keep getting smaller.",
			"Found something interesting. Might be valuable.",
			"Mining is easy. It's getting the ore home that's difficult.",
			"I could use a stronger drill.",
			"Someone's been mining this sector before us.",
			"Don't waste fuel chasing a poor deposit.",
			"Another rock, another paycheck.",
			"The scanner says there's something deeper inside.",
			"Careful with that laser. I like my ship intact.",
			"I wonder what this mineral is actually used for.",
			"If the prices drop again, I'm changing professions.",
			"There's nothing quite like a fresh mineral deposit.",
			"Keep the cargo secured. I don't want to lose another load.",
        };

		public static readonly string[] Scavenger =
		{
			"One pilot's wreck is my payday.",
			"Picking up something on the scope. Probably scrap.",
			"Found a boot. Just the one.",

            "I wonder what happened to this ship.",
			"Everything has value to someone.",
			"Another wreck. Another mystery.",
			"I found a working component! Mostly working.",
			"Someone left a perfectly good engine here.",
			"You'd be surprised what people abandon.",
			"I hope nobody minds if I take this.",
			"This wreck is older than my grandfather.",
			"I found something that might still be operational.",
			"Careful. That debris field looks unstable.",
			"I don't think the previous owner needs this anymore.",
			"There's always something worth salvaging.",
			"I wonder if the black box survived.",
			"This is either valuable scrap or a very expensive mistake.",
			"I've seen cleaner ship interiors in a scrapyard.",
			"Whoever built this ship had questionable engineering skills.",
			"Don't touch that. I have no idea what it does.",
			"Found another container. Let's see what's inside.",
            "Found anything valuable?|A few interesting minerals.|Keep looking. There's always something hidden, {pronounce}.",
			"That wreck looks ancient.|Older than most stations around here.|I'd like to examine it, {title}.",
			"How much is this scrap worth?|Depends who's buying.|I'll find someone willing to pay, {rank}.",
        };

		public static readonly string[] Trader =
		{
			"Prices were better last week.",
			"Running on schedule, for once.",
			"Buy low, sell high, don't get shot.",
			"Heard anything about the next station?|Only the docking fees.|Only the docking fees, {pronounce}.",

            "Market's looking unpredictable today.",
			"I hope the customs officers are in a good mood.",
			"Every jump costs money. Every delay costs more.",
			"Someone's buying everything in this sector.",
			"I should've sold that cargo yesterday.",
			"The supply chain is a mess again.",
			"Another delivery, another signature.",
			"I wonder what the market's like on the other side of the system.",
			"Cargo insurance is becoming ridiculous.",
			"There's money to be made if you know where to look.",
			"I don't mind competition. I mind pirates.",
			"My customers are getting impatient.",
			"A good deal is worth travelling for.",
			"I heard there's a shortage at the neighbouring station.",
			"Never underestimate the value of a reliable transport route.",
			"I'm starting to think I should've invested in mining instead.",
			"The station's asking for more supplies again.",
			"I hope this cargo is worth the trouble.",
			"Nothing beats a profitable delivery.",
        };

		public static readonly string[] Patrol =
		{
			"Patrol route clear.|Copy that.|Copy that, {rank}.",
			"Holding formation.",
			"Radio check.|Five by five.|Reading you clearly, {title}.",
			"Keeping an eye on things.",

            "Sector appears stable.",
			"Maintain visual contact with the formation.",
			"No unusual activity detected.",
			"Keep your distance from civilian traffic.",
			"Running routine identification checks.",
			"All patrol units, maintain your assigned routes.",
			"I'm seeing some strange readings out there.",
			"Nothing to report at the moment.",
			"Remember to keep your weapons secured near civilian stations.",
			"We've got a long patrol ahead of us.",
			"Stay alert. Quiet sectors can be deceptive.",
			"I have a contact on the edge of sensor range.",
			"Formation looks good from here.",
			"We've got permission to proceed.",
			"Keep your communications channel open.",
			"I don't like how quiet this sector is.",
			"Another routine patrol. Hopefully it stays routine.",
			"Let's make sure everyone gets home safely.",
			"Command hasn't reported any changes to our assignment.",
            "Any suspicious activity reported?|A few unusual signals.|I'll forward the details to command, {pronounce}.",
        };

		/// <summary>"ship's call|station's answer". {ship} and {station} are their names.</summary>
		/// <summary>
		/// "hail|answer" between two factions that are not at war. {rank}, {pronounce}, {title} and {faction}
		/// describe whoever is being spoken to.
		/// </summary>
		public static readonly string[] Strangers =
		{
			"{faction} vessel, this is a friendly hail. Safe flying.|Likewise. Safe flying, {pronounce}.",
			"Good day, {rank}. Just passing through.|Understood. Mind the traffic, {rank}.",
			"{faction} pilot, any trouble on your route?|All quiet so far. Appreciate you asking, {pronounce}.",
			"Hailing the {faction} ship. Holding my course, no need to worry.|Copy that. No trouble from our side.",
			"{rank}, how are things with the {faction} crews these days?|Busy as ever. You know how it is.",
			"{faction} vessel, you are a little close.|Adjusting now. No offence intended, {pronounce}.",
			"Heard any news from around here, {rank}?|Nothing I'm allowed to share with another outfit.",
			"Nice ship, {pronounce}.|Thank you. She's not for sale.",
		};

		/// <summary>"taunt|comeback" between enemies. Placeholders describe the enemy being spoken to.</summary>
		public static readonly string[] Taunts =
		{
			"{faction} scum! You picked the wrong sector.|Big words. Let's see your aim.",
			"Run while you still can, {faction} dog!|I don't run from the likes of you.",
			"Is that the best a {faction} {rank} can do?|I'm only warming up.",
			"I've seen cargo pods fly better than you.|Then this cargo pod is about to ruin your day.",
			"Cut your engines and I might let you live.|Go to hell.",
			"Your hull is going to make fine scrap.|Come and collect it, if you can.",
			"Nice flying, {rank}. Did they train you at all?|Shut your mouth and fight.",
			"Say goodbye to your ship, {pronounce}.|You first, you miserable wretch.",
		};

		public static readonly string[] OutlawTaunts =
		{
			"Drop your cargo and nobody gets hurt. Much.|Come and take it, you filthy pirate.",
			"Well, look what drifted into my hunting ground.|You'll regret hunting me, scum.",
			"That's a lovely ship. It'll be mine shortly.|Over my dead body.",
			"Start praying, {faction} lapdog!|Save your prayers for yourself.",
			"Hand it over, {rank}, or I take it in pieces.|You couldn't take a nap, you thug.",
		};

		public static readonly string[] StationCalls =
		{
			"{station} control, this is {ship}. Requesting traffic advisory.|{ship}, {station} control. Lanes are clear, proceed at will.",
			"{station}, {ship} passing through your space.|Copy, {ship}. Maintain safe distance from the docking arms.",
			"{station} control, {ship}. Radio check.|{ship}, reading you loud and clear.",
			"{station}, {ship}. Any hazards to report?|Negative, {ship}. Just the usual traffic.",
			"{station} control, {ship} in your approach zone.|{ship}, we have you on scope. Watch your speed.",

            "{station} control, requesting docking clearance.|{ship}, docking bay assignments are being processed. Stand by.",
			"{station}, {ship}. Requesting permission to depart.|Departure clearance granted, {ship}. Safe travels.",
			"{station} control, we're running low on fuel. Requesting priority docking.|Understood, {ship}. Proceed to the nearest available refuelling bay.",
			"{station}, this is {ship}. We're experiencing navigation difficulties.|Copy, {ship}. Sending updated navigation coordinates.",
			"{station} control, requesting permission to enter the restricted zone.|Negative, {ship}. That area is currently under maintenance.",
			"{station}, {ship}. We're approaching from the eastern approach vector.|Acknowledged, {ship}. Keep your current heading.",
			"{station} control, is there a queue for docking?|Affirmative, {ship}. Expect a short delay.",
			"{station}, {ship}. We've got an unidentified contact following us.|Maintain your distance and report any suspicious behaviour.",
			"{station} control, requesting local market information.|Stand by, {ship}. Transmitting the latest available trade bulletin.",
			"{station}, {ship}. Any repair facilities available?|Affirmative. Several repair bays are currently operational.",
			"{station} control, our cargo manifest is ready for inspection.|Acknowledged, {ship}. A customs officer will contact you shortly.",
			"{station}, {ship}. We're carrying fragile cargo. Requesting a smooth docking approach.|Understood. We'll assign you a suitable docking bay.",
			"{station} control, we're having trouble with our engines.|Copy, {ship}. Emergency repair services are available. Do you require assistance?",
			"{station}, {ship}. Requesting permission to launch.|Clearance granted. Keep your departure vector clear.",
			"{station} control, is the refuelling station operational?|Affirmative, {ship}. Refuelling services are available.",
			"{station}, {ship}. We've arrived ahead of schedule.|Well done, {ship}. Your docking bay is ready.",
			"{station} control, we've lost our navigation beacon.|Copy that. Transmitting the station's approach beacon now.",
			"{station}, {ship}. Is there anything interesting happening around here?|Nothing unusual, {ship}. It's been a quiet shift.",
			"{station} control, requesting a temporary holding position.|Proceed to holding point three and await further instructions.",
			"{station}, {ship}. We're carrying passengers. Requesting priority docking.|Understood, {ship}. We'll try to accommodate your request.",
			"{station} control, our docking computer isn't responding.|Switch to manual approach and follow the guidance beacon.",
			"{station}, {ship}. We're departing for another system.|Acknowledged. Have a safe journey, {ship}.",
			"{station} control, requesting permission to idle near the station.|Permission granted. Keep clear of incoming traffic.",
			"{station}, {ship}. We've detected unusual activity nearby.|Thank you for the report. We'll investigate.",
			"{station} control, how busy are your docking facilities?|We're operating near capacity, {ship}. Expect some delays.",
			"{station}, {ship}. Just checking in. Everything looks good on our end.|Glad to hear it, {ship}. Safe flying.",
			"{station} control, we've got a minor hull breach. Requesting emergency docking.|Emergency clearance granted. Proceed directly to repair bay two.",
			"{station}, {ship}. Are there any outstanding navigation warnings?|None reported at this time. You're clear to proceed.",
			"{station} control, we're ready to undock.|Copy, {ship}. Undocking clearance granted.",
			"{station}, {ship}. We seem to have misplaced our docking assignment.|Checking the records now. Please stand by.",
			"{station} control, do you have any spare docking space?|We'll see what we can arrange. Stand by.",
			"{station}, {ship}. Thanks for the assistance.|You're welcome, {ship}. Always happy to help.",
        };

		public static readonly string[] StationAnnouncements =
		{
			"All traffic, this is {station} control. Keep the docking lanes clear.",
			"{station} control to all ships, reduce speed on approach.",
			"This is {station}. Docking services are open.",
			"{station} control, monitoring all channels.",

            "Attention all incoming vessels. Please prepare your docking credentials.",
			"All departing ships are reminded to verify their navigation coordinates.",
			"Refuelling services are now available at the designated docking bays.",
			"Attention pilots. Maintenance crews are currently working on several docking arms.",
			"All civilian traffic is requested to maintain a safe distance from military vessels.",
			"Welcome to {station}. We hope you enjoy your stay.",
			"Reminder to all pilots: unsecured cargo may be subject to inspection.",
			"The station market is currently open. Visit the commercial district for today's offers.",
			"All ships are reminded that unauthorised weapons discharge is strictly prohibited.",
			"Docking bay assignments have been updated. Please check your navigation terminals.",
			"Attention all personnel. A scheduled maintenance cycle will begin shortly.",
			"All visitors are requested to follow station security procedures.",
			"Emergency services are available around the clock. Contact station control if assistance is required.",
			"Attention traders. Updated commodity prices are now available at the market terminal.",
			"All ships entering the station perimeter must identify themselves.",
			"The station's repair facilities are currently accepting new requests.",
			"Please keep all access corridors clear for station maintenance personnel.",
			"Attention pilots. Unidentified vessels have been reported in the surrounding sector.",
			"All civilian vessels are advised to avoid the northern approach corridor.",
			"Station security reminds everyone to report suspicious activity.",
			"Passengers are reminded to collect their belongings before disembarking.",
			"A transport shuttle will be departing shortly from the passenger terminal.",
			"All incoming traffic, please follow the illuminated docking guidance markers.",
			"The station cafeteria is now open. Today's special is available while supplies last.",
			"Attention all pilots. Navigation beacon maintenance is complete.",
			"All visitors are welcome to use the station's public facilities.",
			"Please remain patient while customs inspections are being conducted.",
			"A friendly reminder that docking fees must be settled before departure.",
			"Station administration wishes all travellers a pleasant journey.",
			"Attention all vessels. Traffic congestion has been reported near the primary docking ring.",
			"The station's communication network will undergo routine maintenance shortly.",
			"All personnel are reminded to observe the station's safety regulations.",
			"Attention pilots. Weather and environmental reports are available at the navigation terminal.",
			"Welcome back, travellers. Station services are operating normally.",
			"All ships, please maintain your assigned approach vectors.",
			"The station is currently operating under normal conditions.",
			"Attention all traffic. An incoming medical transport has been granted priority clearance.",
			"Station control wishes everyone a safe and productive day.",
        };

		public static readonly string[] Damaged =
		{
			"Hull's in bad shape. I need a repair dock.",
			"Something's leaking and I hope it isn't air.",
			"Still flying. Barely.",

            "I'm picking up structural damage. This isn't good.",
			"My hull integrity is dropping. I need repairs.",
			"Something's rattling inside the engine compartment.",
			"I'm losing power. Systems are struggling to keep up.",
			"That hit was harder than I expected.",
			"My shields are gone. I'm feeling rather exposed.",
			"I'm getting warnings all over the console.",
			"I think something important just broke.",
			"The engine is overheating. I need to slow down.",
			"My navigation system is malfunctioning.",
			"I've got damage to the starboard side.",
			"I'm going to need a mechanic after this.",
			"This ship wasn't built for this kind of punishment.",
			"I'm losing control of the stabilisers.",
			"My cockpit is full of warning lights.",
			"I can hear something moving around in the hull.",
			"I've got a serious problem with my power distribution.",
			"That wasn't supposed to happen.",
			"I'm trying to keep everything together here.",
			"My sensors are going crazy. Something's definitely wrong.",
			"I'm losing engine efficiency.",
			"I need to get this ship somewhere safe.",
			"I'm going to have a very unpleasant conversation with maintenance.",
			"I hope the repair bill isn't too expensive.",
			"My ship is making a noise that ships shouldn't make.",
			"I've got a damaged stabiliser. Flying's becoming difficult.",
			"I'm getting a pressure warning. This is not a drill.",
			"I think I just lost another system.",
			"My engines are barely responding.",
			"I'm going to need some serious repairs after this.",
			"Whoever designed this ship owes me an explanation.",
			"I'm not sure how much longer I can keep this up.",
			"I've seen better days. So has my ship.",
			"I'm starting to regret this assignment.",
			"Everything hurts. Including the ship.",
			"I could really use a repair crew right now.",
			"I'm still operational. Don't ask how.",
			"If anyone needs me, I'll be at the nearest repair dock.",
        };
	}
}
