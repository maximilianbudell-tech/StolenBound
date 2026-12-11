// Spelet kommer heta StolenBound och vara inspirerat av Stolen Realm 1 och 2.

// Spelet kommer vara ett turn based RPG där man kan ha upp till 6 karaktärer.
// Kommer vara en campaign där man utvecklar sina karaktärer, får bättre equipment och låser upp nya världar.

// Start menyn kommer ha Start och Exit.
// När man startar spelet kommer man till character creation där man får välja namn, starting class, skills och fördela sina stats.

// Karaktärerna kommer inte vara låsta till sina classes utan kan ta skills från andra skill trees och skapa sina egna builds.
// Kommer börja med 4 skill trees, Warrior, Ranger, Fire och Light. Kan lägga till fler senare som t.ex. Shadow eller Nature.

// Stats kommer fungera ungefär som i Stolen Realm 1.
// Might, Vitality, Dexterity, Reflex och Intelligence.
// Kommer även finnas andra stats som health, mana, action points, armor, physical damage, magic damage, critical chance, critical damage, dodge, resistance och annat.
// Equipment, attributes och skills kommer kunna ändra dessa stats.

// Efter man har skapat sin karaktär kommer man till startbyn.
// Där kommer det finnas olika shops och en portal som man kan använda för att starta adventures.

// Shops i startbyn:
// Blacksmith som köper och säljer weapons och armor, kan också uppgradera och enchanta equipment.
// Alchemist som säljer och skapar potions.
// Jeweler som köper och säljer rings och amulets.
// Material Merchant som köper och säljer ingredients och andra resources.
// Kommer även finnas en plats där man kan skapa eller rekrytera fler karaktärer.

// Shops kan använda lists eller arrays för vilka items som finns till salu.

// När man går in i portalen kommer man få flera olika adventures att välja mellan.
// Varje adventure kommer visa level, difficulty och hur mycket XP och gold man får.
// XP och gold kommer vara random och gränsen för hur mycket man kan få ökar med typ 50 eller 100 per level.
// Det kommer även finnas en chans att ett adventure bara ger gold eller bara XP.
// Kan göra en metod som genererar adventures och deras rewards.

// När man har valt ett adventure kommer man få olika encounters att välja mellan.
// Kan vara normal battles, hard battles, rest, treasure, events och boss battles.
// Hard battles kommer ge bättre loot och kan även ha speciella events som händer under striden.
// Events kan ge positiva eller negativa effects, items, gold eller andra rewards.
// Rest kommer kunna återställa health och mana.

// Striderna kommer vara turn based där spelaren kontrollerar sina karaktärer.
// Varje karaktär kommer ha action points och mana som används för olika attacks och skills.
// Vissa skills kostar både action points och mana, vissa kostar bara en av dem och vissa kostar inget.
// Action points återställs när karaktären får sin nästa turn.
// Så länge man har tillräckligt med action points och mana kan man fortsätta använda sina skills.
// Om man inte har tillräckligt så blir de attacks och skills gråa och går inte att använda.
// Skills kan även ha cooldowns.
// Man kommer kunna välja vilken enemy eller teammate man vill använda sin skill på.
// Kommer också kunna använda potions och avsluta sin turn.
// Kommer inte ha någon vanlig block action.

// Fienderna kommer ha egna stats, attacks och skills.
// Kommer finnas normal enemies, elite enemies, rare enemies och bosses.
// Fienderna kan även ha olika modifiers som gör dem starkare eller ger dem speciella effects.

// Börjar med enkla strider utan movement och försöker senare lägga till ett grid system med movement, attack range och area of effect.

// När man besegrar fiender får man XP, gold och loot.
// När en karaktär går upp i level får den 5 attribute points och 1 skill point.
// Skill points används för att låsa upp skills från olika skill trees.
// Kommer finnas både active och passive skills.

// Varje karaktär kommer ha 6 equipment slots:
// Weapon, Helmet, Chestplate, Boots, Ring och Amulet.

// Equipment kommer ha olika rarity:
// Common, Uncommon, Rare, Epic, Legendary och kanske Mythical.

// Equipment kommer också kunna ha random prefixes och suffixes som ger olika stats och effects.
// Till exempel Fiery Sword of Strength som ger fire damage och extra Might.
// Bättre rarity kan ha fler eller bättre modifiers.
// Kommer kanske finnas unique items med speciella effects.
// Man kommer själv kunna lägga till prefixes och suffixes på sin equipment med material man får vid varje adventure.

// Alla karaktärer kommer ha egna stats, skills, levels och equipment men delar på gold och inventory.

// Kommer ha olika status effects som Burning, Poison, Frozen, Stunned, Regeneration och andra effects.
// Vissa skills kommer kunna ge buffs till teammates eller debuffs till enemies.

// Kommer finnas flera olika världar som har olika enemies, bosses, equipment och resources.
// Nya världar kommer låsas upp när man kommer längre i spelet.

// Borde också ha en main quest line som man följer för att låsa upp nya världar och komma vidare i spelets story.
// Kan även lägga till side quests senare.
// Har inte bestämt vad storyn ska handla om än.

// Vill göra så att konsolen ser snyggare ut genom att använda färger, ikoner, ASCII art och placera text på olika delar av konsolen.
// Vill ha health bars, mana bars och action points som visas under strider.
// Olika färger beroende på rarity, stats och skills.
// Skills som inte går att använda kommer vara gråa.
// Kommer kanske försöka göra fullscreen och menyer som man navigerar med piltangenter.



using System.Runtime.CompilerServices;

bool GameIsRunning = true;




while (GameIsRunning)
{
    Console.WriteLine("StolenBound");



    Console.WriteLine ("[1] Start");

    Console.WriteLine("[2] Exit");

    Console.WriteLine("Tryck på 1 eller 2");

    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

    if (keyInfo.KeyChar == '1')
    {
        Console.WriteLine("Start");
        
    }
    else if (keyInfo.KeyChar == '2')
    {
        Console.Clear();
        Console.WriteLine("Avslutar...");
        Thread.Sleep(1000);
        Console.Clear();
        Console.WriteLine("3");
        Thread.Sleep(1000);
        Console.Clear();
        Console.WriteLine("2");
        Thread.Sleep(1000);
        Console.Clear();
        Console.WriteLine("1");
        Thread.Sleep(1000);
        Console.Clear();
        Console.WriteLine("Hejdå!");
        Thread.Sleep(1000);
        Environment.Exit(0);
    }
    else
    {
        Console.Clear();
        Console.WriteLine("Du tröck på fel key");
        Console.Clear();
    }
}

