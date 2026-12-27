/** The value of data-khaos-state on the host. khaos.css shows the screen of the same name. */
type State = 'loading' | 'ready' | 'playing' | 'ended' | 'failed';

/** The canvas of the game and the screens around it. */
export interface Page {
  readonly canvas: HTMLCanvasElement;

  /** Shows the ready screen until the player presses Play, Enter or Space. */
  waitForPlay(): Promise<void>;

  showPlaying(): void;

  showEnded(): void;

  /** The failed screen stays: the first error is the most specific one. */
  showFailed(message: string, details?: string): void;
}

const embedded = window.self !== window.top;

export function connectPage(target?: string | HTMLCanvasElement): Page {
  const found = findCanvas(target);
  const host = findHost(found);
  const canvas = found ?? createCanvas(host);

  canvas.id ||= document.getElementById('canvas') ? 'khaos-canvas' : 'canvas';
  canvas.tabIndex = -1;
  canvas.addEventListener('contextmenu', (e) => e.preventDefault());

  // SDL reads the size of the canvas only when the window is resized, and a host can grow on its own.
  new ResizeObserver(() => window.dispatchEvent(new Event('resize'))).observe(canvas);

  host.toggleAttribute('data-khaos-embedded', embedded);
  connectFullscreen(host, canvas);

  const replay = host.querySelector<HTMLElement>('[data-khaos-replay]');
  replay?.addEventListener('click', () => window.location.reload());

  let state: State;

  const show = (next: State): void => {
    state = next;
    host.dataset.khaosState = next;
  };

  show('loading');

  return {
    canvas,

    waitForPlay() {
      show('ready');
      return waitForPlay(host);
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

      if (replay) {
        takeFocus(replay);
      }
    },

    showFailed(message, details = '') {
      if (state === 'failed') {
        return;
      }

      leaveFullscreen();
      setText(host, '[data-khaos-error-message]', message);
      setText(host, '[data-khaos-error-details]', details);
      show('failed');
    },
  };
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

function findHost(canvas: HTMLCanvasElement | null): HTMLElement {
  return document.querySelector<HTMLElement>('[data-khaos-host]') ?? canvas?.parentElement ?? createHost();
}

function createHost(): HTMLElement {
  const host = document.createElement('div');
  host.className = 'khaos-host';

  document.documentElement.classList.add('khaos-page');
  document.body.append(host);

  return host;
}

function createCanvas(host: HTMLElement): HTMLCanvasElement {
  const canvas = document.createElement('canvas');
  canvas.id = 'canvas';

  host.prepend(canvas);
  return canvas;
}

function connectFullscreen(host: HTMLElement, canvas: HTMLCanvasElement): void {
  const button = host.querySelector<HTMLButtonElement>('[data-khaos-fullscreen]');

  if (!button) {
    return;
  }

  button.hidden = !document.fullscreenEnabled;

  button.addEventListener('click', () => {
    if (document.fullscreenElement) {
      leaveFullscreen();
    } else {
      void host.requestFullscreen();
    }

    takeFocus(canvas);
  });
}

function leaveFullscreen(): void {
  if (document.fullscreenElement) {
    document.exitFullscreen().catch(() => { });
  }
}

function waitForPlay(host: HTMLElement): Promise<void> {
  const play = host.querySelector<HTMLElement>('[data-khaos-play]');

  if (play) {
    takeFocus(play);
  }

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
      host.addEventListener('pointerdown', go, { signal });
    }

    window.addEventListener('keydown', (e) => {
      if (e.key === 'Enter' || e.key === ' ') {
        e.preventDefault();
        go();
      }
    }, { signal });
  });
}

/** In an iframe, the game waits for a click, so it never takes the keyboard from a player who types on the page. */
function takeFocus(element: HTMLElement): void {
  if (!embedded || document.hasFocus()) {
    element.focus({ preventScroll: true });
  }
}

function setText(host: HTMLElement, selector: string, text: string): void {
  const element = host.querySelector(selector);

  if (element) {
    element.textContent = text;
  }
}
