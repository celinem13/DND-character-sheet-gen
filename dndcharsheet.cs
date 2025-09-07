using System;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Collections.Generic;

// --- helpers ---
int StableHashToInt(string s)
{
    using var md5 = MD5.Create();
    var bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(s ?? ""));
    return BitConverter.ToInt32(bytes, 0);
}
Random MakeRng(string seedName) => new Random(StableHashToInt(seedName));

int RollStat(Random rng)
{
    int[] rolls = new int[4];
    for (int i = 0; i < 4; i++) rolls[i] = rng.Next(1, 7);
    return rolls.OrderBy(x => x).Skip(1).Sum();
}
int Mod(int score) => (int)Math.Floor((score - 10) / 2.0);
void Put(string k, object v) => CPH.SetArgument(k, v?.ToString() ?? "");

// --- inputs (robust across triggers) ---
string GetArg(params string[] keys)
{
    foreach (var k in keys)
        if (CPH.TryGetArg(k, out string v) && !string.IsNullOrWhiteSpace(v))
            return v.Trim();
    return "";
}
// Twitch chat command usually gives one of these:
string chatter = GetArg("user", "userName", "displayName", "sourceUser");
string rawInput = GetArg("rawInput", "input", "commandArgs"); // e.g. text after !char

string seedName = string.IsNullOrWhiteSpace(rawInput)
    ? (string.IsNullOrWhiteSpace(chatter) ? "Adventurer" : chatter)
    : rawInput;

// --- tables ---
string[] classes = { "Barbarian","Bard","Cleric","Druid","Fighter","Monk","Paladin","Ranger","Rogue","Sorcerer","Warlock","Wizard" };
string[] races = { "Human","Elf","Dwarf","Halfling","Gnome","Half-Orc","Half-Elf","Tiefling","Dragonborn" };
string[] backgrounds = { "Acolyte","Charlatan","Criminal","Entertainer","Folk Hero","Guild Artisan","Hermit","Noble","Outlander","Sage","Sailor","Soldier","Urchin" };
string[] alignments = { "Lawful Good","Neutral Good","Chaotic Good","Lawful Neutral","True Neutral","Chaotic Neutral","Lawful Evil","Neutral Evil","Chaotic Evil" };
var hitDie = new Dictionary<string,int> {
    ["Barbarian"]=12, ["Fighter"]=10, ["Paladin"]=10, ["Ranger"]=10,
    ["Bard"]=8, ["Cleric"]=8, ["Druid"]=8, ["Monk"]=8, ["Rogue"]=8, ["Warlock"]=8,
    ["Sorcerer"]=6, ["Wizard"]=6
};

// --- rng & picks ---
var rng = MakeRng(seedName);
string pick(string[] arr) => arr[rng.Next(arr.Length)];
string theRace = pick(races);
string theClass = pick(classes);
string theBg = pick(backgrounds);
string theAlign = pick(alignments);

// --- stats ---
int STR = RollStat(rng), DEX = RollStat(rng), CON = RollStat(rng),
    INTL = RollStat(rng), WIS = RollStat(rng), CHA = RollStat(rng);

int conMod = Mod(CON);
int HP = Math.Max(1, hitDie[theClass] + conMod);
int AC = 10 + Mod(DEX);
int prof = 2;

string[] hooks = {
    "seeks a lost relic tied to their lineage.",
    "owes a debt to a shadowy patron.",
    "is haunted by dreams of a ruined city.",
    "carries a map missing its final piece.",
    "won their first duel with sheer luck.",
    "hears whispers when moonlight hits steel.",
    "keeps a diary written in cipher.",
    "made a vow they cannot break.",
    "wears a charm that’s warm to the touch."
};
string hook = hooks[rng.Next(hooks.Length)];

// --- export args for later steps ---
Put("charName", seedName);
Put("charRace", theRace);
Put("charClass", theClass);
Put("charBackground", theBg);
Put("charAlignment", theAlign);

Put("charSTR", STR);
Put("charDEX", DEX);
Put("charCON", CON);
Put("charINT", INTL);
Put("charWIS", WIS);
Put("charCHA", CHA);

Put("charHP", HP);
Put("charAC", AC);
Put("charProf", prof);
Put("charHook", hook);

Put("charSheet", sheet);


string sheet =
$@"{seedName} — {theRace} {theClass} ({theAlign})
Background: {theBg}
HP {HP}  AC {AC}  Proficiency +{prof}
STR {STR}  DEX {DEX}  CON {CON}  INT {INTL}  WIS {WIS}  CHA {CHA}
Hook: {seedName} {hook}";
Put("char.sheet", sheet);

return true;
