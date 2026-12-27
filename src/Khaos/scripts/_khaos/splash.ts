/** The squares of Kosmos float over the page, and go home while the game downloads. */
export interface Splash {
  setProgress(progress: number): void;

  /** Waits until Kosmos is whole. A click or a key skips it. */
  finish(): Promise<void>;
}

interface Square {
  readonly x: number;
  readonly y: number;
  readonly fromX: number;
  readonly fromY: number;
  readonly turn: number;
  readonly color: string;

  /** How much of the game must be there before it leaves. */
  readonly share: number;
  left?: number;
}

// The mark on its own grid: b body, w wing, e eye, r beak.
const kosmos = [
  '.....bbbb...',
  '....bbbbeb..',
  '....bbbbbbrr',
  '....bbbbbbrr',
  '.....bbbb...',
  'b...bbbbbb..',
  'bbbbbbbbbbb.',
  'bbbwwwwbbbb.',
  '.bbbwwwwbbb.',
  '..bbbbbbbb..',
];

const ink = '#0b2321';
const paper = '#e6f4f1';
const body = '#2cc1af';
const beak = '#e8314f';
const colors: Record<string, string> = { b: body, w: '#188c7e', e: ink, r: beak };

// Three squares never go home. They float beside the name, the chaos that is left.
const free = [
  { x: 0.55, y: -0.75, size: 0.62, color: body },
  { x: 1.35, y: 0.15, size: 0.46, color: body },
  { x: 1.45, y: -1.35, size: 0.48, color: beak },
] as const;

const chaos = 0.15;
const fastest = 0.35;
const flight = 0.5;
const jumps = 0.44;

export function startSplash(screen: HTMLElement): Splash {
  const canvas = document.createElement('canvas');
  const context = canvas.getContext('2d');

  if (!context) {
    return { setProgress() { }, finish: () => Promise.resolve() };
  }

  const name = new Image();
  name.src = new URL('./khaos-name.svg', import.meta.url).href;

  canvas.dataset.khaos = 'splash';
  screen.append(canvas);

  const still = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  const squares = createSquares();

  let finished = (): void => { };
  const done = new Promise<void>((resolve) => { finished = resolve; });

  let progress = 0;
  let time = 0;
  let last: number | undefined;
  let landed: number | undefined;

  const draw = (now: number): void => {
    time += Math.min((now - (last ?? now)) / 1000, 0.05);
    last = now;

    const shown = Math.min(progress, (time - chaos) / fastest);
    const { size, x, y, width } = resize(canvas, context);
    const since = landed === undefined ? 0 : time - landed;
    const jump = still || since > jumps ? 0 : -0.45 * size * Math.abs(Math.sin((since * Math.PI) / 0.22)) * Math.exp(-since * 6);

    for (const square of squares) {
      if (shown >= square.share) {
        square.left ??= time;
      }

      drawSquare(context, square, time, size, x, y + Math.round(jump), still);
    }

    if (landed === undefined && squares.every((square) => square.left !== undefined && time - square.left >= flight)) {
      landed = time;
    }

    if (landed !== undefined) {
      drawName(context, name, time, since, size, width / 2, y + 10 * size, still);

      if (since > jumps + 0.1) {
        finished();
      }
    }

    if (screen.checkVisibility()) {
      requestAnimationFrame(draw);
    }
  };

  requestAnimationFrame(draw);

  return {
    setProgress(next) {
      progress = next;
    },

    async finish() {
      const listening = new AbortController();
      const { signal } = listening;

      window.addEventListener('pointerdown', () => finished(), { signal });
      window.addEventListener('keydown', () => finished(), { signal });

      // A hidden tab draws nothing, and the splash would never end.
      document.addEventListener('visibilitychange', () => finished(), { signal });

      if (!document.hidden) {
        await done;
      }

      listening.abort();
    },
  };
}

