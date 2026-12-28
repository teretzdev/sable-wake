// A live world in a canvas. One component hosts every scene — the battlefield,
// the Mech Bay, the title crossing — and keeps the game loop out of React.
import { useEffect, useRef } from 'react';
import { createBattlefield, type BattleUnitView } from '../world/battle';
import { createBay } from '../world/bay';
import { createCrawlerRun, type CrawlerMech, type CrawlerView, type RoomState } from '../world/crawler';
import { createTitle } from '../world/title';
import type { WalkerVariant } from '../three/walkerModel';
import type { MechSpec } from '../three/mechSpec';
import type { Conditions } from '../world/conditions';
import type { Field } from '../engine/terrain';
import { DEFAULT_QUALITY, type Quality } from '../world/quality';

export type WorldMode = 'battle' | 'bay' | 'title' | 'crawler';

interface Props {
  mode: WorldMode;
  className?: string;
  /** Battle only. */
  units?: BattleUnitView[];
  playerId?: string;
  target?: string | null;
  onPick?: (id: string | null) => void;
  shot?: { n: number; from: string; to: string } | null;
  /** Battle only: a hit worth a camera move and slow motion. */
  beat?: { n: number; id: string; kind: 'critical' | 'finish'; holdMs: number } | null;
  /** Crawler only: how much of the walking town to build. */
  quality?: Quality;
  /** Crawler only: outside the hull, or standing in a room. */
  view?: CrawlerView;
  /** Crawler only: what the run puts in the rooms. */
  roomState?: RoomState;
  /** Battle and crawler: the light and the weather of the week. */
  conditions?: Conditions;
  /** Battle only: the frame's Floodlights are on. */
  lit?: boolean;
  /** Battle only: the cover and bad ground the rules know about. */
  field?: Field;
  /** Crawler only: a hatch was clicked, or the frame in the bay. */
  onDoor?: (to: CrawlerView) => void;
  onMech?: () => void;
  /** Crawler only: the first frames ran slow. */
  onSlow?: (fps: number) => void;
  /** Bay and crawler: the frame's body, its damage, and its mounted gear. */
  spec?: MechSpec;
  variant?: WalkerVariant;
  damaged?: boolean;
  gear?: string[];
}

export function World({
  mode,
  className = '',
  units,
  playerId,
  target,
  onPick,
  shot,
  beat,
  quality = DEFAULT_QUALITY,
  view = 'exterior',
  roomState,
  conditions,
  lit = false,
  field,
  onDoor,
  onMech,
  onSlow,
  spec,
  variant,
  damaged,
  gear,
}: Props) {
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const api = useRef<{
    sync?: (u: BattleUnitView[]) => void;
    setTarget?: (id: string | null) => void;
    fire?: (a: string, b: string) => void;
    beat?: (id: string, kind: 'critical' | 'finish', holdMs: number) => void;
    setView?: (v: CrawlerView) => void;
    setMech?: (m: CrawlerMech) => void;
    setRoomState?: (s: RoomState) => void;
    resize?: () => void;
    dispose?: () => void;
  } | null>(null);
  const pickRef = useRef(onPick);
  pickRef.current = onPick;
  // The scene is built once per screen. A view picked before the build (or
  // kept across a quality change) is pushed in when the handle is ready.
  const viewRef = useRef(view);
  viewRef.current = view;
  // Likewise the fit: what the run carries now, not what it carried at build.
  const fitRef = useRef<CrawlerMech>({ spec, variant, damaged, gear });
  fitRef.current = { spec, variant, damaged, gear };
  const gearKey = (gear ?? []).join('|');
  // The room dress and the click handlers change between renders; keep the
  // newest ones in refs so the scene is built once.
  const doorRef = useRef(onDoor);
  doorRef.current = onDoor;
  const mechRef = useRef(onMech);
  mechRef.current = onMech;
  const slowRef = useRef(onSlow);
  slowRef.current = onSlow;
  // The field is fixed for the scene, so it only has to be right at build time.
  const fieldRef = useRef(field);
  fieldRef.current = field;

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;

    let handle: typeof api.current = null;
    try {
      if (mode === 'battle') {
        handle = createBattlefield(
          canvas,
          units ?? [],
          playerId ?? '',
          (id) => pickRef.current?.(id),
          conditions,
          lit,
          fieldRef.current,
        );
      } else if (mode === 'bay') {
        handle = createBay(canvas, fitRef.current);
      } else if (mode === 'crawler') {
        handle = createCrawlerRun(
          canvas,
          quality,
          fitRef.current,
          {
            onDoor: (to) => doorRef.current?.(to),
            onMech: () => mechRef.current?.(),
            onSlow: (fps) => slowRef.current?.(fps),
          },
          conditions,
        );
      } else {
        handle = createTitle(canvas);
      }
    } catch {
      // no WebGL: the HUD still carries the whole fight
      return;
    }
    api.current = handle;
    if (handle?.setView) handle.setView(viewRef.current);

    const ro = new ResizeObserver(() => handle?.resize?.());
    ro.observe(canvas);
    return () => {
      ro.disconnect();
      handle?.dispose?.();
      api.current = null;
    };
    // the scene is built once per screen; state is pushed in below
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [mode, quality]);

  useEffect(() => {
    api.current?.setView?.(view);
  }, [view]);

  useEffect(() => {
    api.current?.setMech?.({ variant, damaged, gear });
    // one push per change, not per render
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [gearKey, variant, damaged]);

  const roomsKey = roomState ? `${roomState.scrap}|${roomState.fed ? 1 : 0}|${roomState.pins}` : '';

  useEffect(() => {
    if (roomState) api.current?.setRoomState?.(roomState);
    // one push per change, not per render
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [roomsKey]);

  useEffect(() => {
    api.current?.sync?.(units ?? []);
  }, [units]);

  useEffect(() => {
    api.current?.setTarget?.(target ?? null);
  }, [target]);

  useEffect(() => {
    if (shot) api.current?.fire?.(shot.from, shot.to);
  }, [shot]);

  useEffect(() => {
    if (beat) api.current?.beat?.(beat.id, beat.kind, beat.holdMs);
  }, [beat]);

  return <canvas ref={canvasRef} className={`world ${className}`.trim()} aria-hidden="true" />;
}
