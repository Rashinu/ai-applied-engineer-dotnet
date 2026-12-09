"""
Gerçek/açık veri hazırlama script'i (Faz 3) — projenin Python bileşeni.

GitHub'ın public releases API'sinden indirilen ham JSON dosyalarını
(data/release-notes/*.json) okuyup, her sürüm için temiz bir markdown
dosyası (metadata + tam changelog metni) üretir.

Kaynak: https://github.com/microsoft/agent-framework/releases
Lisans: MIT (microsoft/agent-framework reposunun lisansı)
"""

import json
from pathlib import Path

DATA_DIR = Path(__file__).parent.parent / "data" / "release-notes"


def extract(tag: str) -> None:
    raw_path = DATA_DIR / f"{tag}.json"
    with raw_path.open("r", encoding="utf-8") as f:
        release = json.load(f)

    md_lines = [
        f"# {release['name'] or release['tag_name']}",
        "",
        f"- **Tag**: `{release['tag_name']}`",
        f"- **Yayın tarihi**: {release['published_at']}",
        f"- **Kaynak**: {release['html_url']}",
        f"- **Lisans**: MIT (microsoft/agent-framework reposu)",
        "",
        "## Changelog",
        "",
        release["body"] or "(changelog metni boş)",
    ]

    out_path = DATA_DIR / f"{tag}.md"
    out_path.write_text("\n".join(md_lines), encoding="utf-8")
    print(f"{tag}: {raw_path.stat().st_size} bayt JSON -> {out_path.name}")


if __name__ == "__main__":
    for tag in ["dotnet-1.26.0", "dotnet-1.27.0", "dotnet-1.28.0"]:
        extract(tag)