function createSquares(): Square[] {
  let seed = 12;

  const random = (): number => {
    seed = (seed * 16807) % 2147483647;
    return seed / 2147483647;
  };

  return kosmos.flatMap((row, y) => [...row].flatMap((part, x) => {
    if (part === '.') {
      return [];
    }

    const angle = random() * Math.PI * 2;
    const far = 7 + (15 * random());

    return {
      x: x + 0.5,
      y: y + 0.5,
      fromX: Math.cos(angle) * far * 1.5,
      fromY: Math.sin(angle) * far,
      turn: (random() - 0.5) * 9,
      color: colors[part] ?? body,
      share: part === 'r' ? 1 : random() * 0.92,
    };
  }));
}

/** Clears the canvas at the size of its screen. A square is a whole number of units, so Kosmos stays sharp. */
function resize(canvas: HTMLCanvasElement, context: CanvasRenderingContext2D) {
  const { clientWidth: width, clientHeight: height } = canvas;
  const scale = window.devicePixelRatio;

  canvas.width = Math.round(width * scale);
  canvas.height = Math.round(height * scale);

  context.scale(scale, scale);
  context.fillStyle = ink;
  context.fillRect(0, 0, width, height);

  const size = Math.max(1, Math.floor(Math.min((width * 0.42) / 12, (height * 0.36) / 10)));

  return { size, width, x: Math.round((width - (12 * size)) / 2), y: Math.round((height * 0.42) - (5.8 * size)) };
}

function drawSquare(context: CanvasRenderingContext2D, square: Square, time: number, size: number, x: number, y: number, still: boolean): void {
  const gone = square.left === undefined ? 0 : Math.min((time - square.left) / flight, 1);

  if (still && gone === 0) {
    return;
  }

  // They turn around the duck while they wait, and come in on a spiral.
  const away = still ? 0 : 1 - back(gone);
  const angle = -0.5 * time;
  const left = ((square.fromX * Math.cos(angle)) - (square.fromY * Math.sin(angle))) * away;
  const top = ((square.fromX * Math.sin(angle)) + (square.fromY * Math.cos(angle))) * away;

  fill(context, x + ((square.x + left) * size), y + ((square.y + top) * size), size, gone === 1 ? 0 : square.turn * away * (1 + (0.15 * time)), square.color, time / 0.2);
}

function drawName(context: CanvasRenderingContext2D, name: HTMLImageElement, time: number, since: number, size: number, center: number, y: number, still: boolean): void {
  const shown = Math.min(since / 0.25, 1);
  const tall = 2.7 * size;
  const wide = name.complete && name.naturalHeight > 0 ? (name.naturalWidth * tall) / name.naturalHeight : 0;
  const left = center - ((wide + (1.2 * size)) / 2);
  const top = y + ((1 - shown) * size * 0.6);

  context.globalAlpha = shown;
  context.fillStyle = paper;
  context.font = `${1.15 * size}px system-ui, sans-serif`;
  context.textAlign = 'center';
  context.fillText('Made with', center, top + (2.5 * size));

  if (wide === 0) {
    return;
  }

  context.drawImage(name, left, top + (3.4 * size), wide, tall);

  free.forEach((square, i) => {
    const drift = still ? 0 : time;
    const x = square.x + (0.12 * Math.sin((drift * 3.1) + (i * 2)));
    const above = square.y + (0.14 * Math.sin((drift * 2.3) + (i * 1.3)));

    fill(context, left + wide + (x * size), top + ((4.7 + above) * size), square.size * size, (0.5 * i) + 0.35 + (0.5 * drift), square.color, shown);
  });
}

function fill(context: CanvasRenderingContext2D, x: number, y: number, size: number, angle: number, color: string, alpha: number): void {
  context.save();
  context.globalAlpha = Math.min(alpha, 1);
  context.fillStyle = color;
  context.translate(x, y);
  context.rotate(angle);
  context.fillRect(-size / 2, -size / 2, size, size);
  context.restore();
}

/** Goes a little past its end, and comes back. */
function back(part: number): number {
  const left = part - 1;
  return 1 + (2.2 * left ** 3) + (1.2 * left ** 2);
}
