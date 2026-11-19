// Stop: an agent cannot declare a task finished while the build fails outside tests/.
// Build errors only in tests/ and failing tests produce a warning instead of a block.
// Runs only when C#/project files changed, to keep conversations without code changes fast.
// Exception: if every build error is in a file under tests/, it only warns. A test that does
// not compile yet is the expected red step of TDD, and the tests belong to the Tech Lead.
import { relative } from "node:path";
import { readPayload, block, warn, tryRun, findSolution, projectDir } from "./lib.mjs";

// MSBuild error line: "<file>(<line>,<col>): error <code>: <message>"
function errorFiles(output) {
  const files = [...output.matchAll(/^\s*(.+?)\(\d+,\d+\): error /gm)].map((m) => m[1].trim());
  return [...new Set(files)];
}

function isUnderTests(file) {
  return /^tests[\\/]/i.test(relative(projectDir, file));
}

const payload = await readPayload();
if (payload?.stop_hook_active) process.exit(0); // avoid infinite loops

const solution = findSolution();
if (!solution) process.exit(0);

const status = tryRun("git status --porcelain");
const changedCode = status.ok && /\.(cs|csproj|slnx?|props|targets)\s*$/m.test(status.output);
if (!changedCode) process.exit(0);

const build = tryRun(`dotnet build "${solution}" -nologo --verbosity quiet`);
if (!build.ok) {
  const files = errorFiles(build.output);
  if (files.length > 0 && files.every(isUnderTests)) {
    warn(`Build fails only in tests/ (TDD red?). Not blocking:\n${build.output.slice(-3000)}`);
  }
  block(`Build failed. Fix it before finishing:\n${build.output.slice(-3000)}`);
}

const tests = tryRun(`dotnet test "${solution}" --no-build -nologo --verbosity quiet --filter "Category!=Integration"`);
if (!tests.ok) {
  // Warn only: a failing test may be the Tech Lead's TDD red, which the agent must not fix.
  warn(`Unit/architecture tests failed (TDD red?). Not blocking:\n${tests.output.slice(-3000)}`);
}

process.exit(0);
