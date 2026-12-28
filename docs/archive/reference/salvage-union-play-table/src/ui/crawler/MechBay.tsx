// The Mech itself: structure, pilot state, mounted racks and the parts shelf.
import {
  canPay,
  chassisRepairCost,
  freeSlots,
  mountItem,
  repairChassis,
  restoreStructure,
  scrapItem,
  scrapValueOf,
  slotsUsed,
  structureCost,
  unmountItem,
  type Campaign,
} from '../../engine/campaign';
import { GEAR } from '../../data/catalogue';
import type { Pregen } from '../../data/pregens';
import { CostTag, Gauge, SlotBay, costLabel, type BayItem } from '../Instruments';
import { GearIcon, gearIcon } from '../Glyphs';

interface Props {
  campaign: Campaign;
  pregen: Pregen;
  onChange: (c: Campaign) => void;
}

const bayItems = (names: string[]): BayItem[] =>
  names.map((name) => ({
    name,
    tech: GEAR[name]?.tech ?? 1,
    slots: GEAR[name]?.slots ?? 1,
  }));

export default function MechBay({ campaign, pregen, onChange }: Props) {
  const mech = pregen.mech;
  const free = freeSlots(campaign, pregen);
  const mounted = [...campaign.systems, ...campaign.modules];
  // The bay is where a damaged frame is fixed, so the price stands at the top.
  const missing = Math.max(0, mech.maxSp - campaign.sp);
  const chassis = chassisRepairCost(pregen);
  const fullRestore = structureCost(pregen, missing);

  return (
    <div className="dialog-stack">
      {/* The frame itself is the room behind this sheet; here is what it says. */}
      <div className="bay-readout">
        <div className="gauges">
          <Gauge label="Structure" value={campaign.sp} max={mech.maxSp} tone="sp" />
          <Gauge label="Pilot HP" value={campaign.pilotHp} max={pregen.pilot.hp} tone="hp" />
          <Gauge label="Stress" value={campaign.pilotStress} max={pregen.pilot.stress} tone="stress" />
        </div>
        {missing > 0 && (
          <div className="bay-repair">
            <span className="brief-kicker">Repair &middot; {missing} SP down</span>
            <div className="jobs">
              {campaign.chassisDamaged ? (
                <button
                  className="job hot"
                  disabled={!canPay(campaign.scrap, chassis)}
                  onClick={() => onChange(repairChassis(campaign, pregen))}
                >
                  <CostTag cost={chassis} />
                  <span className="job-name">Repair chassis</span>
                  <span className="job-note">back to 1 SP</span>
                </button>
              ) : (
                <>
                  <button
                    className="job"
                    disabled={!canPay(campaign.scrap, structureCost(pregen, 2))}
                    onClick={() => onChange(restoreStructure(campaign, pregen, 2))}
                  >
                    <CostTag cost={structureCost(pregen, 2)} />
                    <span className="job-name">Weld 2 SP</span>
                    <span className="job-note">bench patch</span>
                  </button>
                  <button
                    className="job hot"
                    disabled={!canPay(campaign.scrap, fullRestore)}
                    onClick={() => onChange(restoreStructure(campaign, pregen, missing))}
                  >
                    <CostTag cost={fullRestore} />
                    <span className="job-name">{`Restore all ${missing} SP`}</span>
                    <span className="job-note">2 SP per scrap</span>
                  </button>
                </>
              )}
            </div>
            <p className="hint">Needs Tech {mech.tech} scrap or better.</p>
          </div>
        )}
        <div className="hardpoints">
          {mounted.length === 0 && <span className="muted small">Bare chassis</span>}
          {mounted.map((name) => (
            <span key={name} className="hp" title={name}>
              <GearIcon name={gearIcon(name)} size={16} />
            </span>
          ))}
        </div>
      </div>

      <h4 className="section-title">
        Systems <span className="count">{slotsUsed(campaign.systems)}/{mech.sysSlots}</span>
      </h4>
      <SlotBay
        items={bayItems(campaign.systems)}
        free={free.systems}
        onPull={(name) => onChange(unmountItem(campaign, name))}
        onScrap={(name) => onChange(scrapItem(campaign, name))}
      />

      <h4 className="section-title">
        Modules <span className="count">{slotsUsed(campaign.modules)}/{mech.modSlots}</span>
      </h4>
      <SlotBay
        items={bayItems(campaign.modules)}
        free={free.modules}
        onPull={(name) => onChange(unmountItem(campaign, name))}
        onScrap={(name) => onChange(scrapItem(campaign, name))}
      />

      <h4 className="section-title">
        Parts shelf <span className="count">{campaign.stores.length}</span>
      </h4>
      {campaign.stores.length === 0 ? (
        <p className="muted small">Racked spares land here. Craft parts in the workshop.</p>
      ) : (
        <ul className="shelf">
          {campaign.stores.map((name) => {
            const item = GEAR[name];
            const room = item ? (item.kind === 'system' ? free.systems : free.modules) >= item.slots : false;
            return (
              <li key={name}>
                <span className="shelf-id">
                  <b>
                    <GearIcon name={gearIcon(name)} size={14} /> {name}
                  </b>
                  <i className="muted">T{item?.tech ?? 1}</i>
                </span>
                <span className="shelf-acts">
                  <button
                    className="iconbtn"
                    disabled={!room}
                    title={room ? 'Bolt it on' : 'No free Slots'}
                    onClick={() => onChange(mountItem(campaign, pregen, name))}
                  >
                    mount
                  </button>
                  <button
                    className="iconbtn danger"
                    title={`Break down for ${costLabel(scrapValueOf(name))} scrap`}
                    onClick={() => onChange(scrapItem(campaign, name))}
                  >
                    scrap
                  </button>
                </span>
              </li>
            );
          })}
        </ul>
      )}
    </div>
  );
}
