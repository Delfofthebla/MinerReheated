# Miner Reheated

A Risk of Rain Returns flavored rework of [MinerUnearthed](https://thunderstore.io/c/riskofrain2/p/EnforcerGang/MinerUnearthed/)'s Miner.

This has been a bit of a labor of ~~hate~~ love of mine for the past few months now. I've given up and rewritten half of this damn thing probably a dozen times. I wasn't sure if I'd ever even release it or not.

I wanted to attempt to do a "faithful" adaptation of the RoRR miner into RoR2. If the devs _actually_ ported him, what would that look like? What would change compared to RoRR's or Gnome's versions? I started making some slight reworks here and there, and before I knew it, here I was. I made this mod for myself more than anything else. I still don't know if I'm happy with everything, but I think I've at least got it to a point that it could probably be worth releasing to others.

So yeah. Merry Christmas or whatever.

---

**Note:** This doesn't replace Gnome's Miner, however. Instead I am using [Survariants](https://thunderstore.io/package/pseudopulse/Survariants/) to have the rework appear as a variant that you pick when selecting Miner. The Reheated variant shares the Miner's skins and unlocks, but is technically a different survivor so your stats/achievements will remain separate between the two. Yes, I know that is kind of a pain in the ass if you've already unlocked all of the skins in the base mod, but you'll live.

None of the base mod's assets are included here so this approach felt like the most 'ethical' way to do a substantial rework without stepping on any toes... If I _am_ stepping on any though, feel free to yell at me in the discord.

## Regarding Bugs & Feedback

If something breaks while playing Reheated, post it on [my GitHub](https://github.com/Delfofthebla/MinerReheated/issues) or toss me a question in the mod discord. I'm open to suggestions for small tweaks on stuff too, but don't get your hopes up that I'll be receptive to everything. (pls don't spam @ me)

## The Rework

![SkillsOverview1](https://raw.githubusercontent.com/Delfofthebla/MinerReheated/master/media/screenshots/skills-overview-1.png)

![SkillsOverview2](https://raw.githubusercontent.com/Delfofthebla/MinerReheated/master/media/screenshots/skills-overview-2.png)

You can mostly forget how he plays in the base mod. Gold Rush is gone, there's no more armor shredding or stretch armstronging on the primaries, and every skill has been more or less rebuilt from the ground up. Reworked hitboxes, tweaked proc coefficients, reworked skill mechanics, and of course...HEAT.

## Heat

Excavate (primary) hits and the Burnout skill can build Heat. At full Heat, you become **Scorching**. While Scorching:
- Heat burns away over 15 seconds, extended by your heat generation skills.
- Drill Charge and To the Stars don't go on cooldown, but gain upfront heat costs to use.
- Drill Charge and To the Stars can be held down to extend/recast at the cost of more heat.
- Excavate, Backblast and To the Stars get stronger (details below).

## Abilities

### Excavate

![ExcavateShowcase](https://raw.githubusercontent.com/Delfofthebla/MinerReheated/master/media/clips/excavate-showcase.webp)

It borrows the base mod's Gouge animations for the default attack, and then Crush's animations while Scorching. That's where the similarities end, however. The hitboxes were reworked to fit each swing more naturally and to put them closer in line with vanilla's other melee survivors. I've also tweaked the base attack time quite a bit for both.

Just like in RoRR, there is a secondary smaller hit that occurs while Scorching, complete with its own (very low) proc coefficient.

In the vein of the other melee survivor ports in the base game, I've also added an extra defensive component to your primary hits. They now have a chance to **Stagger** enemies, interrupting them. Stagger is a stun that can apply to all enemies, even those that are normally immune to them. An enemy can only be staggered once every 4 seconds.

### Drill Charge

![DrillChargeShowcase](https://raw.githubusercontent.com/Delfofthebla/MinerReheated/master/media/clips/drill-charge-showcase.webp)

Completely reworked to be a bit of a hybrid between RoRR's Drill Charge & Drill Dash abilities. It gathers enemies up and shoves them along with your charge (similar to Enforcer's Shield Charge). You'll find it a bit more reliable at carrying certain enemy types though, as I use a slightly different formula for the weighting on the push. Drill into something too big or heavy to push and you'll grind in place instead. Hold it down (in or out of Scorching) to keep drilling, burning Heat as you go.

I've tried to keep its scaling similar to base game survivors, so the hits scale with attack speed like Mercenary or Drifter. (if the devs knew how to spend 5 seconds to fix the bug...)

Expect _much_ tighter aiming angles compared to the base mod though. No more drilling straight to the stars. That's your special's job. You can aim slightly upwards or downwards, but this is now mostly a _horizontal_ movement ability. 

### Backblast

I rather like the base mod's interpretation of Backblast, and so rather than just making this a sort of "inverse drill charge" like it is in RoRR, I've _mostly_ left it alone from a design standpoint. However, it has been rewritten from the ground up to fit more in line with base game survivor mechanics/numbers.

It blasts you slower, does less damage in a smaller area, and has gained RoRR's endlag. Yes, I basically just made it worse across the board. You're still invincible throughout the whole thing, and Drill Charge or To the Stars can cut the endlag short just like in RoRR.

However it now also condenses and pushes any enemies hit in the blast, which serves to pile them up a bit more nicely for a Drill Charge followup, or a cheeky cliff toss, so it's not _all_ bad.

### Burnout

![BurnoutShowcase](https://raw.githubusercontent.com/Delfofthebla/MinerReheated/master/media/clips/burnout-showcase.webp)

The RoRR skill makes its return, complete with some fancy new (read: bad) animations and a sprinkling of flavor. Trade a chunk of your health for a big explosion that pulls nearby enemies in and gives you Heat. I recommend adding an item mod or two that scales off of self damage to make itemization with it a bit more interesting, but it can still be pretty strong and fun on its own.

### To the Stars

![ToTheStarsShowcase](https://raw.githubusercontent.com/Delfofthebla/MinerReheated/master/media/clips/to-the-stars-showcase.webp)

Completely reworked. Jump into the air and rain a ring of shots down that erupt into columns of fire. There's a lot of nuance to this one that I don't want to ramble about, but you'll lean on it for verticality early on, and for boss damage during Scorching all game long.

With [Standalone Ancient Scepter](https://thunderstore.io/c/riskofrain2/p/amogus_lovers/StandaloneAncientScepter/) installed, the Scepter turns it into **Starbound**, now a straight upgrade in the vein of RoRR: a couple of extra shots, a stun, and less Heat per cast while Scorching.

### Where's Axe Toss, you son of a bitch?

I tried man, I really did. It just felt like crap. You can't bring it into 3D without completely reworking it: either I lost the long range precision aiming that jumping gave it in RoRR, or it turned into a boring hitscan-esque ability. I even tried building a stupid pickaxe boomerang. Every iteration ended up feeling like crap for one reason or another. I'm just not the man for this one, at least not right now. If the devs ever port this guy for real, I'd love to see what they come up with, but who knows if that'll ever happen. If you think you've got what it takes, feel free to try.

## Multiplayer

The host's settings apply to everyone in the lobby (except screen shake, which is yours), and your tooltips update to match. Every player needs the same version of this mod.

## Translations

All of the skill text lives in `MinerReheated.language`, which should be pretty easy to translate. I have no plans to add any myself, but if you translate it by hand and send it my way, I'll put it in. (Don't send me any MTL or AI translations, for the love of god.)

## Credits

- Gnome's [MinerUnearthed](https://thunderstore.io/c/riskofrain2/p/EnforcerGang/MinerUnearthed/), for the Miner himself: his model, animations, sounds and effects. I can't 3D model/texture at all so without the base mod I wouldn't have even _attempted_ this rework.
- GreatestFrog for the Burnout/Heat Buff Icons.
- [Kenney](https://kenney.nl), for the flame texture behind the Scorching effects (CC0).
