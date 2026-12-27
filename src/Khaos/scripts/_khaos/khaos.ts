import { dotnet } from '../_framework/dotnet.js';
import type { RuntimeAPI } from '../_framework/dotnet.js';
import { brotliLoader } from './brotli.js';
import { connectPage } from './page.js';
import type { Page } from './page.js';

/** How {@link start} runs the game. */
export interface StartOptions {
  /**
   * The canvas the game draws on, as an element or a CSS selector.
   *
   * @defaultValue `#canvas`, created when the page has none
   */
  canvas?: string | HTMLCanvasElement;

  /**
   * Waits for the player to press Play before the game starts.
   *
   * @remarks
   * A browser keeps a page silent until the player interacts with it. Turn it off when the player already did, such as
   * with a button of your own.
   *
   * @defaultValue `true`
   */
  clickToPlay?: boolean;

  /**
   * The arguments of the game, after the ones of the address (`?arg=--lives&arg=5`).
   *
   * @defaultValue none
   */
  args?: string[];
}

/** The `window.Khaos` global, for a page that starts the game itself. */
export interface KhaosGlobal {
  /** {@inheritDoc start} */
  start(options?: StartOptions): Promise<RuntimeAPI>;
}

declare global {
  interface Window {
    /** Starts a Khaos game in the page. */
    Khaos: KhaosGlobal;
  }
}

/** Set by the build: true in khaos.js, false in khaos.debug.js. */
declare const KHAOS_BROTLI: boolean;

let started: Promise<RuntimeAPI> | undefined;

/**
 * Starts the game. The first call wins, and the later ones return its promise.
 *
 * @remarks
 * The page calls it on its own, unless the script tag of khaos.js has `data-autostart="false"`.
 *
 * @param options - How to run the game.
 * @returns The .NET runtime, once the game has started.
 * @throws The reason why the game could not start, which the page shows too.
 *
 * @example
 * ```ts
 * await Khaos.start({ canvas: '#game', clickToPlay: false, args: ['--level', '2'] });
 * ```
 */
export function start(options: StartOptions = {}): Promise<RuntimeAPI> {
  return started ??= run(options);
}

async function run({ canvas, clickToPlay = true, args = [] }: StartOptions): Promise<RuntimeAPI> {
  let page: Page | undefined;

  try {
    page = connectPage(canvas);
    showCrashes(page);

    const runtime = await createRuntime(page.canvas, args);
    listenToGame(runtime, page);

    if (clickToPlay) {
      await page.waitForPlay();
    }

    page.showPlaying();

    // Main returns once the first frame is scheduled, and the game keeps running.
    const exitCode = await runtime.runMain();

    if (exitCode !== 0) {
      failToStart(page, exitCode);
    }

    return runtime;
  } catch (error) {
    console.error(error);

    if (page && isExitStatus(error)) {
      failToStart(page, error.status);
    } else {
      page?.showFailed('The game could not start.', describe(error));
    }

    throw error;
  }
}

async function createRuntime(canvas: HTMLCanvasElement, args: string[]): Promise<RuntimeAPI> {
  const queryArgs = new URLSearchParams(window.location.search).getAll('arg');

  const builder = dotnet
    .withApplicationArguments(...queryArgs, ...args)
    .withEnvironmentVariable('SDL_EMSCRIPTEN_CANVAS_SELECTOR', `#${canvas.id}`);

  const loader = KHAOS_BROTLI ? await brotliLoader() : undefined;

  if (loader) {
    builder.withResourceLoader(loader);
  }

  const runtime = await builder.create();

  // SDL changes the mouse cursor through Module.canvas, which the types of .NET leave out.
  Object.assign(runtime.Module, { canvas });

  return runtime;
}

/** The functions that Interop/Web/Browser.cs calls by name. */
function listenToGame(runtime: RuntimeAPI, page: Page): void {
  runtime.setModuleImports('khaos', {
    log,
    ended: () => page.showEnded(),
    failed: (exception: string) => {
      console.error(exception);
      page.showFailed('The game stopped because of an error.', exception);
    },
  });
}

/** The levels are the ones of LogLevel in .NET, from 0 (Trace) to 5 (Critical). */
function log(level: number, line: string): void {
  const write = [console.debug, console.debug, console.info, console.warn][level] ?? console.error;
  write(line);
}

function showCrashes(page: Page): void {
  window.addEventListener('error', (e) => {
    if (e.error instanceof WebAssembly.RuntimeError) {
      page.showFailed('The game crashed.', describe(e.error));
    }
  });
}

function failToStart(page: Page, exitCode: number): void {
  page.showFailed(`The game did not start (exit code ${exitCode}).`, 'The browser console (F12) has the details.');
}

function describe(error: unknown): string {
  return error instanceof Error ? error.stack ?? error.message : String(error);
}

/** What the runtime throws when the game calls exit(), which is not an Error. */
function isExitStatus(error: unknown): error is { status: number } {
  return (error as { name?: unknown } | undefined)?.name === 'ExitStatus';
}

window.Khaos = { start };

const script = document.querySelector<HTMLScriptElement>('script[type="module"][src*="khaos.js"]');

if (script?.dataset.autostart !== 'false') {
  // The page already shows the error.
  start().catch(() => { });
}
