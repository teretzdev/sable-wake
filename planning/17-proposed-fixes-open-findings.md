# 17 — Proposed fixes for open findings in 16 section 7

Status: **partially applied**. Items 4, 7, 8, 14b, 15, and 16 were approved and applied on Dec 20. Items 9 and 14a remain as documented design intent. Numbers refer to rows in `16` section 7.

## Item 4 — Caper 1 fail-forward retry

- **Problem:** the retry at "next B01 window" lands at 48:00, inside the Modern storm (46:00–52:00). The clear-night story breaks.
- **Proposal:** retry at the next clear B01 window on Day 2, **36:00** (dusk, Modern sky clear until 46:00). This keeps the public story. If the player prefers speed, allow a storm retry at 48:00 with the same +1 Suspicion (Modern) and Applause +1 already granted; the rumour becomes "storm saint" instead of "clear night."
- **Doc edits:** `14-capers.md` Caper 1 "Fail forward" line; `15` Caper 1 notes; `16` row 4.
- **Risk:** waiting a full day is punishing. The storm variant keeps momentum. Recommend: default to Day 2 36:00, offer 48:00 as a player choice.

## Item 7 — Caper 2 pacing (long and idle)

- **Problem:** the job window runs 13:00–26:00 (13 minutes). The child cue is at 20:00, 7 minutes in. Capers 1 and 3 are 7:25 and 6:41.
- **Proposal:** cut the job window to **13:00–18:00** (5 minutes). Move the child cue to **15:00** and the garden speech to **17:00**. Pour the Night Jar at **18:00** (dark 18:00–20:00). Crews home at **23:00**. Caper 2 becomes about 15:00 (10:00 if prep is done earlier). Add one mid-window beat (the town watch asks for a blessing at ~16:00) so the player has a choice each minute.
- **Doc edits:** `14-capers.md` Caper 2 echo/gate beat; `15` Caper 2 timeline; `16` row 7 and the Caper 2 table.
- **Risk:** the 2-minute dark window now ends at 20:00, before the old 30:00. The escape still works through the Bazaar. Check the Sci-fi bio-core crank timing (needs 2 people) still fits in 5 minutes. Recommend: test the 5-minute window once before committing.

## Item 8 — Stage Freeze does not solve the child

- **Problem:** 1 Applause buys 5 seconds of staring. The child still saw and spoke. `15` treats Stage Freeze as the fix.
- **Proposal:** remove Stage Freeze from the child beat. Handle the child two ways:
  - Answer sweetly (0 Applause): the crowd reads the remark as a joke. No Suspicion. No Applause gain.
  - Ignore or fail to answer: +1 Suspicion in Modern.
  Stage Freeze stays as a generic 5-second distraction for other beats (the substation worker, the forge master). It does not erase a witness.
- **Doc edits:** `14-capers.md` Caper 2 Modern job; `13` Stage Freeze wording (already says "does not erase"); `16` row 8.
- **Risk:** low. This only clarifies an existing line.

## Item 9 — Applause cap waste

- **Problem:** if Caper 2 skips Stage Freeze, it ends at 5 and the Caper 3 plan gain is lost. The player spends 1 just to avoid waste.
- **Proposal:** keep the cap at **5** and accept the nudge. Document clearly that gains at the cap are lost, and that the intended play is to spend before a gain. Do not raise the cap. Optionally add a safety valve: one **banked Applause** (max 1) that a gain at cap can become, spendable later. Recommend: keep cap 5 with no bank first; add the bank only if playtests show the nudge feels forced.
- **Doc edits:** `13` Applause section; `16` row 9.
- **Risk:** the nudge pushes players toward Stage Freeze or Curtain Call. That is the intended tension.

## Item 14a — Clean Suspicion is inert

- **Problem:** a clean run stays 0 / 0 / 0 through Caper 3. A new player never sees Whispers, Watched, or Warrant talk before Caper 4.
- **Proposal:** keep the clean run at 0. The inert meter is a reward for good play, not a bug. The first three capers teach the cover. Add one guaranteed early beat so the meter is not invisible: in Caper 2, if the child's remark is not sweetly answered, +1 Suspicion in Modern (see Item 8). In Caper 3, if the truth twist is not turned into a toast, +1 Suspicion in the slowest layer (already in `14`).
- **Doc edits:** none beyond Item 8. `16` row 14 (already marked resolved/kept).
- **Risk:** none. No rule change.

## Item 14b — The `15` sloppy row undercounts

- **Problem:** `15` section 6 says "Whispers in Sci-fi, Watched in Modern." `16` shows Sci-fi reaches 5 by Caper 3 under the written triggers.
- **Proposal:** correct the `15` row to match `16`: end state Sci-fi **5**, Modern 1, Fantasy 1 after Caper 3. Add the note that the loud-caper check does not add in Sci-fi, because the monster bow is in Modern. If the table reads the echo as making the whole caper loud in all layers, Sci-fi goes to 6 and a raid starts at the end of Caper 3.
- **Doc edits:** `15` section 6 Suspicion row and note.
- **Risk:** none. This is a factual correction.

## Item 15 — Hum layer and timing

- **Problem:** the 10th bottle hums; Vex hears it "in Sci-fi first," but bottles can be sold in any layer. With Caper 2 at 33:00, tonic sales move after Caper 3.
- **Proposal:** the hum is tied to the 10th bottle sold or given in **any** layer. Auditor Vex hears it through her Kestrel monitoring contract, which covers all three layers. No Sci-fi-only sale is needed. The twist line becomes: "the 10th bottle sold or given (any layer) hums; Auditor Vex hears it through her Kestrel monitoring contract."
- **Doc edits:** `14-capers.md` Caper 2 twist; `15` Caper 2 note 4; `13` (if the hum rule is restated there).
- **Risk:** low. This keeps Caper 4's trigger reachable after Caper 3.

## Item 16 — Start wait and Wait button

- **Problem:** Day 1 starts at 00:00; the first plan is 32:30. The Wait button skips to 36:00 and misses the 34:00 Fantasy window.
- **Proposal:** start Day 1 at **30:00** instead of 00:00. Keep the storm windows and gates unchanged. Also change the Wait button to offer two shortcuts: "next storm window" (34:00) and "next dusk" (36:00). The player can still wait manually.
- **Doc edits:** `13` starting state; `15` Day 1 start; `16` row 16.
- **Risk:** low. Shifts only the start; all absolute times stay the same.

## Summary of recommended order

1. Apply the factual correction (Item 14b) now; it changes no rule.
2. Apply Item 8 and Item 15; they clarify existing lines.
3. Decide on Item 4, Item 7, and Item 16 with the table (they change pacing and retry timing).
4. Keep Item 9 and Item 14a as documented design intent unless playtests disagree.
