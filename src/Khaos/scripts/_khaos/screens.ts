import { startSplash } from './splash.js';
import type { Splash } from './splash.js';

/** The value of data-khaos-state on the game. khaos.css shows the screen of the same name. */
type State = 'loading' | 'ready' | 'playing' | 'ended' | 'failed';

/** The canvas of the game and the screens over it. */
export interface Screens {
  readonly canvas: HTMLCanvasElement;

  setTitle(title: string): void;

  /** How much of the game is there, from 0 to 1. */
  setProgress(progress: number): void;

  /** Waits for the end of the splash. A click or a key skips it. */
  finishLoading(): Promise<void>;

  /** Shows the ready screen until the player presses Play, Enter or Space. */
  waitForPlay(): Promise<void>;

  showPlaying(): void;

  showEnded(): void;

  /** The failed screen stays: the first error is the most specific one. */
  showFailed(message: string, details?: string): void;
}

const embedded = window.self !== window.top;

export function connectScreens(target?: string | HTMLCanvasElement): Screens {
  const found = findCanvas(target);
  const game = findGame(found);

  const canvas = found ?? createCanvas(game);

  canvas.id ||= document.getElementById('canvas') ? 'khaos-canvas' : 'canvas';
  canvas.tabIndex = -1;
  canvas.addEventListener('contextmenu', (e) => e.preventDefault());

  new ResizeObserver(() => window.dispatchEvent(new Event('resize'))).observe(canvas);

  connectFullscreen(game, canvas);

  for (const button of findAll(game, 'play-again')) {
    button.addEventListener('click', () => window.location.reload());
  }

  const loading = find(game, 'loading');
  const splash: Splash | undefined = loading?.childElementCount === 0 ? startSplash(loading) : undefined;

  let progress = 0;
  let state: State;

  const show = (next: State): void => {
    state = next;
    game.dataset.khaosState = next;
  };

  show('loading');

  return {
    canvas,

    setTitle(title) {
      document.title = title;
      canvas.ariaLabel = title;

      for (const element of findAll(game, 'title')) {
        element.textContent ||= title;
      }
    },

    setProgress(next) {
      progress = Math.max(progress, next);

      game.style.setProperty('--khaos-progress', `${progress}`);

      if (loading?.role === 'progressbar') {
        loading.ariaValueNow = `${Math.round(progress * 100)}`;
      }

      splash?.setProgress(progress);
    },

    async finishLoading() {
      this.setProgress(1);
      await splash?.finish();
    },

    async waitForPlay() {
      if (state !== 'failed') {
        show('ready');
        await waitForPlay(game);
      }
    },

    showPlaying() {
      if (state !== 'failed') {
        show('playing');
      }

      takeFocus(canvas);
    },

    showEnded() {
      if (state === 'failed') {
        return;
      }

      leaveFullscreen();
      show('ended');
      takeFocus(find(game, 'ended')?.querySelector<HTMLElement>('[data-khaos="play-again"]') ?? null);
    },

    showFailed(message, details = '') {
      if (state === 'failed') {
        return;
      }

      leaveFullscreen();
      setText(game, 'error', message);
      setText(game, 'error-details', details);
      show('failed');
      takeFocus(find(game, 'failed')?.querySelector<HTMLElement>('[data-khaos="play-again"]') ?? null);
    },
  };
}

function find(game: HTMLElement, name: string): HTMLElement | null {
  return game.querySelector<HTMLElement>(`[data-khaos="${name}"]`);
}

function findAll(game: HTMLElement, name: string): NodeListOf<HTMLElement> {
  return game.querySelectorAll<HTMLElement>(`[data-khaos="${name}"]`);
}

function findCanvas(target?: string | HTMLCanvasElement): HTMLCanvasElement | null {
  if (target instanceof HTMLCanvasElement) {
    return target;
  }

  const selector = target ?? '#canvas';
  const found = document.querySelector(selector);

  if (found && !(found instanceof HTMLCanvasElement)) {
    throw new Error(`Khaos: '${selector}' is a <${found.localName}>, not a <canvas>.`);
  }

  if (!found && target !== undefined) {
    throw new Error(`Khaos: no element matches '${selector}' (StartOptions.canvas).`);
  }

  return found;
}

function findGame(canvas: HTMLCanvasElement | null): HTMLElement {
  return document.querySelector<HTMLElement>('[data-khaos="game"]') ?? canvas?.parentElement ?? createGame();
}

function createGame(): HTMLElement {
  const game = document.createElement('main');
  game.dataset.khaos = 'game';

  document.body.append(game);
  return game;
}

function createCanvas(game: HTMLElement): HTMLCanvasElement {
  const canvas = document.createElement('canvas');
  canvas.id = 'canvas';

  game.prepend(canvas);
  return canvas;
}

function connectFullscreen(game: HTMLElement, canvas: HTMLCanvasElement): void {
  const button = find(game, 'fullscreen');

  if (!button) {
    return;
  }

  button.hidden = !document.fullscreenEnabled;

  button.addEventListener('click', () => {
    if (document.fullscreenElement) {
      leaveFullscreen();
    } else {
      void game.requestFullscreen();
    }

    takeFocus(canvas);
  });

  document.addEventListener('fullscreenchange', () => {
    button.ariaPressed = `${document.fullscreenElement !== null}`;
  });
}

function leaveFullscreen(): void {
  if (document.fullscreenElement) {
    document.exitFullscreen().catch(() => { });
  }
}

function waitForPlay(game: HTMLElement): Promise<void> {
  const play = find(game, 'play');
  takeFocus(play);

  return new Promise((resolve) => {
    const listening = new AbortController();
    const { signal } = listening;

    const go = (): void => {
      listening.abort();
      resolve();
    };

    if (play) {
      play.addEventListener('click', go, { signal });
    } else {
      game.addEventListener('pointerdown', go, { signal });
    }

    window.addEventListener('keydown', (e) => {
      if (e.key !== 'Enter' && e.key !== ' ') {
        return;
      }

      e.preventDefault();

      if (!e.repeat) {
        go();
      }
    }, { signal });
  });
}

/** In an iframe, the game waits for a click, so it never takes the keyboard from a player who types on the page. */
function takeFocus(element: HTMLElement | null): void {
  if (!embedded || document.hasFocus()) {
    element?.focus({ preventScroll: true });
  }
}

function setText(game: HTMLElement, name: string, text: string): void {
  const element = find(game, name);

  if (element) {
    element.textContent = text;
  }
}
