// The start screen's world: six frames in the dark, a camera that moves, and a
// pointer that lights what it touches. All of the motion lives in world/hangar.
import { useEffect, useRef } from 'react';
import { PREGENS } from '../data/pregens';
import { createHangar, type HangarHandle } from '../world/hangar';
import { specForPregen } from '../three/mechSpec';

interface Props {
  focused: string | null;
  onHover: (id: string | null) => void;
  onPick: (id: string) => void;
}

export default function Hangar({ focused, onHover, onPick }: Props) {
  const canvasRef = useRef<HTMLCanvasElement>(null);
  const handle = useRef<HangarHandle | null>(null);
  const hover = useRef(onHover);
  const pick = useRef(onPick);
  hover.current = onHover;
  pick.current = onPick;

  useEffect(() => {
    const canvas = canvasRef.current;
    if (!canvas) return;
    handle.current = createHangar(canvas, {
      mechs: PREGENS.map((pregen) => ({ id: pregen.id, spec: specForPregen(pregen.id) })),
      onHover: (id) => hover.current(id),
      onPick: (id) => pick.current(id),
    });
    const observer = new ResizeObserver(() => handle.current?.resize());
    observer.observe(canvas);
    return () => {
      observer.disconnect();
      handle.current?.dispose();
      handle.current = null;
    };
  }, []);

  useEffect(() => {
    handle.current?.focus(focused);
  }, [focused]);

  return <canvas ref={canvasRef} className="hangar-canvas" aria-label="Hangar with six Mechs" />;
}
