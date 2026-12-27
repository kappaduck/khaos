import { dotnet } from '../_framework/dotnet.js';
import type { DotnetHostBuilder, DotnetModuleConfig, LoadBootResourceCallback, RuntimeAPI } from '../_framework/dotnet.js';
import { brotliLoader } from './brotli.js';
import { connectScreens } from './screens.js';
import type { Screens } from './screens.js';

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
    /** Starts a Khaos game in the screens. */
    Khaos: KhaosGlobal;
  }
}

/** The runtime has withModuleConfig, which its types leave out. */
type LoadingBuilder = DotnetHostBuilder & { withModuleConfig(config: DotnetModuleConfig): DotnetHostBuilder };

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
  let screens: Screens | undefined;

  try {
    screens = connectScreens(canvas);
    showCrashes(screens);
    keepDeveloperTools();

    const runtime = await createRuntime(screens, args);
    listenToGame(runtime, screens);

    await screens.finishLoading();

    if (clickToPlay) {
      await screens.waitForPlay();
    }

    screens.showPlaying();

    // Main returns once the first frame is scheduled, and the game keeps running.
    const exitCode = await runtime.runMain();

    if (exitCode !== 0) {
      failToStart(screens, exitCode);
    }

    return runtime;
  } catch (error) {
    console.error(error);

    if (screens && isExitStatus(error)) {
      failToStart(screens, error.status);
    } else {
      screens?.showFailed('The game could not start.', describe(error));
    }

    throw error;
  }
}

async function createRuntime(screens: Screens, args: string[]): Promise<RuntimeAPI> {
  const query = new URLSearchParams(window.location.search);

  const allArgs = [...query.getAll('arg'), ...args];
  const environment = findEnvironment(allArgs);

  const { canvas } = screens;
  let loader: LoadBootResourceCallback | undefined;

  const runtime = await (dotnet as LoadingBuilder)
    .withModuleConfig({
      onConfigLoaded: async (config) => {
        const properties = config.runtimeConfig?.runtimeOptions?.configProperties;
        const title = properties?.['KappaDuck.Khaos.Game.Name'];

        if (typeof title === 'string') {
          screens.setTitle(title);
        }

        if (environment && properties?.['KappaDuck.Khaos.Environment'] === 'Development') {
          config.applicationEnvironment = environment;
        }

        if (config.debugLevel === -1 && !query.has('debug')) {
          config.debugLevel = 0;
        }

        if (properties?.['KappaDuck.Khaos.Page.Brotli'] === true) {
          loader = await brotliLoader();
        }
      },
      onDownloadResourceProgress: (loaded, total) => screens.setProgress(loaded / total),
    })
    .withApplicationArguments(...allArgs)
    .withEnvironmentVariable('SDL_EMSCRIPTEN_CANVAS_SELECTOR', `#${canvas.id}`)
    .withResourceLoader((...resource) => loader?.(...resource))
    .create();

  // SDL changes the mouse cursor through Module.canvas, which the types of .NET leave out.
  Object.assign(runtime.Module, { canvas });

  return runtime;
}

/** The environment of the arguments, as `--environment Staging` or `--environment=Staging`. The last one wins, as in .NET. */
function findEnvironment(args: string[]): string | undefined {
  const index = args.findLastIndex((arg) => /^--environment(=|$)/i.test(arg));

  if (index === -1) {
    return undefined;
  }

  return args[index]?.includes('=') ? args[index].split('=')[1] : args[index + 1];
}

/** The functions that Interop/Web/Browser.cs calls by name. */
function listenToGame(runtime: RuntimeAPI, screens: Screens): void {
  runtime.setModuleImports('khaos', {
    log,
    ended: () => screens.showEnded(),
    failed: (exception: string) => {
      console.error(exception);
      screens.showFailed('The game stopped because of an error.', exception);
    },
  });
}

/** The levels are the ones of LogLevel in .NET, from 0 (Trace) to 5 (Critical). */
function log(level: number, line: string): void {
  const write = [console.debug, console.debug, console.info, console.warn][level] ?? console.error;
  write(line);
}

function showCrashes(screens: Screens): void {
  window.addEventListener('error', (e) => {
    if (e.error instanceof WebAssembly.RuntimeError) {
      screens.showFailed('The game crashed.', describe(e.error));
    }
  });
}

/** SDL takes every key of the page, so the browser would not open its developer tools. */
function keepDeveloperTools(): void {
  window.addEventListener('keydown', (e) => {
    if (e.code === 'F12' || (e.ctrlKey && e.shiftKey && ['KeyC', 'KeyI', 'KeyJ'].includes(e.code))) {
      e.stopImmediatePropagation();
    }
  }, { capture: true });
}

function failToStart(screens: Screens, exitCode: number): void {
  screens.showFailed(`The game did not start (exit code ${exitCode}).`, 'The browser console (F12) has the details.');
}

function describe(error: unknown): string {
  const text = String(error);
  const stack = error instanceof Error ? error.stack ?? '' : '';

  // The stack of a .NET exception has its message at the end.
  return stack.startsWith(text) ? stack : `${text}\n${stack}`.trimEnd();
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
