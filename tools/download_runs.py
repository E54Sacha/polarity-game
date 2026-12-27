"""Download every playtest run from the portfolio API into playtest/runs.json (git-ignored).

Usage: python tools/download_runs.py [output.json]

The token comes from the RUNS_TOKEN environment variable, else from ../portfolio/api/.env
(the same value that is set in the Render dashboard).
"""

import json
import os
import sys
import urllib.request
from pathlib import Path

API = "https://portfolio-api-1lil.onrender.com"
ROOT = Path(__file__).resolve().parent.parent


def token() -> str:
    value = os.getenv("RUNS_TOKEN", "").strip()
    env_file = ROOT.parent / "portfolio" / "api" / ".env"
    if not value and env_file.exists():
        for line in env_file.read_text(encoding="utf-8").splitlines():
            if line.startswith("RUNS_TOKEN="):
                value = line.split("=", 1)[1].strip()
    if not value:
        sys.exit("No RUNS_TOKEN: set it, or put RUNS_TOKEN=... in ../portfolio/api/.env")
    return value


def main() -> None:
    out = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / "playtest" / "runs.json"
    headers = {"Authorization": f"Bearer {token()}"}
    runs, after = [], 0
    while True:
        request = urllib.request.Request(f"{API}/runs?after={after}", headers=headers)
        with urllib.request.urlopen(request, timeout=90) as response:  # Render's free plan wakes up slowly
            page = json.load(response)
        runs += page["runs"]
        if page["next_after"] is None:
            break
        after = page["next_after"]
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps({"runs": runs}, indent=1), encoding="utf-8")
    players = len({r["player"] for r in runs})
    builds = sorted({r["build"] for r in runs})
    print(f"{len(runs)} runs from {players} players, builds {builds} -> {out}")


if __name__ == "__main__":
    main()
