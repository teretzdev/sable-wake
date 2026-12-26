# Generator copy — The Tilted Teacup Exchange (shop)

- **Part id:** `teacup-shop`
- **Kind:** shop
- **Status:** draft-unapproved
- **WorldSmith generator:** `https://www.worldsmith.io/generator/content/shop`
- **Settings:** model smart (balanced where offered), "Use inspiration" / custom note on, no campaign files needed. Paste the baseline template into the custom note when the generator allows a long note; otherwise paste the prompt and attach one baseline still as a campaign file.
- **Anchor on the pad (m):** x -42, z 43
- **Size:** 30 ft (9.1 m) cracked porcelain teacup on its side on a chipped saucer, 12 ft (3.66 m) counter, chain-ladder, 4 ft teaspoon door bar
- **Strange scale:** A 30-foot teacup shop west of the keep, with a counter taller than a house door, a teaspoon for a door bar and tiny wind-up klown heads in the aisles.

## Baseline template (start every generation from this)

- **Theme:** A crushed-car salvage yard turned neon blacklight carnival: Mad Max scrap, Insane Clown Posse paint, no copied film art.
- **Look, day:** grit and rust under a low sun; baled cars, timber hoardings, striped canvas
- **Look, dusk:** deep violet night, blacklight lamps, unlit UV paint and neon
- **Palette:** #ff2fb4 #2ee6ff #a6ff3d #9b5bff #ffb066 #50463a
- **Scale rule:** Weird on purpose: things are too big, too small or in the wrong place. A 40 m tent over a 12.8 m pit; a 12 m klown head over a 4 m gate.
- **Graphics baseline:** files/riverwatch-junkyard-3d.webp, files/riverwatch-dusk-3d.webp, files/riverwatch-dusk-spook.webp, files/riverwatch-junkyard-plan.webp
- **Model baseline:** files/riverwatch-junkyard.glb (one 24 s loop, meshopt + webp)
- **Numbers:** The plan in src/plan.js is the single source of truth for every position and size.
- **Safety rule:** Draft parts never move or replace a part that is already built until the user approves them.

## Prompt

THE TILTED TEACUP EXCHANGE: an oversized salvage shop built inside a 30-foot cracked porcelain teacup that leans on its side in a walled junkyard carnival. It sells bottled blacklight paint, scrap-key blanks, klown masks, canned heat and pit spikes. Sizes are strange and wrong on purpose: cups the size of bathtubs, teaspoons used as door bars, a counter 12 feet high. Tone: Mad Max neon blacklight carnival, darkly funny.

## Output from WorldSmith

_Generated in worldsmith.io — Shop Generator (smart model), account JASONJAMES. Saved to My Creations in the site._

### THE TILTED TEACUP EXCHANGE
*Salvage, sabotage, and tea-party necessities beneath the blacklight*

**Description.** THE TILTED TEACUP EXCHANGE occupies a cracked, thirty-foot porcelain teacup lying on its side in the middle of a walled junkyard carnival. Its gilt-rimmed mouth forms the front entrance; customers climb a chain-ladder over a chipped saucer to enter. Inside, gravity feels more like a preference than a law: shelves are bolted at implausible angles, bathtubs pass for drinking cups, teaspoons serve as door bars, and the cash counter is twelve feet high, requiring a dangling bucket-and-pulley for payment. Neon fungus and violet lanterns make every smear of fluorescent paint blaze like a fresh crime scene. Outside, rusted ride-cars, busted mannequins, and carnival signs form narrow aisles patrolled by wind-up clown heads that laugh only when nobody is looking.

**Owner.** Mags "Teeth" Volgrin

**Standard Items**

| Item | Price | Detail |
| --- | --- | --- |
| Bottled Blacklight Paint | 8 gp | One bottle covers a 5-foot square or ten Tiny objects. Nearly invisible in ordinary light, glows bright violet under ultraviolet light or a blacklight lantern. Waterproof once dry, lasts 30 days unless scrubbed with an action and solvent. |
| Blacklight Lantern | 25 gp | A hooded lantern that burns oil as normal but sheds dim ultraviolet light in a 20-foot radius. Ultraviolet-reactive marks are visible in this light. Does not negate invisibility or reveal ordinary hidden creatures. |
| Scrap-Key Blank | 2 gp | A rough brass-and-steel key blank. With thieves' tools or smith's tools, 1 hour and a DC 15 Dexterity check shape it for a nonmagical lock; on a failure by 5 or more the blank breaks. A locksmith can shape it for 8 gp. |
| Klown Mask | 6 gp | A garish papier-mâché carnival mask with cracked paint and an exaggerated grin. Advantage on Intimidation against creatures that can see it; disadvantage on Persuasion against creatures that find clowns unsettling. |
| Canned Heat | 4 gp | A palm-sized tin of thick burning gel. Ignite as an action and place or throw up to 20 feet. Burns 10 minutes, bright light 10-foot radius and dim light 10 more feet; 1 fire damage to creatures entering or starting there. Not an explosive. |
| Pit Spikes, Salvager's Set | 5 gp | Ten broad iron spikes, a mallet, and 50 feet of tarred cord. Secure a door, brace a ladder or help a climbing line. Braced door: DC 15 Strength to force; removing takes an action. Weighs 8 pounds. |
| Teaspoon Door Bar | 12 gp | An enormous reinforced teaspoon, 4 feet long, used as a removable door bar. Bracing a standard door takes an action and raises the force DC by 5 (maximum 25). Weighs 15 pounds; not a weapon. |
| Carnival Salvage Bundle | 15 gp | A 20-pound assortment of wire, springs, sign letters, bolts and odd sheet metal. Counts as 5 gp of raw materials for repairs or crafting. |

**Services**

| Service | Price | Detail |
| --- | --- | --- |
| Salvage Appraisal | 5 gp per item | Mags "Teeth" Volgrin identifies the likely mundane function, origin and resale value of a nonmagical object, and obvious signs that an item is trapped or counterfeit. Not a substitute for the identify spell. |
| Key Cutting and Lock Fitting | 10 gp plus materials | Mags shapes a Scrap-Key Blank into a key for a nonmagical lock if she can study the lock for 10 minutes. Complex locks may cost a 15 gp deposit and a day of work. |
| Junkyard Extraction Crew | 30 gp per hour, minimum 2 hours | Two masked haulers, a squeaking winch-cart and basic rigging retrieve an object from the walled junkyard. Price doubles for active hazards, hostile scavengers, or anything "probably haunted". |
| Mask Repainting | 3 gp | Mags repaints a Klown Mask with a chosen motif. For 10 gp she adds ultraviolet-reactive details visible under a Blacklight Lantern. |

**Lore.** Once called the Grand Duchess Tea Experience, the tilted porcelain cup was the centerpiece of a pre-collapse carnival whose guests drank from bathtub-sized crockery while costumed servers recited etiquette rules through megaphones. After the midway became a scrap-choked ruin, Mags "Teeth" Volgrin installed shelves, blacklights, and a twelve-foot counter so that every transaction would feel appropriately inconvenient. THE TILTED TEACUP EXCHANGE now serves scavengers, saboteurs, stage magicians, and adventurers who need practical supplies with a little more menace than the average general store.
