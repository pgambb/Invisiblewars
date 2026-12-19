"""Package the last successful Main Campaign build using its embedded release marker."""
from pathlib import Path
import re
import shutil
import zipfile

repo = Path(__file__).resolve().parents[1]
root = repo / "Invisible Wars" / "Builds"
source = root / "Main Campaign"
version = (source / "release.txt").read_text(encoding="utf-8-sig").strip()
assert re.fullmatch(r"v(?:[0-9]{4,}|[0-9]+\.[0-9]+\.[0-9]+\.[0-9]+)(?: \([0-9a-fA-F]+\))?", version), "Invalid built release marker."
# Package the marker written by the successful build, never the current checkout's version.
assert (source / "Invisible Wars.exe").exists()
files = [p for p in source.rglob("*") if p.is_file() and not any("DoNotShip" in part for part in p.relative_to(source).parts)]
archive = root / f"Invisible Wars {version}.zip"
with zipfile.ZipFile(archive, "w", zipfile.ZIP_DEFLATED, compresslevel=6) as z:
    for p in files:
        rel = p.relative_to(source)
        z.write(p, str(rel))
        target = root / rel
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(p, target)
with zipfile.ZipFile(archive) as z:
    assert z.testzip() is None
    assert z.read("release.txt").decode("utf-8-sig").strip() == version
# Keep the user's existing download location current; publish the versioned name.
shutil.copy2(archive, root / "Invisible Wars.zip")
print(f"Verified {archive}: {len(files)} files")
