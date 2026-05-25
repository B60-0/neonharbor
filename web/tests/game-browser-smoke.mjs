import { spawn } from "node:child_process";
import { existsSync, mkdirSync } from "node:fs";
import { resolve } from "node:path";
import { chromium } from "playwright";

const webRoot = resolve(import.meta.dirname, "..");
const repoRoot = resolve(webRoot, "..");
const port = 4185;
const url = `http://127.0.0.1:${port}/web/game/index.html`;
const screenshotPath = resolve(repoRoot, "artifacts", "web-game-smoke.png");

const browserPaths = [
  "C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe",
  "C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe"
];

const executablePath = browserPaths.find((path) => existsSync(path));
if (!executablePath) {
  throw new Error("No local Edge or Chrome executable found for browser smoke test.");
}

const server = spawn(process.execPath, ["server.mjs", String(port)], {
  cwd: webRoot,
  stdio: ["ignore", "pipe", "pipe"]
});

try {
  await waitForServer(url);

  const pageErrors = [];
  const browser = await chromium.launch({
    executablePath,
    headless: true,
    args: ["--use-angle=swiftshader", "--enable-webgl", "--disable-dev-shm-usage"]
  });

  try {
    const page = await browser.newPage({ viewport: { width: 1280, height: 720 } });
    page.on("pageerror", (error) => pageErrors.push(error.message));
    page.on("console", (message) => {
      if (message.type() === "error" && !message.text().includes("Failed to load resource")) {
        pageErrors.push(message.text());
      }
    });

    await page.goto(url, { waitUntil: "networkidle" });
    await page.waitForSelector("#game");
    await page.waitForFunction(() => window.__NEON_HARBOR_READY?.npcs >= 20 && window.__NEON_HARBOR_READY?.cars >= 8);
    await page.waitForTimeout(800);

    const canvasCheck = await page.evaluate(() => {
      const canvas = document.getElementById("game");
      const gl = canvas.getContext("webgl2") || canvas.getContext("webgl");
      if (!gl) return { ok: false, reason: "missing_webgl_context" };

      const points = [
        [0.25, 0.25],
        [0.5, 0.25],
        [0.75, 0.25],
        [0.25, 0.5],
        [0.5, 0.5],
        [0.75, 0.5],
        [0.25, 0.75],
        [0.5, 0.75],
        [0.75, 0.75]
      ];
      const pixel = new Uint8Array(4);
      let visibleSamples = 0;
      const samples = [];

      for (const [px, py] of points) {
        const x = Math.max(0, Math.min(canvas.width - 1, Math.floor(canvas.width * px)));
        const y = Math.max(0, Math.min(canvas.height - 1, Math.floor(canvas.height * py)));
        gl.readPixels(x, y, 1, 1, gl.RGBA, gl.UNSIGNED_BYTE, pixel);
        const color = [pixel[0], pixel[1], pixel[2], pixel[3]];
        samples.push(color);
        if (color[3] > 0 && color[0] + color[1] + color[2] > 18) visibleSamples += 1;
      }

      return {
        ok: visibleSamples >= 3,
        visibleSamples,
        width: canvas.width,
        height: canvas.height,
        ready: window.__NEON_HARBOR_READY,
        samples
      };
    });

    mkdirSync(resolve(repoRoot, "artifacts"), { recursive: true });
    await page.screenshot({ path: screenshotPath, fullPage: true });

    if (!canvasCheck.ok) {
      throw new Error(`3D canvas did not render enough visible samples: ${JSON.stringify(canvasCheck)}`);
    }
    if (pageErrors.length) {
      throw new Error(`Browser page errors: ${pageErrors.join(" | ")}`);
    }

    console.log(`browser smoke passed: ${url}`);
    console.log(`screenshot: ${screenshotPath}`);
  } finally {
    await browser.close();
  }
} finally {
  server.kill();
}

async function waitForServer(targetUrl) {
  const started = Date.now();
  while (Date.now() - started < 8000) {
    try {
      const response = await fetch(targetUrl);
      if (response.ok) return;
    } catch {
      await delay(100);
    }
  }
  throw new Error(`Timed out waiting for ${targetUrl}`);
}

function delay(ms) {
  return new Promise((resolveDelay) => setTimeout(resolveDelay, ms));
}
