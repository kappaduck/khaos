import type { LoadBootResourceCallback, WebAssemblyBootResourceType } from '../_framework/dotnet.js';

/** What the build compresses. A picture or a song is already compressed, so it has no copy. */
const compressed = /\.(wasm|json|txt|csv|xml|svg|bmp|wav|ttf|otf)$/;

/**
 * Asks for the Brotli copy of each file, when the host sends them back decoded.
 *
 * @remarks
 * The build puts it inside khaos.js. A Debug build and a game with `KhaosBrotli` set to `false` have no copies, so they
 * get khaos.debug.js, which leaves it out.
 * A host that does not know the `.br` files sends the raw bytes, so one small copy is read first.
 */
export async function brotliLoader(): Promise<LoadBootResourceCallback | undefined> {
  try {
    const response = await fetch(new URL('./khaos-name.svg.br', import.meta.url));

    if (!response.ok || !(await response.text()).startsWith('<svg')) {
      return undefined;
    }
  } catch {
    return undefined;
  }

  return (type, _, defaultUri) => {
    const url = new URL(defaultUri, document.baseURI);

    return compressed.test(url.pathname) ? fetchCopy(type, url) : null;
  };
}

async function fetchCopy(type: WebAssemblyBootResourceType, file: URL): Promise<Response> {
  const url = new URL(file);
  url.pathname += '.br';

  const response = await fetch(url);

  if (!response.ok) {
    return fetch(file);
  }

  // The browser has already decoded the body, so the headers of the encoded bytes are wrong.
  const headers = new Headers(response.headers);
  headers.delete('content-encoding');
  headers.delete('content-length');

  if (type === 'dotnetwasm') {
    headers.set('content-type', 'application/wasm');
  }

  return new Response(response.body, { status: response.status, headers });
}
