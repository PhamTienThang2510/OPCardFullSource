// One command from source to a runnable server folder (docs/DEPLOY.md):
//   node tools/package.mjs [--skip-tests] [--skip-unity] [--out dist/server]
// Steps: sync shared code/configs → dotnet test → Unity WebGL build into the server's wwwroot →
// dotnet publish (Release) → copy Configs/ next to the binaries → write a version stamp.
// Unity: set UNITY_EXE, else the default Hub path for the project's editor version is used.
// The Unity step fails if the Editor has the project open (close it, or pass --skip-unity to
// reuse the WebGL build already in Server/src/GameProto.Server/wwwroot).
import fs from "node:fs";
import path from "node:path";
import { spawnSync } from "node:child_process";
import { fileURLToPath } from "node:url";

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const args = process.argv.slice(2);
const flag = (name) => args.includes(name);
const option = (name, fallback) => {
  const i = args.indexOf(name);
  return i >= 0 && args[i + 1] ? args[i + 1] : fallback;
};

const out = path.resolve(root, option("--out", path.join("dist", "server")));
const serverProject = path.join(root, "Server", "src", "GameProto.Server");
const wwwroot = path.join(serverProject, "wwwroot");

function step(title, fn) {
  const started = Date.now();
  console.log(`\n=== ${title}`);
  fn();
  console.log(`--- ${title}: ok (${((Date.now() - started) / 1000).toFixed(1)}s)`);
}

function run(cmd, cmdArgs, opts = {}) {
  console.log(`> ${cmd} ${cmdArgs.join(" ")}`);
  const r = spawnSync(cmd, cmdArgs, { stdio: "inherit", cwd: root, ...opts });
  if (r.error) throw r.error;
  if (r.status !== 0) {
    console.error(`\nFAILED (exit ${r.status}): ${cmd} ${cmdArgs.join(" ")}`);
    process.exit(r.status ?? 1);
  }
}

function unityExe() {
  if (process.env.UNITY_EXE) return process.env.UNITY_EXE;
  const versionFile = path.join(root, "UnityProject", "ProjectSettings", "ProjectVersion.txt");
  const version = fs.readFileSync(versionFile, "utf8").match(/m_EditorVersion:\s*(\S+)/)?.[1];
  if (process.platform === "win32") return `C:\\Program Files\\Unity\\Hub\\Editor\\${version}\\Editor\\Unity.exe`;
  if (process.platform === "darwin") return `/Applications/Unity/Hub/Editor/${version}/Unity.app/Contents/MacOS/Unity`;
  return path.join(process.env.HOME ?? "", "Unity", "Hub", "Editor", version ?? "", "Editor", "Unity");
}

step("Sync shared code + configs into Unity", () => run(process.execPath, [path.join(root, "tools", "sync-client.mjs")]));

if (!flag("--skip-tests")) {
  step("Server tests", () => run("dotnet", ["test", path.join(root, "Server"), "--nologo"]));
}

if (!flag("--skip-unity")) {
  step("Unity WebGL build", () => {
    const exe = unityExe();
    if (!fs.existsSync(exe)) {
      console.error(`Unity not found at ${exe}; set UNITY_EXE or pass --skip-unity.`);
      process.exit(1);
    }
    const log = path.join(root, "webgl_build.log");
    run(exe, ["-batchmode", "-quit", "-nographics", "-projectPath", path.join(root, "UnityProject"),
      "-executeMethod", "Game.Client.Editor.ProjectSetup.BuildWebGL", "-logFile", log]);
    console.log(`(Unity log: ${log})`);
  });
} else if (!fs.existsSync(path.join(wwwroot, "index.html"))) {
  console.warn("\nWARNING: --skip-unity and no WebGL build in wwwroot/: the package will serve the placeholder page.");
}

step(`Publish server → ${path.relative(root, out)}`, () => {
  fs.rmSync(out, { recursive: true, force: true });
  run("dotnet", ["publish", serverProject, "-c", "Release", "-o", out, "--nologo"]);
  fs.rmSync(path.join(out, "data"), { recursive: true, force: true }); // never ship a dev database
});

step("Copy Configs + version stamp", () => {
  fs.cpSync(path.join(root, "Configs"), path.join(out, "Configs"), { recursive: true });
  const git = spawnSync("git", ["rev-parse", "--short", "HEAD"], { cwd: root, encoding: "utf8" });
  const dirty = spawnSync("git", ["status", "--porcelain"], { cwd: root, encoding: "utf8" }).stdout?.trim() ? "-dirty" : "";
  const stamp = {
    commit: (git.stdout ?? "").trim() + dirty,
    builtAt: new Date().toISOString(),
    webgl: fs.existsSync(path.join(out, "wwwroot", "index.html")),
  };
  fs.writeFileSync(path.join(out, "version.json"), JSON.stringify(stamp, null, 2) + "\n");
  console.log(stamp);
});

console.log(`
Done. Run it with:
  cd ${path.relative(root, out) || "."}
  dotnet GameProto.Server.dll --urls http://0.0.0.0:8080
Then open http://<host>:8080 (health: /health). See docs/DEPLOY.md for HTTPS/wss.`);
